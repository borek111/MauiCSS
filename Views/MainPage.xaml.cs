using LosowanieDoOdpowiedzi.Models;
using LosowanieDoOdpowiedzi.Services;

namespace LosowanieDoOdpowiedzi.Views;

public partial class MainPage : ContentPage
{
    private const string SelectedClassKey = "SelectedClassName";
    private SchoolClass? _currentClass;
    private List<SchoolClass> _classes = [];
    private bool _isLoading;

    public MainPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        LoadClasses();
    }

    private void LoadClasses()
    {
        _isLoading = true;

        _classes = SchoolClassFileService.LoadAllSchoolClasses().OrderBy(c => c.Name).ToList();
        ClassPicker.Items.Clear();

        foreach (var c in _classes)
            ClassPicker.Items.Add(c.Name);

        if (_currentClass != null)
        {
            var idx = _classes.FindIndex(c => c.Name == _currentClass.Name);
            if (idx >= 0)
            {
                _currentClass = _classes[idx];
                ClassPicker.SelectedIndex = idx;
            }
            else
            {
                _currentClass = null;
                Preferences.Default.Remove(SelectedClassKey);
            }
        }
        else
        {
            RestoreSelectedClass();
        }

        UpdateVisibility();
        _isLoading = false;
    }

    private void RestoreSelectedClass()
    {
        var savedName = Preferences.Default.Get(SelectedClassKey, string.Empty);
        if (string.IsNullOrWhiteSpace(savedName)) return;

        var idx = _classes.FindIndex(c => c.Name == savedName);
        if (idx >= 0)
        {
            _currentClass = _classes[idx];
            ClassPicker.SelectedIndex = idx;
        }
        else
        {
            Preferences.Default.Remove(SelectedClassKey);
        }
    }

    private void UpdateVisibility()
    {
        bool hasClasses = _classes.Count > 0;
        bool hasSelected = _currentClass != null;

        NoClassFrame.IsVisible = !hasClasses;
        LuckyNumberFrame.IsVisible = hasSelected;
        StatsFrame.IsVisible = hasSelected;
        ActionButtonsFrame.IsVisible = hasSelected;

        if (hasSelected)
        {
            UpdateStatistics();
            UpdateLuckyNumberDisplay();
        }
    }

    private void UpdateStatistics()
    {
        if (_currentClass == null) return;

        TotalStudentsLabel.Text = _currentClass.Students.Count.ToString();
        PresentStudentsLabel.Text = _currentClass.Students.Count(s => s.IsPresent).ToString();
        AvailableStudentsLabel.Text = _currentClass.GetAvailableStudents().Count.ToString();
        AnsweredStudentsLabel.Text = _currentClass.Students.Count(s => s.WasAnswered).ToString();
    }

    private void UpdateLuckyNumberDisplay()
    {
        if (_currentClass == null) return;

        var isValid = _currentClass.LuckyNumberDate.Date == DateTime.Today;

        if (isValid && _currentClass.LuckyNumber > 0)
        {
            LuckyNumberLabel.Text = _currentClass.LuckyNumber.ToString();
            var luckyStudent = _currentClass.Students.FirstOrDefault(s => s.Number == _currentClass.LuckyNumber);
            LuckyNumberInfoLabel.Text = luckyStudent != null
                ? $"({luckyStudent.Name} - zwolniony z odpowiedzi)"
                : "(brak ucznia z tym numerem)";
        }
        else
        {
            LuckyNumberLabel.Text = "-";
            LuckyNumberInfoLabel.Text = "Brak szczesliwego numerka na dzis";
        }
    }

    private void OnClassSelected(object? sender, EventArgs e)
    {
        if (_isLoading) return;

        if (ClassPicker.SelectedIndex < 0 || ClassPicker.SelectedIndex >= _classes.Count)
        {
            _currentClass = null;
            Preferences.Default.Remove(SelectedClassKey);
            UpdateVisibility();
            return;
        }

        _currentClass = _classes[ClassPicker.SelectedIndex];
        Preferences.Default.Set(SelectedClassKey, _currentClass.Name);
        if (SelectedStudentFrame != null) SelectedStudentFrame.IsVisible = false;
        UpdateVisibility();
    }

    private async void OnPickStudentClicked(object? sender, EventArgs e)
    {
        if (_currentClass == null)
        {
            await DisplayAlert("Blad", "Najpierw wybierz klase", "OK");
            return;
        }

        var student = _currentClass.PickAndMarkStudent();

        if (student == null)
        {
            await DisplayAlert("Brak uczniow",
                "Nie ma dostepnych uczniow do wylosowania.\n\n" +
                "Mozliwe przyczyny:\n" +
                "- Wszyscy uczniowie zostali odpytani\n" +
                "- Wszyscy sa nieobecni\n" +
                "- Lista uczniow jest pusta",
                "OK");
            return;
        }

        SelectedStudentLabel.Text = student.ToString();
        SelectedStudentFrame.IsVisible = true;

        SchoolClassFileService.SaveSchoolClass(_currentClass);
        UpdateStatistics();
    }

    private async void OnGenerateLuckyNumber(object? sender, EventArgs e)
    {
        if (_currentClass == null) return;

        if (_currentClass.LuckyNumberDate.Date == DateTime.Today && _currentClass.LuckyNumber > 0)
        {
            bool confirm = await DisplayAlert("Potwierdzenie",
                "Szczesliwy numerek zostal juz wylosowany dzisiaj. Czy chcesz wylosowac nowy?",
                "Tak", "Nie");
            if (!confirm) return;
        }

        _currentClass.GenerateLuckyNumber();
        SchoolClassFileService.SaveSchoolClass(_currentClass);
        UpdateLuckyNumberDisplay();
        UpdateStatistics();

        await DisplayAlert("Szczesliwy numerek",
            $"Dzisiejszy szczesliwy numerek to: {_currentClass.LuckyNumber}", "OK");
    }

    private async void OnManageClassesClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ClassManagementPage));
    }

    private async void OnViewStudentListClicked(object? sender, EventArgs e)
    {
        if (_currentClass == null)
        {
            await DisplayAlert("Blad", "Najpierw wybierz klase", "OK");
            return;
        }

        await Shell.Current.GoToAsync($"{nameof(StudentListPage)}?{nameof(StudentListPage.ClassName)}={_currentClass.Name}");
    }

    private async void OnManageAttendanceClicked(object? sender, EventArgs e)
    {
        if (_currentClass == null)
        {
            await DisplayAlert("Blad", "Najpierw wybierz klase", "OK");
            return;
        }

        await Shell.Current.GoToAsync($"{nameof(AttendancePage)}?{nameof(AttendancePage.ClassName)}={_currentClass.Name}");
    }

    private async void OnResetAnsweredClicked(object? sender, EventArgs e)
    {
        if (_currentClass == null) return;

        bool confirm = await DisplayAlert("Potwierdzenie",
            "Czy na pewno chcesz zresetowac status odpytanych uczniow?",
            "Tak", "Nie");

        if (!confirm) return;

        _currentClass.ResetAnsweredStatus();
        SchoolClassFileService.SaveSchoolClass(_currentClass);
        SelectedStudentFrame.IsVisible = false;
        UpdateStatistics();

        await DisplayAlert("Sukces", "Status odpytanych zostal zresetowany", "OK");
    }

    private async void OnResetAttendanceClicked(object? sender, EventArgs e)
    {
        if (_currentClass == null) return;

        bool confirm = await DisplayAlert("Potwierdzenie",
            "Czy na pewno chcesz zresetowac obecnosc (wszyscy obecni)?",
            "Tak", "Nie");

        if (!confirm) return;

        _currentClass.ResetAttendance();
        SchoolClassFileService.SaveSchoolClass(_currentClass);
        UpdateStatistics();

        await DisplayAlert("Sukces", "Obecnosc zostala zapisana", "OK");
    }

    private void OnRefreshClicked(object? sender, EventArgs e)
    {
        LoadClasses();
    }
}
