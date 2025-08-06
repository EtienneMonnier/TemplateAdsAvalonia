# Template ADS Avalonia

Ce template fournit une base pour créer des applications Avalonia UI connectées à une base de données ADS (Advantage Database Server).

## Fonctionnalités incluses

- ✅ Application Avalonia UI avec interface moderne
- ✅ Architecture MVVM avec CommunityToolkit.Mvvm
- ✅ Connexion à base de données ADS avec test automatique
- ✅ Statistiques complètes des tables ADT (colonnes, lignes, index)
- ✅ DataGrid pour affichage des données et statistiques
- ✅ Configuration 32-bit et self-contained
- ✅ Compilé pour .NET 8
- ✅ Gestion d'erreurs robuste par table

## Prérequis

- .NET 8.0 SDK
- Advantage Database Server
- Fichier `ADS.INI` configuré correctement

## Structure du projet

```
TemplateAdsAvalonia/
├── Assets/               # Ressources (icônes, images)
├── Models/              # Modèles de données (TableStatistic, DatabaseInfo)
├── Services/            # Services (DatabaseService avec statistiques)
├── ViewModels/          # ViewModels MVVM (MainWindowViewModel)
├── Views/               # Vues Avalonia (MainWindow)
├── Program.cs           # Point d'entrée
├── App.axaml/cs         # Configuration application
├── ViewLocator.cs       # Localisation des vues
├── ADS.INI             # Configuration base de données
├── GUIDE_DEMARRAGE.md  # Guide d'utilisation détaillé
├── STATISTIQUES_TABLES.md # Documentation des statistiques
└── TEMPLATE_READY.md   # Informations de mise en œuvre
```

## Configuration

1. **Fichier ADS.INI** : Configurez le chemin vers votre base de données ADS :
   ```ini
   RENTSONO_ADT=\\\\chemin\\vers\\votre\\base;
   ```

2. **Reference ADS** : Vérifiez que la référence vers `Advantage.Data.Provider.dll` dans le fichier `.csproj` pointe vers le bon emplacement.

## Utilisation

1. Clonez ou copiez ce template
2. Renommez le projet selon vos besoins
3. Configurez votre fichier `ADS.INI`
4. Adaptez les modèles et services selon vos données
5. Compilez et testez la connexion

## Test de connexion et statistiques

L'application inclut un système complet de test et d'analyse qui vérifie :
- ✅ La connexion à la base ADS
- ✅ La récupération de la version depuis la table `CHECK`
- ✅ La date des dernières routines depuis la table `CHECK`
- ✅ **Statistiques détaillées pour chaque table ADT :**
  - Nom de la table
  - Nombre de colonnes
  - Nombre de lignes
  - Présence d'index ADI
  - Statut de connexion

### Comment utiliser :
1. Cliquez sur **"Test Connexion ADS"**
2. L'application affiche automatiquement toutes les statistiques
3. Vérifiez visuellement que toutes vos tables sont accessibles

## Personnalisation

### Ajouter vos propres données

1. Créez vos modèles dans le dossier `Models/`
2. Étendez `DatabaseService` pour vos requêtes
3. Adaptez `MainWindowViewModel` pour vos données
4. Modifiez `MainWindow.axaml` pour votre interface

### Exemple de requête personnalisée

```csharp
public async Task<List<VotreModele>> LoadVosDataAsync()
{
    using var conn = new AdsConnection(_connectionString);
    conn.Open();
    
    using var cmd = conn.CreateCommand();
    cmd.CommandText = "SELECT TOP 100 * FROM VOTRE_TABLE"; // Syntaxe ADS avec TOP
    
    using var reader = cmd.ExecuteReader();
    var results = new List<VotreModele>();
    
    while (reader.Read())
    {
        results.Add(new VotreModele
        {
            // Mapper vos colonnes...
        });
    }
    
    return results;
}
```

### Statistiques personnalisées

```csharp
public async Task<TableStatistic> GetTableStatsAsync(string tableName)
{
    using var conn = new AdsConnection(_connectionString);
    conn.Open();
    
    // Compter les lignes
    using var cmd = conn.CreateCommand();
    cmd.CommandText = $"SELECT COUNT(*) FROM {tableName}";
    int rowCount = Convert.ToInt32(cmd.ExecuteScalar());
    
    // Récupérer structure
    cmd.CommandText = $"SELECT TOP 1 * FROM {tableName}";
    using var reader = cmd.ExecuteReader();
    int columnCount = reader.FieldCount;
    
    return new TableStatistic(tableName, columnCount, rowCount, hasIndex, "✅ Accessible");
}
```

## Compilation

### Debug
```bash
dotnet build
```

### Release (Self-contained)
```bash
dotnet publish -c Release -r win-x86 --self-contained true
```

## Notes importantes

- L'application est configurée pour être **32-bit** (PlatformTarget=x86)
- Elle est **self-contained** pour l'inclusion de toutes les dépendances
- Le fichier `ADS.INI` doit être présent dans le répertoire de l'exécutable
- **Syntaxe ADS** : Utiliser `TOP` au lieu de `LIMIT` dans les requêtes SQL
- **Gestion d'erreurs** : Chaque table est testée individuellement
- **Performance** : Les statistiques utilisent une connexion partagée

## Dépendances

- Avalonia UI 11.3.2
- CommunityToolkit.Mvvm 8.2.1
- Advantage.Data.Provider (inclus par référence locale)

## Documentation

- 📖 `GUIDE_DEMARRAGE.md` - Guide complet d'utilisation
- 📊 `STATISTIQUES_TABLES.md` - Documentation des fonctionnalités statistiques
- 🚀 `TEMPLATE_READY.md` - Informations de déploiement et réutilisation

## Support

Ce template est basé sur le projet CorrectFormatPictures et a été épuré pour servir de base à de nouveaux projets ADS/Avalonia.

**Version :** 6 août 2025 - Template complet avec statistiques automatiques des tables ADT.
