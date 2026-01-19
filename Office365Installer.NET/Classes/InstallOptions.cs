using System.ComponentModel;

namespace Office365Installer.NET.Classes;

public class InstallOptions : INotifyPropertyChanged
{
    private bool _isSelected;
    public string Name { get; set; }

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected == value) return;
            _isSelected = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}