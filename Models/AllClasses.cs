using System.Collections.ObjectModel;
using LosowanieDoOdpowiedzi.Services;

namespace LosowanieDoOdpowiedzi.Models;

internal class AllClasses
{
    public ObservableCollection<SchoolClass> Classes { get; set; } = new();

    public AllClasses()
    {
        LoadClasses();
    }

    public void LoadClasses()
    {
        Classes.Clear();
        var all = SchoolClassFileService.LoadAllSchoolClasses();

        foreach (var c in all.OrderBy(c => c.Name))
            Classes.Add(c);
    }
}
