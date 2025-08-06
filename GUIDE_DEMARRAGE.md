# Guide de Démarrage Rapide - Template ADS Avalonia

## Étapes pour utiliser ce template

### 1. Cloner/Copier le template
```bash
# Copiez le dossier TemplateAdsAvalonia vers votre nouveau projet
cp -r TemplateAdsAvalonia MonNouveauProjet
cd MonNouveauProjet
```

### 2. Renommer le projet
1. Renommez le fichier `TemplateAdsAvalonia.csproj` → `MonNouveauProjet.csproj`
2. Renommez le fichier `TemplateAdsAvalonia.sln` → `MonNouveauProjet.sln`
3. Modifiez les namespaces dans tous les fichiers .cs :
   - Remplacez `TemplateAdsAvalonia` par `MonNouveauProjet`
4. Modifiez les références dans les fichiers .axaml :
   - Remplacez `xmlns:vm="using:TemplateAdsAvalonia.ViewModels"` par `xmlns:vm="using:MonNouveauProjet.ViewModels"`

### 3. Configurer la base de données ADS
1. Modifiez le fichier `ADS.INI` :
   ```ini
   RENTSONO_ADT=\\votre\chemin\vers\base\de\donnees;
   ```

2. Vérifiez le chemin vers `Advantage.Data.Provider.dll` dans le fichier .csproj

### 4. Test de connexion
1. Compilez le projet : `dotnet build`
2. Lancez l'application : `dotnet run`
3. Cliquez sur "Test Connexion ADS"
4. Vérifiez que les informations s'affichent correctement

### 5. Personnalisation

#### Ajouter vos modèles de données
```csharp
// Dans Models/VotreModele.cs
public class VotreModele : INotifyPropertyChanged
{
    // Vos propriétés...
}
```

#### Étendre DatabaseService
```csharp
// Dans DatabaseService.cs
public async Task<List<VotreModele>> LoadVosDonneesAsync()
{
    // Votre logique de chargement
}
```

#### Adapter l'interface
1. Modifiez `MainWindow.axaml` pour votre interface
2. Adaptez `MainWindowViewModel.cs` pour vos données
3. Mettez à jour le DataGrid avec vos colonnes

### 6. Compilation pour production
```bash
# Debug
dotnet build

# Release Self-Contained
dotnet publish -c Release -r win-x86 --self-contained true
```

## Structure du projet générée

```
MonNouveauProjet/
├── Assets/               # Icônes et ressources
├── Models/              # Modèles de données
│   └── DatabaseInfo.cs
├── Services/            # Services métier
│   └── DatabaseService.cs
├── ViewModels/          # ViewModels MVVM
│   ├── ViewModelBase.cs
│   └── MainWindowViewModel.cs
├── Views/               # Vues Avalonia
│   ├── MainWindow.axaml
│   └── MainWindow.axaml.cs
├── Program.cs           # Point d'entrée
├── App.axaml/cs         # Configuration app
├── ViewLocator.cs       # Localisation vues
├── ADS.INI             # Config base de données
└── README.md           # Documentation
```

## Fonctionnalités incluses

✅ **Interface Avalonia** moderne et responsive  
✅ **Architecture MVVM** avec CommunityToolkit.Mvvm  
✅ **Connexion ADS** avec test de fonctionnement  
✅ **Liste automatique des tables ADT** : L'application scanne le répertoire et liste tous les fichiers .ADT
✅ **Sélection de table** : ComboBox pour choisir une table à afficher
✅ **Chargement des données** : Affichage en lecture seule des données de la table sélectionnée
✅ **Auto-génération des colonnes** : Le DataGrid s'adapte automatiquement à la structure de chaque table
✅ **Limitation intelligente** : Seules les 100 premières lignes sont chargées pour éviter les problèmes de performance
✅ **DataGrid** prêt pour vos données  
✅ **Configuration 32-bit** et self-contained  
✅ **Compilé pour .NET 8**  
✅ **Gestion d'erreurs** et logs console  

## Commandes utiles

```bash
# Compiler
dotnet build

# Lancer en debug
dotnet run

# Publier en release
dotnet publish -c Release

# Nettoyer
dotnet clean

# Restaurer packages
dotnet restore
```

## Dépannage

### Erreur de connexion ADS
1. Vérifiez le fichier `ADS.INI`
2. Vérifiez que le serveur ADS est accessible
3. Vérifiez les droits d'accès à la base

### Erreur de compilation
1. Vérifiez les namespaces après renommage
2. Vérifiez le chemin vers `Advantage.Data.Provider.dll`
3. Nettoyez et recompilez : `dotnet clean && dotnet build`

### L'application ne démarre pas
1. Vérifiez que .NET 8 Runtime est installé
2. Vérifiez les dépendances 32-bit sur le système cible
3. Lancez depuis la console pour voir les erreurs
