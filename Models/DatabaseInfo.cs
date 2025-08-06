using System;
using System.ComponentModel;

namespace TemplateAdsAvalonia.Models;

public class DatabaseInfo : INotifyPropertyChanged
{
    private string _version = string.Empty;
    private DateTime? _lastRoutineDate;

    public string Version
    {
        get => _version;
        set
        {
            _version = value;
            OnPropertyChanged();
        }
    }

    public DateTime? LastRoutineDate
    {
        get => _lastRoutineDate;
        set
        {
            _lastRoutineDate = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
