using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TemplateAdsAvalonia.Services;
using TemplateAdsAvalonia.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace TemplateAdsAvalonia.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly DatabaseService _databaseService;

    [ObservableProperty]
    private string _statusText = "Prêt - Cliquez sur 'Test Connexion' pour vérifier la connexion ADS";

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _databaseVersion = "Non récupérée";

    [ObservableProperty]
    private string _lastRoutineDate = "Non récupérée";

    [ObservableProperty]
    private bool _isDatabaseConnected = false;

    [ObservableProperty]
    private ObservableCollection<TableStatistic> _tablesStatistics = new();

    public MainWindowViewModel()
    {
        _databaseService = new DatabaseService();
    }

    [RelayCommand]
    private async Task TestConnection()
    {
        IsLoading = true;
        StatusText = "Test de connexion à la base de données ADS...";
        
        try
        {
            Console.WriteLine("=== Test de connexion à la base de données ===");
            
            // Initialiser la connexion
            if (!await _databaseService.InitializeAsync())
            {
                StatusText = "❌ Erreur: Impossible de se connecter à la base de données ADS";
                IsDatabaseConnected = false;
                DatabaseVersion = "Erreur de connexion";
                LastRoutineDate = "Erreur de connexion";
                return;
            }

            Console.WriteLine("Connexion établie, récupération des informations...");
            
            // Récupérer les statistiques des tables
            try
            {
                var tablesStats = await _databaseService.GetTablesStatisticsAsync();
                
                TablesStatistics.Clear();
                foreach (var tableStat in tablesStats)
                {
                    TablesStatistics.Add(tableStat);
                }
                
                Console.WriteLine($"Statistiques collectées pour {tablesStats.Count} tables");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur récupération statistiques tables: {ex.Message}");
            }
            
            // Récupérer les informations de la base de données
            var (version, lastDate) = await _databaseService.GetDatabaseInfoAsync();
            
            DatabaseVersion = version;
            LastRoutineDate = lastDate?.ToString("dd/MM/yyyy HH:mm") ?? "Non définie";
            IsDatabaseConnected = true;
            
            StatusText = "✅ Connexion réussie - Voir les statistiques des tables ci-dessous";
            
            Console.WriteLine($"=== Test terminé avec succès ===");
            Console.WriteLine($"Version: {version}");
            Console.WriteLine($"Dernière routine: {LastRoutineDate}");
        }
        catch (Exception ex)
        {
            StatusText = $"❌ Erreur lors du test de connexion: {ex.Message}";
            IsDatabaseConnected = false;
            DatabaseVersion = "Erreur";
            LastRoutineDate = "Erreur";
            Console.WriteLine($"ERREUR dans TestConnection: {ex.Message}");
            Console.WriteLine($"StackTrace: {ex.StackTrace}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void ClearStatus()
    {
        StatusText = "Prêt";
        DatabaseVersion = "Non récupérée";
        LastRoutineDate = "Non récupérée";
        IsDatabaseConnected = false;
        TablesStatistics.Clear();
    }
}
