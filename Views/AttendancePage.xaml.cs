using LosowanieDoOdpowiedzi.Models;
using LosowanieDoOdpowiedzi.Services;

namespace LosowanieDoOdpowiedzi.Views;

[QueryProperty(nameof(ClassName), nameof(ClassName))]
public partial class AttendancePage : ContentPage
{
    private SchoolClass? _schoolClass;

    public string ClassName
    {
        set => LoadClass(value);
    }

    public AttendancePage()
    {
        InitializeComponent();
    }

    private void LoadClass(string className)
    {
        _schoolClass = SchoolClassFileService.LoadSchoolClassByName(className);
        if (_schoolClass != null)
        {
            ClassNameLabel.Text = $"Klasa: {_schoolClass.Name}";
            LoadAttendance();
        }
    }

    protected override void OnAppearing()
    {
        if (_schoolClass != null)
            LoadAttendance();
    }

    private void LoadAttendance()
    {
        AttendanceListView.ItemsSource = _schoolClass!.Students
            .OrderBy(s => s.Number)
            .ToList();
    }

    private void OnAllPresentClicked(object? sender, EventArgs e)
    {
        if (_schoolClass == null) return;

        foreach (var student in _schoolClass.Students)
            student.IsPresent = true;

        LoadAttendance();
    }

    private void OnAllAbsentClicked(object? sender, EventArgs e)
    {
        if (_schoolClass == null) return;

        foreach (var student in _schoolClass.Students)
            student.IsPresent = false;

        LoadAttendance();
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        if (_schoolClass == null) return;

        SchoolClassFileService.SaveSchoolClass(_schoolClass);
        await DisplayAlert("Zapisano", "Obecnosc zostala zapisana", "OK");
    }
}
