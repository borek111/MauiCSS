using LosowanieDoOdpowiedzi.Models;
using LosowanieDoOdpowiedzi.Services;

namespace LosowanieDoOdpowiedzi.Views;

[QueryProperty(nameof(ClassName), nameof(ClassName))]
public partial class StudentListPage : ContentPage
{
    private SchoolClass? _schoolClass;

    public string ClassName
    {
        set => LoadClass(value);
    }

    public StudentListPage()
    {
        InitializeComponent();
    }

    private void LoadClass(string className)
    {
        _schoolClass = SchoolClassFileService.LoadSchoolClassByName(className);
        if (_schoolClass != null)
        {
            ClassNameLabel.Text = $"Klasa: {_schoolClass.Name}";
            RefreshList();
        }
    }

    protected override void OnAppearing()
    {
        if (_schoolClass != null)
            RefreshList();
    }

    private void RefreshList()
    {
        StudentCollectionView.ItemsSource = _schoolClass!.Students
            .OrderBy(s => s.Number)
            .ToList();
    }

    private async void OnAddStudentClicked(object? sender, EventArgs e)
    {
        if (_schoolClass == null) return;

        var name = StudentNameEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlert("Blad", "Wpisz imie i nazwisko ucznia", "OK");
            return;
        }

        SchoolClassFileService.AddStudent(_schoolClass, name);

        StudentNameEntry.Text = string.Empty;
        RefreshList();
    }

    private async void OnEditStudentClicked(object? sender, EventArgs e)
    {
        if (_schoolClass == null) return;

        if (sender is Button btn && btn.CommandParameter is int studentNumber)
        {
            var student = _schoolClass.Students.FirstOrDefault(s => s.Number == studentNumber);
            if (student == null) return;

            var newName = await DisplayPromptAsync(
                "Edytuj ucznia",
                "Podaj nowe imie i nazwisko:",
                initialValue: student.Name,
                accept: "Zapisz",
                cancel: "Anuluj");

            if (string.IsNullOrWhiteSpace(newName)) return;

            student.Name = newName.Trim();
            SchoolClassFileService.SaveSchoolClass(_schoolClass);
            RefreshList();
        }
    }

    private async void OnDeleteStudentClicked(object? sender, EventArgs e)
    {
        if (_schoolClass == null) return;

        if (sender is Button btn && btn.CommandParameter is int studentNumber)
        {
            var student = _schoolClass.Students.FirstOrDefault(s => s.Number == studentNumber);
            if (student == null) return;

            bool confirm = await DisplayAlert(
                "Potwierdz usuniecie",
                $"Czy usunac ucznia \"{student.Name}\"?",
                "Usun",
                "Anuluj");

            if (!confirm) return;

            _schoolClass.Students.Remove(student);
            SchoolClassFileService.SaveSchoolClass(_schoolClass);
            RefreshList();
        }
    }
}