namespace TemplateAdsAvalonia.Models;

public class TableStatistic
{
    public string NomTable { get; set; } = string.Empty;
    public int NombreColonnes { get; set; }
    public int NombreLignes { get; set; }
    public string IndexADI { get; set; } = string.Empty;
    public string Statut { get; set; } = string.Empty;
    
    public TableStatistic() { }
    
    public TableStatistic(string nomTable, int nombreColonnes, int nombreLignes, bool hasIndex, string statut)
    {
        NomTable = nomTable;
        NombreColonnes = nombreColonnes;
        NombreLignes = nombreLignes;
        IndexADI = hasIndex ? "Oui" : "Non";
        Statut = statut;
    }
}
