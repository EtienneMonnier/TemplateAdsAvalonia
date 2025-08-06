using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using Advantage.Data.Provider;
using TemplateAdsAvalonia.Models;

namespace TemplateAdsAvalonia.Services;

public class DatabaseService
{
    private string? _connectionString;

    public async Task<bool> InitializeAsync()
    {
        try
        {
            Console.WriteLine("=== Initialisation de la base de données ===");
            Console.WriteLine($"Répertoire de base: {AppDomain.CurrentDomain.BaseDirectory}");
            
            string iniPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ADS.INI");
            Console.WriteLine($"Recherche ADS.INI à: {iniPath}");
            
            if (!File.Exists(iniPath))
            {
                Console.WriteLine("ADS.INI non trouvé dans le répertoire de base");
                throw new FileNotFoundException("Fichier ADS.INI introuvable");
            }
            
            Console.WriteLine($"ADS.INI trouvé à: {iniPath}");
            _connectionString = await BuildConnectionStringAsync(iniPath);
            Console.WriteLine($"Chaîne de connexion construite: {_connectionString}");
            
            // Test de connexion
            using (var testConn = new AdsConnection(_connectionString))
            {
                Console.WriteLine("Test de connexion à la base de données...");
                testConn.Open();
                Console.WriteLine("Connexion réussie !");
                testConn.Close();
            }
            
            return !string.IsNullOrEmpty(_connectionString);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de l'initialisation: {ex.Message}");
            Console.WriteLine($"StackTrace: {ex.StackTrace}");
            return false;
        }
    }

    public async Task<(string version, DateTime? lastRoutineDate)> GetDatabaseInfoAsync()
    {
        if (string.IsNullOrEmpty(_connectionString))
            throw new InvalidOperationException("Database non initialisée");

        try
        {
            Console.WriteLine("=== Récupération des informations de base de données ===");
            
            return await Task.Run(() =>
            {
                using var conn = new AdsConnection(_connectionString);
                conn.Open();
                Console.WriteLine("Connexion ouverte avec succès");

                string version = "Non trouvée";
                DateTime? lastRoutineDate = null;

                // D'abord, vérifier si la table CHECK existe
                try
                {
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT COUNT(*) FROM CHECK";
                        Console.WriteLine($"Test d'existence de la table CHECK: {cmd.CommandText}");
                        var count = cmd.ExecuteScalar();
                        Console.WriteLine($"Table CHECK existe, nombre d'enregistrements: {count}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Table CHECK n'existe pas ou erreur d'accès: {ex.Message}");
                    
                    // Essayer d'autres tables communes dans ADS
                    string[] tablesToTry = { "SYSTEM", "CONFIG", "SETTINGS", "INFO" };
                    foreach (var tableName in tablesToTry)
                    {
                        try
                        {
                            using var cmd = conn.CreateCommand();
                            cmd.CommandText = $"SELECT COUNT(*) FROM {tableName}";
                            Console.WriteLine($"Test table {tableName}: {cmd.CommandText}");
                            var count = cmd.ExecuteScalar();
                            Console.WriteLine($"Table {tableName} existe avec {count} enregistrements");
                        }
                        catch
                        {
                            Console.WriteLine($"Table {tableName} n'existe pas");
                        }
                    }
                    
                    return ("Table CHECK introuvable", null);
                }

                // Récupérer la version de la base de données
                try
                {
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT TOP 1 VERSION FROM CHECK";
                        Console.WriteLine($"Exécution de la requête: {cmd.CommandText}");
                        
                        using var reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            version = reader.IsDBNull(0) ? "Non définie" : reader.GetValue(0)?.ToString() ?? "Non définie";
                            Console.WriteLine($"Version trouvée: {version}");
                        }
                        else
                        {
                            Console.WriteLine("Aucun enregistrement trouvé dans CHECK pour VERSION");
                            version = "Aucun enregistrement";
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur lors de la récupération de la version: {ex.Message}");
                    
                    // Essayer avec d'autres noms de colonnes possibles
                    string[] versionColumns = { "VER", "DB_VERSION", "SYSTEM_VERSION", "RELEASE" };
                    foreach (var colName in versionColumns)
                    {
                        try
                        {
                            using var cmd = conn.CreateCommand();
                            cmd.CommandText = $"SELECT TOP 1 {colName} FROM CHECK";
                            Console.WriteLine($"Essai avec colonne {colName}: {cmd.CommandText}");
                            
                            using var reader = cmd.ExecuteReader();
                            if (reader.Read())
                            {
                                version = reader.IsDBNull(0) ? "Non définie" : reader.GetValue(0).ToString();
                                Console.WriteLine($"Version trouvée avec {colName}: {version}");
                                break;
                            }
                        }
                        catch (Exception ex2)
                        {
                            Console.WriteLine($"Erreur avec colonne {colName}: {ex2.Message}");
                        }
                    }
                    
                    if (version == "Non trouvée")
                    {
                        version = $"Erreur: {ex.Message}";
                    }
                }

                // Récupérer la date des dernières routines
                try
                {
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT TOP 1 DATUM FROM CHECK";
                        Console.WriteLine($"Exécution de la requête: {cmd.CommandText}");
                        
                        using var reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            if (!reader.IsDBNull(0))
                            {
                                // Essayer différents formats de date selon le type de données ADS
                                var dateValue = reader.GetValue(0);
                                Console.WriteLine($"Type de données DATUM: {dateValue.GetType()}, Valeur: {dateValue}");
                                
                                if (dateValue is DateTime dateTime)
                                {
                                    lastRoutineDate = dateTime;
                                    Console.WriteLine($"Date trouvée (DateTime): {lastRoutineDate}");
                                }
                                else if (dateValue is string dateString)
                                {
                                    Console.WriteLine($"Date trouvée (String): {dateString}");
                                    if (DateTime.TryParse(dateString, out var parsedDate))
                                    {
                                        lastRoutineDate = parsedDate;
                                        Console.WriteLine($"Date parsée: {lastRoutineDate}");
                                    }
                                    else
                                    {
                                        Console.WriteLine($"Impossible de parser la date: {dateString}");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine($"Type de données non géré pour DATUM: {dateValue.GetType()}");
                                }
                            }
                            else
                            {
                                Console.WriteLine("DATUM est NULL dans la base de données");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Aucun enregistrement trouvé dans CHECK pour DATUM");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur lors de la récupération de la date: {ex.Message}");
                    
                    // Essayer avec d'autres noms de colonnes possibles
                    string[] dateColumns = { "DATE", "LAST_UPDATE", "TIMESTAMP", "CREATED", "MODIFIED" };
                    foreach (var colName in dateColumns)
                    {
                        try
                        {
                            using var cmd = conn.CreateCommand();
                            cmd.CommandText = $"SELECT TOP 1 {colName} FROM CHECK";
                            Console.WriteLine($"Essai avec colonne {colName}: {cmd.CommandText}");
                            
                            using var reader = cmd.ExecuteReader();
                            if (reader.Read() && !reader.IsDBNull(0))
                            {
                                var dateValue = reader.GetValue(0);
                                if (dateValue is DateTime dt)
                                {
                                    lastRoutineDate = dt;
                                    Console.WriteLine($"Date trouvée avec {colName}: {lastRoutineDate}");
                                    break;
                                }
                                else if (dateValue is string ds && DateTime.TryParse(ds, out var parsed))
                                {
                                    lastRoutineDate = parsed;
                                    Console.WriteLine($"Date trouvée avec {colName}: {lastRoutineDate}");
                                    break;
                                }
                            }
                        }
                        catch (Exception ex2)
                        {
                            Console.WriteLine($"Erreur avec colonne {colName}: {ex2.Message}");
                        }
                    }
                }

                Console.WriteLine($"Résultat final - Version: {version}");
                Console.WriteLine($"Résultat final - Date: {lastRoutineDate?.ToString("dd/MM/yyyy HH:mm") ?? "Non définie"}");
                
                return (version, lastRoutineDate);
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur générale lors de la récupération des informations: {ex.Message}");
            throw;
        }
    }

    private static async Task<string> BuildConnectionStringAsync(string iniPath)
    {
        Console.WriteLine($"Lecture du fichier INI: {iniPath}");
        string[] lines = await File.ReadAllLinesAsync(iniPath);
        Console.WriteLine($"Fichier INI lu, {lines.Length} lignes trouvées");
        
        string dbPath = string.Empty;
        foreach (var line in lines)
        {
            Console.WriteLine($"Ligne INI: {line}");
            if (line.Trim().StartsWith("RENTSONO_ADT=", StringComparison.OrdinalIgnoreCase))
            {
                dbPath = line.Split('=')[1].Split(';')[0].Trim();
                Console.WriteLine($"Chemin de base trouvé: {dbPath}");
                break;
            }
        }
        
        if (string.IsNullOrEmpty(dbPath))
        {
            Console.WriteLine("ERREUR: Chemin de base de données introuvable dans ADS.INI");
            throw new Exception("Chemin de base de données introuvable dans ADS.INI");
        }
        
        string connectionString = $"Data Source={dbPath};TableType=ADT;ServerType=REMOTE;User ID=adssys;Password=;";
        Console.WriteLine($"Chaîne de connexion générée: {connectionString}");
        return connectionString;
    }

    /// <summary>
    /// Récupère les statistiques de toutes les tables ADT (nom, nombre de colonnes, nombre de lignes)
    /// </summary>
    public async Task<List<TableStatistic>> GetTablesStatisticsAsync()
    {
        if (string.IsNullOrEmpty(_connectionString))
            throw new InvalidOperationException("Database non initialisée");

        try
        {
            Console.WriteLine("=== Récupération des statistiques des tables ADT ===");
            
            return await Task.Run(() =>
            {
                var tablesStats = new List<TableStatistic>();
                
                // Extraire le chemin de la base de données depuis la chaîne de connexion
                string dataSourcePath = ExtractDataSourcePath(_connectionString);
                Console.WriteLine($"Chemin de la base de données: {dataSourcePath}");
                
                if (!Directory.Exists(dataSourcePath))
                {
                    Console.WriteLine($"Le répertoire {dataSourcePath} n'existe pas");
                    return tablesStats;
                }
                
                // Lister tous les fichiers .ADT dans le répertoire
                string[] adtFiles = Directory.GetFiles(dataSourcePath, "*.ADT", SearchOption.TopDirectoryOnly);
                Console.WriteLine($"{adtFiles.Length} fichiers .ADT trouvés");
                
                using var conn = new AdsConnection(_connectionString);
                conn.Open();
                
                foreach (string filePath in adtFiles)
                {
                    string tableName = Path.GetFileNameWithoutExtension(filePath);
                    Console.WriteLine($"Analyse de la table: {tableName}");
                    
                    try
                    {
                        int columnCount = 0;
                        int rowCount = 0;
                        bool hasIndex = false;
                        
                        // Vérifier si le fichier index .ADI correspondant existe
                        string adiPath = Path.ChangeExtension(filePath, ".ADI");
                        hasIndex = File.Exists(adiPath);
                        
                        // Récupérer le nombre de colonnes
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.CommandText = $"SELECT TOP 1 * FROM {tableName}";
                            using var reader = cmd.ExecuteReader();
                            columnCount = reader.FieldCount;
                        }
                        
                        // Récupérer le nombre de lignes
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.CommandText = $"SELECT COUNT(*) FROM {tableName}";
                            var result = cmd.ExecuteScalar();
                            rowCount = Convert.ToInt32(result);
                        }
                        
                        var tableInfo = new TableStatistic(tableName, columnCount, rowCount, hasIndex, "✅ Accessible");
                        tablesStats.Add(tableInfo);
                        Console.WriteLine($"Table {tableName}: {columnCount} colonnes, {rowCount} lignes, Index: {(hasIndex ? "Oui" : "Non")}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Erreur lors de l'analyse de {tableName}: {ex.Message}");
                        
                        bool hasIndex = File.Exists(Path.ChangeExtension(filePath, ".ADI"));
                        var tableInfo = new TableStatistic
                        {
                            NomTable = tableName,
                            NombreColonnes = -1, // Indique une erreur
                            NombreLignes = -1,   // Indique une erreur
                            IndexADI = hasIndex ? "Oui" : "Non",
                            Statut = $"❌ Erreur: {ex.Message}"
                        };
                        
                        tablesStats.Add(tableInfo);
                    }
                }
                
                // Trier les tables par nom
                tablesStats.Sort((a, b) => string.Compare(a.NomTable, b.NomTable, StringComparison.OrdinalIgnoreCase));
                
                Console.WriteLine($"Total des statistiques collectées: {tablesStats.Count} tables");
                return tablesStats;
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de la récupération des statistiques: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Liste les fichiers ADT disponibles dans le répertoire de base de données
    /// </summary>
    public async Task<List<string>> GetAvailableTablesAsync()
    {
        if (string.IsNullOrEmpty(_connectionString))
            throw new InvalidOperationException("Database non initialisée");

        try
        {
            Console.WriteLine("=== Récupération de la liste des fichiers ADT ===");
            
            return await Task.Run(() =>
            {
                var tables = new List<string>();
                
                // Extraire le chemin de la base de données depuis la chaîne de connexion
                string dataSourcePath = ExtractDataSourcePath(_connectionString);
                Console.WriteLine($"Chemin de la base de données: {dataSourcePath}");
                
                if (!Directory.Exists(dataSourcePath))
                {
                    Console.WriteLine($"Le répertoire {dataSourcePath} n'existe pas");
                    return tables;
                }
                
                // Lister tous les fichiers .ADT dans le répertoire
                string[] adtFiles = Directory.GetFiles(dataSourcePath, "*.ADT", SearchOption.TopDirectoryOnly);
                Console.WriteLine($"{adtFiles.Length} fichiers .ADT trouvés");
                
                foreach (string filePath in adtFiles)
                {
                    string tableName = Path.GetFileNameWithoutExtension(filePath);
                    tables.Add(tableName);
                    Console.WriteLine($"Table ADT trouvée: {tableName}");
                    
                    // Vérifier si le fichier index .ADI correspondant existe
                    string adiPath = Path.ChangeExtension(filePath, ".ADI");
                    if (File.Exists(adiPath))
                    {
                        Console.WriteLine($"  -> Index ADI trouvé: {Path.GetFileName(adiPath)}");
                    }
                    else
                    {
                        Console.WriteLine($"  -> Aucun index ADI pour {tableName}");
                    }
                }
                
                // Trier les tables par nom
                tables.Sort();
                
                Console.WriteLine($"Total de tables ADT trouvées: {tables.Count}");
                return tables;
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de la récupération des fichiers ADT: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Extrait le chemin Data Source de la chaîne de connexion
    /// </summary>
    private string ExtractDataSourcePath(string connectionString)
    {
        try
        {
            // Parse de la chaîne de connexion pour extraire Data Source
            var parts = connectionString.Split(';');
            foreach (var part in parts)
            {
                if (part.Trim().StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase))
                {
                    return part.Split('=')[1].Trim();
                }
            }
            
            throw new ArgumentException("Data Source introuvable dans la chaîne de connexion");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de l'extraction du Data Source: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Charge les données d'une table ADT spécifique
    /// </summary>
    public async Task<(List<string> columns, List<Dictionary<string, object>> rows)> LoadTableDataAsync(string tableName)
    {
        if (string.IsNullOrEmpty(_connectionString))
            throw new InvalidOperationException("Database non initialisée");

        try
        {
            Console.WriteLine($"=== Chargement des données de la table {tableName} ===");
            
            return await Task.Run(() =>
            {
                var columns = new List<string>();
                var rows = new List<Dictionary<string, object>>();
                
                using var conn = new AdsConnection(_connectionString);
                conn.Open();
                
                // D'abord, récupérer la structure de la table
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = $"SELECT TOP 1 * FROM {tableName}";
                    Console.WriteLine($"Requête structure: {cmd.CommandText}");
                    
                    using var reader = cmd.ExecuteReader();
                    
                    // Récupérer les noms des colonnes
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        string columnName = reader.GetName(i);
                        columns.Add(columnName);
                        Console.WriteLine($"Colonne trouvée: {columnName} ({reader.GetFieldType(i).Name})");
                    }
                }
                
                // Ensuite, charger les données (limité pour éviter de surcharger l'interface)
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = $"SELECT TOP 100 * FROM {tableName}";
                    Console.WriteLine($"Requête données: {cmd.CommandText}");
                    
                    using var reader = cmd.ExecuteReader();
                    
                    while (reader.Read())
                    {
                        var row = new Dictionary<string, object>();
                        
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            string columnName = reader.GetName(i);
                            object value = reader.IsDBNull(i) ? "(null)" : reader.GetValue(i);
                            
                            // Convertir les types spéciaux pour l'affichage
                            if (value is byte[] bytes)
                            {
                                value = $"[BLOB {bytes.Length} octets]";
                            }
                            else if (value is DateTime dt)
                            {
                                value = dt.ToString("dd/MM/yyyy HH:mm:ss");
                            }
                            
                            row[columnName] = value;
                        }
                        
                        rows.Add(row);
                    }
                }
                
                Console.WriteLine($"Table {tableName} chargée: {columns.Count} colonnes, {rows.Count} lignes");
                return (columns, rows);
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors du chargement de la table {tableName}: {ex.Message}");
            throw;
        }
    }
}
