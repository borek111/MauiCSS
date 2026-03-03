using LosowanieDoOdpowiedzi.Models;
using LosowanieDoOdpowiedzi.Services;

namespace LosowanieDoOdpowiedzi.Views;

public partial class ClassManagementPage : ContentPage
{
    public ClassManagementPage()
    {
        InitializeComponent();
        BindingContext = new AllClasses();
    }

    protected override void OnAppearing()
    {
        ((AllClasses)BindingContext).LoadClasses();
    }

    private async void OnAddClassClicked(object? sender, EventArgs e)
    {
        var name = NewClassNameEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlert("Blad", "Wpisz nazwe klasy", "OK");
            return;
        }

        if (SchoolClassFileService.SchoolClassExists(name))
        {
            await DisplayAlert("Blad", "Klasa o tej nazwie juz istnieje", "OK");
            return;
        }

        var newClass = new SchoolClass { Name = name };
        SchoolClassFileService.SaveSchoolClass(newClass);

        NewClassNameEntry.Text = string.Empty;
        ((AllClasses)BindingContext).LoadClasses();
    }

    private async void OnViewStudentsClicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is string className)
        {
            var encoded = Uri.EscapeDataString(className);
            await Shell.Current.GoToAsync($"{nameof(StudentListPage)}?{nameof(StudentListPage.ClassName)}={encoded}");
        }
    }

    private async void OnEditClassClicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is string className)
        {
            var newName = await DisplayPromptAsync(
                "Edytuj klase",
                "Podaj nowa nazwe klasy:",
                initialValue: className,
                accept: "Zapisz",
                cancel: "Anuluj");

            if (string.IsNullOrWhiteSpace(newName) || newName == className)
                return;

            if (SchoolClassFileService.SchoolClassExists(newName))
            {
                await DisplayAlert("Blad", "Klasa o tej nazwie juz istnieje", "OK");
                return;
            }

            SchoolClassFileService.RenameSchoolClass(className, newName);
            ((AllClasses)BindingContext).LoadClasses();
        }
    }

    private async void OnDeleteClassClicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is string className)
        {
            bool confirm = await DisplayAlert(
                "Potwierdz usuniecie",
                $"Czy na pewno chcesz usunac klase \"{className}\"? Tej operacji nie mozna cofnac.",
                "Usun",
                "Anuluj");

            if (!confirm) return;

            SchoolClassFileService.DeleteSchoolClass(className);
            ((AllClasses)BindingContext).LoadClasses();
        }
    }
}
