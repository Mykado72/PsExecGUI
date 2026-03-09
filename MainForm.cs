using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;

namespace NetworkScannerApp
{
    public partial class MainForm : Form
    {
        private CancellationTokenSource cancellationTokenSource;

        public MainForm()
        {
            InitializeComponent();
            LoadNetworkInterfaces();
        }

        private void LoadNetworkInterfaces()
        {
            try
            {
                string detectedSubnet = DetectLocalSubnet();
                if (!string.IsNullOrEmpty(detectedSubnet))
                {
                    txtSubnet.Text = detectedSubnet;
                    lblStatus.Text = $"Sous-réseau détecté : {detectedSubnet}.0/24";
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Erreur détection réseau : {ex.Message}";
            }
        }

        private string DetectLocalSubnet()
        {
            try
            {
                // Récupérer toutes les interfaces réseau actives
                NetworkInterface[] interfaces = NetworkInterface.GetAllNetworkInterfaces();

                foreach (NetworkInterface ni in interfaces)
                {
                    // Ignorer les interfaces désactivées, loopback et virtuelles
                    if (ni.OperationalStatus != OperationalStatus.Up)
                        continue;

                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                        continue;

                    // Ignorer les adaptateurs virtuels (VirtualBox, VMware, etc.)
                    if (ni.Description.ToLower().Contains("virtual") ||
                        ni.Description.ToLower().Contains("vmware") ||
                        ni.Description.ToLower().Contains("virtualbox") ||
                        ni.Description.ToLower().Contains("hyper-v"))
                        continue;

                    IPInterfaceProperties ipProperties = ni.GetIPProperties();

                    foreach (UnicastIPAddressInformation ip in ipProperties.UnicastAddresses)
                    {
                        // On cherche uniquement les adresses IPv4
                        if (ip.Address.AddressFamily == AddressFamily.InterNetwork)
                        {
                            // Ignorer les adresses APIPA (169.254.x.x)
                            if (ip.Address.ToString().StartsWith("169.254"))
                                continue;

                            // Calculer le sous-réseau à partir de l'IP et du masque
                            IPAddress subnet = GetSubnetFromMask(ip.Address, ip.IPv4Mask);
                            
                            if (subnet != null)
                            {
                                string[] parts = subnet.ToString().Split('.');
                                if (parts.Length >= 3)
                                {
                                    return $"{parts[0]}.{parts[1]}.{parts[2]}";
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la détection du sous-réseau : {ex.Message}", 
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Valeur par défaut si aucune interface n'est trouvée
            return "192.168.1";
        }

        private IPAddress GetSubnetFromMask(IPAddress address, IPAddress mask)
        {
            try
            {
                byte[] ipBytes = address.GetAddressBytes();
                byte[] maskBytes = mask.GetAddressBytes();
                byte[] subnetBytes = new byte[ipBytes.Length];

                // Appliquer le masque pour obtenir l'adresse du sous-réseau
                for (int i = 0; i < ipBytes.Length; i++)
                {
                    subnetBytes[i] = (byte)(ipBytes[i] & maskBytes[i]);
                }

                return new IPAddress(subnetBytes);
            }
            catch
            {
                return null;
            }
        }

        private void BtnDetectNetwork_Click(object sender, EventArgs e)
        {
            LoadNetworkInterfaces();
        }

        private void RbUserAccount_CheckedChanged(object sender, EventArgs e)
        {
            // Activer/désactiver les champs identifiant et mot de passe
            bool enableCredentials = rbUserAccount.Checked;
            lblUsername.Enabled = enableCredentials;
            txtUsername.Enabled = enableCredentials;
            lblPassword.Enabled = enableCredentials;
            txtPassword.Enabled = enableCredentials;

            if (enableCredentials)
            {
                txtUsername.Focus();
            }
        }

        private void RbSystem_CheckedChanged(object sender, EventArgs e)
        {
            // Désactiver les champs identifiant et mot de passe quand on sélectionne Système
            bool enableCredentials = !rbSystem.Checked;
            lblUsername.Enabled = enableCredentials;
            txtUsername.Enabled = enableCredentials;
            lblPassword.Enabled = enableCredentials;
            txtPassword.Enabled = enableCredentials;
        }

        private void ChkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvMachines.Rows)
            {
                row.Cells["Select"].Value = chkSelectAll.Checked;
            }
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Tous les fichiers (*.*)|*.*|Batch (*.bat)|*.bat|PowerShell (*.ps1)|*.ps1|Executables (*.exe)|*.exe";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtScriptPath.Text = ofd.FileName;
                }
            }
        }

        private async void BtnScan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSubnet.Text))
            {
                MessageBox.Show("Veuillez entrer un sous-réseau valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnScan.Enabled = false;
            btnExecuteScript.Enabled = false;
            dgvMachines.Rows.Clear();
            progressBar.Value = 0;
            progressBar.Maximum = 254;

            cancellationTokenSource = new CancellationTokenSource();

            try
            {
                await ScanNetworkAsync(txtSubnet.Text, cancellationTokenSource.Token);
                btnExecuteScript.Enabled = dgvMachines.Rows.Count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du scan: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnScan.Enabled = true;
                lblStatus.Text = "Scan terminé";
            }
        }

        private async Task ScanNetworkAsync(string subnet, CancellationToken cancellationToken)
        {
            lblStatus.Text = "Scan en cours...";
            List<Task> tasks = new List<Task>();

            for (int i = 1; i <= 254; i++)
            {
                if (cancellationToken.IsCancellationRequested)
                    break;

                string ip = $"{subnet}.{i}";
                tasks.Add(Task.Run(async () => await CheckMachineAsync(ip, cancellationToken), cancellationToken));

                // Limiter le nombre de tâches simultanées
                if (tasks.Count >= 50)
                {
                    await Task.WhenAny(tasks);
                    tasks.RemoveAll(t => t.IsCompleted);
                }
            }

            await Task.WhenAll(tasks);
        }

        private async Task CheckMachineAsync(string ip, CancellationToken cancellationToken)
        {
            try
            {
                Ping ping = new Ping();
                PingReply reply = await ping.SendPingAsync(ip, 1000);

                if (reply.Status == IPStatus.Success)
                {
                    string hostname = await GetHostnameAsync(ip);
                    bool cShareAvailable = await CheckCShareAsync(ip);
                    bool psExecReady = cShareAvailable;

                    this.Invoke((MethodInvoker)delegate
                    {
                        int rowIndex = dgvMachines.Rows.Add();
                        DataGridViewRow row = dgvMachines.Rows[rowIndex];
                        
                        row.Cells["Select"].Value = false;
                        row.Cells["Hostname"].Value = hostname;
                        row.Cells["IPAddress"].Value = ip;
                        row.Cells["Status"].Value = "En ligne";
                        row.Cells["CShareAvailable"].Value = cShareAvailable ? "✓" : "✗";
                        row.Cells["PsExecReady"].Value = psExecReady ? "✓" : "✗";

                        // Coloration des cellules
                        if (psExecReady)
                        {
                            row.Cells["PsExecReady"].Style.BackColor = Color.LightGreen;
                        }
                        else
                        {
                            row.Cells["PsExecReady"].Style.BackColor = Color.LightCoral;
                        }

                        progressBar.Value = Math.Min(progressBar.Value + 1, progressBar.Maximum);
                    });
                }
            }
            catch (Exception)
            {
                // Machine non accessible, on ignore
            }
            finally
            {
                this.Invoke((MethodInvoker)delegate
                {
                    progressBar.Value = Math.Min(progressBar.Value + 1, progressBar.Maximum);
                });
            }
        }

        private async Task<string> GetHostnameAsync(string ip)
        {
            try
            {
                IPHostEntry hostEntry = await Dns.GetHostEntryAsync(ip);
                return hostEntry.HostName;
            }
            catch
            {
                return "Inconnu";
            }
        }

        private async Task<bool> CheckCShareAsync(string ip)
        {
            return await Task.Run(() =>
            {
                try
                {
                    string sharePath = $"\\\\{ip}\\C$";
                    return Directory.Exists(sharePath);
                }
                catch
                {
                    return false;
                }
            });
        }

        private async void BtnExecuteScript_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtScriptPath.Text) || !File.Exists(txtScriptPath.Text))
            {
                MessageBox.Show("Veuillez sélectionner un script valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<string> selectedMachines = new List<string>();

            foreach (DataGridViewRow row in dgvMachines.Rows)
            {
                if (row.Cells["Select"].Value != null && (bool)row.Cells["Select"].Value)
                {
                    selectedMachines.Add(row.Cells["IPAddress"].Value.ToString());
                }
            }

            if (selectedMachines.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner au moins une machine.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Voulez-vous vraiment exécuter le script sur {selectedMachines.Count} machine(s) ?", 
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            btnExecuteScript.Enabled = false;
            btnScan.Enabled = false;
            progressBar.Value = 0;
            progressBar.Maximum = selectedMachines.Count;

            try
            {
                await ExecuteScriptOnMachinesAsync(selectedMachines);
                MessageBox.Show("Exécution terminée sur toutes les machines.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'exécution: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnExecuteScript.Enabled = true;
                btnScan.Enabled = true;
                lblStatus.Text = "Prêt";
            }
        }

        private async Task ExecuteScriptOnMachinesAsync(List<string> machines)
        {
            foreach (string machine in machines)
            {
                lblStatus.Text = $"Exécution sur {machine}...";
                await ExecutePsExecAsync(machine, txtScriptPath.Text);
                progressBar.Value++;
            }
        }

        private async Task ExecutePsExecAsync(string targetMachine, string scriptPath)
        {
            await Task.Run(() =>
            {
                try
                {
                    // Vérifier si PsExec existe
                    string psExecPath = Path.Combine(Application.StartupPath, "PsExec.exe");
                    
                    if (!File.Exists(psExecPath))
                    {
                        // Chercher dans le PATH système
                        psExecPath = "PsExec.exe";
                    }

                    // Construire les arguments en fonction du mode d'authentification
                    string arguments;
                    
                    // Déterminer le mode d'authentification depuis l'UI thread
                    bool useUserAccount = false;
                    string username = "";
                    string password = "";
                    
                    this.Invoke((MethodInvoker)delegate
                    {
                        useUserAccount = rbUserAccount.Checked;
                        username = txtUsername.Text;
                        password = txtPassword.Text;
                    });

                    if (useUserAccount)
                    {
                        // Mode compte utilisateur avec identifiants
                        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                        {
                            this.Invoke((MethodInvoker)delegate
                            {
                                MessageBox.Show("Veuillez renseigner l'identifiant et le mot de passe.", 
                                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            });
                            return;
                        }
                        
                        arguments = $"\\\\{targetMachine} -u \"{username}\" -p \"{password}\" -accepteula -d \"{scriptPath}\"";
                    }
                    else
                    {
                        // Mode système (SYSTEM)
                        arguments = $"\\\\{targetMachine} -s -accepteula -d \"{scriptPath}\"";
                    }

                    ProcessStartInfo psi = new ProcessStartInfo
                    {
                        FileName = psExecPath,
                        Arguments = arguments,
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true
                    };

                    using (Process process = Process.Start(psi))
                    {
                        process.WaitForExit(30000); // Timeout de 30 secondes
                        
                        string output = process.StandardOutput.ReadToEnd();
                        string error = process.StandardError.ReadToEnd();

                        // Log optionnel - vous pouvez ajouter un système de logging ici
                        this.Invoke((MethodInvoker)delegate
                        {
                            // Mise à jour de l'interface si nécessaire
                            // Par exemple: afficher dans un log si le processus s'est bien exécuté
                        });
                    }
                }
                catch (Exception ex)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        MessageBox.Show($"Erreur sur {targetMachine}: {ex.Message}", "Erreur", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    });
                }
            });
        }
    }
}
