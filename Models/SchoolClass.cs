namespace LosowanieDoOdpowiedzi.Models;

internal class SchoolClass
{
    private static readonly Random RandomGenerator = new();

    public string Name { get; set; } = string.Empty;
    public List<Student> Students { get; set; } = [];
    public int LuckyNumber { get; set; }
    public DateTime LuckyNumberDate { get; set; } = DateTime.MinValue;

    public string StudentCountText => $"{Students.Count} uczniow";

    public void GenerateLuckyNumber()
    {
        if (Students.Count == 0)
        {
            LuckyNumber = 0;
            return;
        }

        var maxNumber = Students.Max(s => s.Number);
        LuckyNumber = RandomGenerator.Next(1, maxNumber + 1);
        LuckyNumberDate = DateTime.Today;
    }

    public void ResetAnsweredStatus()
    {
        foreach (var student in Students)
        {
            student.WasAnswered = false;
            student.AnsweredCounter = 0;
        }
    }

    public void ResetAttendance()
    {
        foreach (var student in Students)
        {
            student.IsPresent = true;
        }
    }

    public Student? PickAndMarkStudent()
    {
        AdvanceAnsweredCounters();
        var available = GetAvailableStudents();
        if (available.Count == 0)
            return null;

        var index = RandomGenerator.Next(available.Count);
        var picked = available[index];

        picked.WasAnswered = true;
        picked.AnsweredCounter = 1;

        return picked;
    }

    public List<Student> GetAvailableStudents()
    {
        bool luckyActive = LuckyNumberDate.Date == DateTime.Today && LuckyNumber > 0;
        return Students
            .Where(s => s.IsPresent
                        && !s.WasAnswered
                        && !(luckyActive && s.Number == LuckyNumber))
            .ToList();
    }

    private void AdvanceAnsweredCounters()
    {
        foreach (var student in Students.Where(s => s.WasAnswered))
        {
            student.AnsweredCounter++;
            if (student.AnsweredCounter > 3)
            {
                student.WasAnswered = false;
                student.AnsweredCounter = 0;
            }
        }
    }
}
