# Network Scanner & PsExec Manager

Application WinForms pour scanner le réseau Windows, détecter les partages administratifs et exécuter des scripts à distance via PsExec.

## Fonctionnalités

1. **Scan réseau** : Détecte toutes les machines actives sur un sous-réseau
2. **Vérification des partages C$** : Vérifie si le partage administratif C$ est accessible
3. **Validation PsExec** : Indique si PsExec peut être utilisé sur chaque machine
4. **Exécution de scripts** : Permet de lancer un script sur plusieurs machines sélectionnées

## Prérequis

### 1. Visual Studio 2022/2026
- .NET 8.0 ou supérieur
- Support WinForms

### 2. PsExec
Téléchargez PsExec depuis le site officiel Microsoft :
https://docs.microsoft.com/en-us/sysinternals/downloads/psexec

**Options d'installation :**
- Option A : Placez `PsExec.exe` dans le même dossier que l'application
- Option B : Ajoutez PsExec au PATH système

### 3. Privilèges administrateur
L'application doit être exécutée en tant qu'administrateur pour :
- Accéder aux partages administratifs (C$)
- Exécuter PsExec sur les machines distantes

### 4. Configuration réseau
- Les machines cibles doivent avoir :
  - Partage administratif C$ activé
  - Pare-feu configuré pour autoriser les connexions SMB
  - Compte administrateur avec les mêmes identifiants (ou utiliser des credentials)

## Installation

1. Ouvrez le projet dans Visual Studio 2026
2. Compilez le projet (Ctrl+Shift+B)
3. Téléchargez PsExec.exe et placez-le dans le dossier de sortie (bin\Debug ou bin\Release)

## Utilisation

### 1. Scanner le réseau

1. Entrez le sous-réseau à scanner (ex: `192.168.1`)
2. Cliquez sur "Scanner le réseau"
3. Attendez que le scan se termine

Le tableau affichera :
- **Nom d'hôte** : Nom de la machine
- **Adresse IP** : IP de la machine
- **Statut** : En ligne / Hors ligne
- **C$ Disponible** : ✓ si le partage C$ est accessible
- **PsExec Prêt** : ✓ si PsExec peut être utilisé (fond vert), ✗ sinon (fond rouge)

### 2. Exécuter un script

1. Sélectionnez les machines en cochant les cases
2. Utilisez "Tout sélectionner" pour cocher toutes les machines
3. Cliquez sur "Parcourir..." pour choisir votre script (.bat, .ps1, .exe)
4. Cliquez sur "Exécuter le script sur les machines sélectionnées"
5. Confirmez l'exécution

## Format des scripts supportés

- **Batch** (.bat) : Scripts batch Windows
- **PowerShell** (.ps1) : Scripts PowerShell
- **Exécutables** (.exe) : Programmes exécutables
- Autres fichiers supportés par PsExec

## Paramètres PsExec utilisés

L'application utilise les paramètres suivants :
```
PsExec.exe \\[machine] -accepteula -s -d "[script]"
```

- `-accepteula` : Accepte automatiquement la licence
- `-s` : Exécute avec les privilèges SYSTEM
- `-d` : N'attend pas la fin du processus (exécution détachée)

## Personnalisation

### Modifier les paramètres PsExec

Dans `MainForm.cs`, méthode `ExecutePsExecAsync()`, ligne :
```csharp
Arguments = $"\\\\{targetMachine} -accepteula -s -d \"{scriptPath}\"",
```

**Options supplémentaires :**
- `-i` : Exécute de manière interactive
- `-c` : Copie le fichier sur la machine distante
- `-u` et `-p` : Spécifier un utilisateur et mot de passe
- `-h` : Exécuter avec des privilèges élevés

Exemple avec credentials :
```csharp
Arguments = $"\\\\{targetMachine} -u DOMAINE\\utilisateur -p motdepasse -accepteula -s -d \"{scriptPath}\"",
```

### Ajouter un timeout personnalisé

Modifiez la ligne :
```csharp
process.WaitForExit(30000); // 30 secondes
```

### Limiter le nombre de scans simultanés

Modifiez la ligne :
```csharp
if (tasks.Count >= 50) // Limite à 50 scans simultanés
```

## Dépannage

### Problème : "Accès refusé" lors du scan des partages C$

**Solution :** 
- Exécutez l'application en tant qu'administrateur
- Vérifiez que votre compte a les droits d'administration sur les machines cibles
- Vérifiez que le partage administratif C$ est activé sur les machines cibles

### Problème : PsExec ne s'exécute pas

**Solution :**
- Vérifiez que PsExec.exe est présent dans le dossier de l'application
- Vérifiez les paramètres du pare-feu sur les machines cibles
- Testez PsExec manuellement en ligne de commande

### Problème : Machines non détectées

**Solution :**
- Vérifiez que les machines sont sur le même sous-réseau
- Vérifiez que le ping est activé sur les machines cibles
- Augmentez le timeout du ping (actuellement 1000ms)

## Sécurité

⚠️ **Avertissements importants :**

1. Cette application nécessite des privilèges élevés
2. L'exécution de scripts à distance peut être dangereuse
3. Testez toujours vos scripts sur une machine de test d'abord
4. Ne stockez jamais de mots de passe en clair dans le code
5. Utilisez cette application uniquement sur des réseaux dont vous êtes responsable

## Améliorations possibles

- [ ] Ajouter un système de logs détaillés
- [ ] Support des credentials différents par machine
- [ ] Sauvegarde/chargement des profils de scan
- [ ] Export des résultats en CSV/Excel
- [ ] Gestion des groupes de machines
- [ ] Interface pour voir la sortie des scripts exécutés
- [ ] Planification d'exécutions
- [ ] Support multi-threading amélioré

## Licence

Application d'exemple - Utilisez à vos propres risques

## Support

Pour toute question ou problème, consultez la documentation de :
- PsExec : https://docs.microsoft.com/en-us/sysinternals/downloads/psexec
- .NET WinForms : https://docs.microsoft.com/en-us/dotnet/desktop/winforms/
