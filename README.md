# VeloFlag - Gestionnaire FastFlags Roblox

Application de bureau WPF en C# pour gérer les FastFlags Roblox de manière 100% légale et sécurisée.

## ⚠️ Important - Sécurité et Légalité

Cette application **NE touche PAS** à la mémoire du jeu Roblox. Elle agit uniquement comme un éditeur de fichier de configuration :
- ❌ PAS de WriteProcessMemory
- ❌ PAS d'injection de DLL
- ❌ PAS d'interaction avec le processus RobloxPlayerBeta.exe
- ✅ **UNIQUEMENT** manipulation du fichier JSON `ClientAppSettings.json`

C'est une méthode 100% légale et sans risque de bannissement.

## Fonctionnalités

- 🎯 Détection automatique de la version Roblox la plus récente
- 📝 Édition du flag `DFIntTaskSchedulerTargetFps` (limite FPS)
- 🎨 Interface moderne en Dark Mode
- 💾 Sauvegarde sécurisée des paramètres JSON
- 🔒 Gestion des erreurs robuste

## Prérequis

- .NET 8.0 SDK ou supérieur
- Windows 10 ou 11
- Roblox installé sur votre machine

## Compilation

### Via Visual Studio
1. Ouvrez le fichier `VeloFlag.csproj` avec Visual Studio 2022
2. Cliquez sur "Build" > "Build Solution"
3. L'exécutable sera généré dans `bin\Debug\net8.0-windows\`

### Via ligne de commande
```bash
dotnet build
```

### Créer un exécutable standalone
```bash
dotnet publish -c Release -r win-x64 --self-contained
```

## Utilisation

1. Lancez l'application `VeloFlag.exe`
2. L'application détecte automatiquement votre installation Roblox
3. Si le dossier Roblox est trouvé, le statut s'affiche en vert
4. Ajustez la limite FPS via :
   - Le champ de texte (30-360 FPS)
   - Le slider
5. Cliquez sur "Sauvegarder et Appliquer"
6. Relancez Roblox pour appliquer les changements

## Structure du projet

```
VeloFlag/
├── VeloFlag.csproj          # Fichier projet
├── App.xaml                 # Définition de l'application
├── App.xaml.cs              # Code-behind de l'application
├── MainWindow.xaml          # Interface utilisateur (Dark Mode)
├── MainWindow.xaml.cs       # Logique principale
└── README.md                # Ce fichier
```

## Détails techniques

### Détection Roblox
L'application cherche dans `AppData\Local\Roblox\Versions\` le dossier le plus récent contenant `RobloxPlayerBeta.exe`.

### Manipulation JSON
Utilise `System.Text.Json` pour lire et modifier `ClientAppSettings.json` :
- Conserve tous les flags existants
- Modifie uniquement `DFIntTaskSchedulerTargetFps`
- Formate le JSON proprement

### Gestion des erreurs
- Try-catch sur toutes les opérations de fichiers
- Messages d'erreur clairs pour l'utilisateur
- Validation des entrées FPS (30-360)

## Sécurité

Cette application est conçue pour être 100% sûre :
- Aucune interaction avec les processus en cours d'exécution
- Aucune modification de la mémoire
- Uniquement édition de fichiers de configuration locaux
- Pas de connexion réseau
- Pas de code obscurci

## Licence

Ce projet est fourni à des fins éducatives. Utilisez-le de manière responsable.

## Support

En cas de problème :
- Vérifiez que Roblox est installé
- Vérifiez les permissions d'écriture dans AppData
- Consultez les messages d'erreur affichés par l'application
