using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace LosowanieDoOdpowiedzi.Models;

internal class Student : INotifyPropertyChanged
{
    private int _number;
    private string _name = string.Empty;
    private bool _isPresent = true;
    private bool _wasAnswered;
    private int _answeredCounter;

    public int Number
    {
        get => _number;
        set { _number = value; OnPropertyChanged(); }
    }

    public string Name
    {
        get => _name;
        set { _name = value; OnPropertyChanged(); }
    }

    public bool IsPresent
    {
        get => _isPresent;
        set
        {
            _isPresent = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(PresenceText));
            OnPropertyChanged(nameof(StatusText));
        }
    }

    public bool WasAnswered
    {
        get => _wasAnswered;
        set
        {
            _wasAnswered = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(StatusText));
        }
    }

    public int AnsweredCounter
    {
        get => _answeredCounter;
        set
        {
            _answeredCounter = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(StatusText));
        }
    }

    public string PresenceText => IsPresent ? "Obecny" : "Nieobecny";

    public string StatusText
    {
        get
        {
            var parts = new List<string>();
            if (!IsPresent) parts.Add("Nieobecny");
            if (WasAnswered) parts.Add($"Odpowiadal ({AnsweredCounter}/3)");
            return parts.Count > 0 ? string.Join(" | ", parts) : "Obecny";
        }
    }

    public override string ToString() => $"{Number}. {Name}";

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
