using LosowanieDoOdpowiedzi.Models;

namespace LosowanieDoOdpowiedzi.Services;

internal static class SchoolClassFileService
{
    private static readonly string SchoolClassesDataFilePath = Path.Combine(FileSystem.AppDataDirectory, "klasy.txt");
    private const string SchoolClassBlockSeparator = "----------------------";

    public static List<SchoolClass> LoadAllSchoolClasses()
    {
        if (!File.Exists(SchoolClassesDataFilePath))
            return [];

        var fileLines = File.ReadAllLines(SchoolClassesDataFilePath);
        var schoolClasses = new List<SchoolClass>();
        var currentSchoolClassLines = new List<string>();

        foreach (var fileLine in fileLines)
        {
            if (fileLine == SchoolClassBlockSeparator)
            {
                if (currentSchoolClassLines.Count > 0)
                {
                    var parsedSchoolClass = ParseSchoolClassFromLines(currentSchoolClassLines);
                    if (parsedSchoolClass != null)
                        schoolClasses.Add(parsedSchoolClass);

                    currentSchoolClassLines.Clear();
                }
            }
            else
            {
                currentSchoolClassLines.Add(fileLine);
            }
        }

        if (currentSchoolClassLines.Count > 0)
        {
            var parsedSchoolClass = ParseSchoolClassFromLines(currentSchoolClassLines);
            if (parsedSchoolClass != null)
                schoolClasses.Add(parsedSchoolClass);
        }

        return schoolClasses;
    }

    public static SchoolClass? LoadSchoolClassByName(string schoolClassName)
        => LoadAllSchoolClasses().FirstOrDefault(schoolClass => schoolClass.Name == schoolClassName);

    public static bool SchoolClassExists(string schoolClassName)
        => LoadAllSchoolClasses().Any(schoolClass => schoolClass.Name == schoolClassName);

    public static int GetNextStudentNumber(SchoolClass schoolClass)
    {
        if (schoolClass.Students.Count == 0)
            return 1;

        var maxExistingStudentNumber = schoolClass.Students.Max(student => student.Number);
        return maxExistingStudentNumber < 1 ? 1 : maxExistingStudentNumber + 1;
    }

    public static Student AddStudent(SchoolClass schoolClass, string studentName)
    {
        var student = new Student
        {
            Number = GetNextStudentNumber(schoolClass),
            Name = studentName.Trim(),
            IsPresent = true
        };

        schoolClass.Students.Add(student);
        SaveSchoolClass(schoolClass);

        return student;
    }

    public static void SaveSchoolClass(SchoolClass schoolClass)
    {
        schoolClass.Students = schoolClass.Students.OrderBy(student => student.Number).ToList();

        var allSchoolClasses = LoadAllSchoolClasses();
        var schoolClassIndex = allSchoolClasses.FindIndex(existingClass => existingClass.Name == schoolClass.Name);

        if (schoolClassIndex >= 0)
            allSchoolClasses[schoolClassIndex] = schoolClass;
        else
            allSchoolClasses.Add(schoolClass);

        SaveAllSchoolClasses(allSchoolClasses);
    }

    public static void DeleteSchoolClass(string schoolClassName)
    {
        var allSchoolClasses = LoadAllSchoolClasses();
        var targetSchoolClass = allSchoolClasses.FirstOrDefault(schoolClass => schoolClass.Name == schoolClassName);

        if (targetSchoolClass != null)
        {
            allSchoolClasses.Remove(targetSchoolClass);
            SaveAllSchoolClasses(allSchoolClasses);
        }
    }

    public static void RenameSchoolClass(string oldSchoolClassName, string newSchoolClassName)
    {
        var allSchoolClasses = LoadAllSchoolClasses();
        var targetSchoolClass = allSchoolClasses.FirstOrDefault(schoolClass => schoolClass.Name == oldSchoolClassName);

        if (targetSchoolClass != null)
        {
            targetSchoolClass.Name = newSchoolClassName;
            SaveAllSchoolClasses(allSchoolClasses);
        }
    }

    private static void SaveAllSchoolClasses(List<SchoolClass> schoolClasses)
    {
        var outputLines = new List<string>();

        foreach (var schoolClass in schoolClasses)
        {
            outputLines.Add(schoolClass.Name);
            outputLines.Add($"{schoolClass.LuckyNumber}|{schoolClass.LuckyNumberDate:yyyy-MM-dd}");

            foreach (var student in schoolClass.Students.OrderBy(student => student.Number))
            {
                outputLines.Add($"{student.Number}|{student.Name}|{student.IsPresent}|{student.WasAnswered}|{student.AnsweredCounter}");
            }

            outputLines.Add(SchoolClassBlockSeparator);
        }

        File.WriteAllLines(SchoolClassesDataFilePath, outputLines);
    }

    private static SchoolClass? ParseSchoolClassFromLines(List<string> schoolClassLines)
    {
        if (schoolClassLines.Count < 2)
            return null;

        var schoolClass = new SchoolClass { Name = schoolClassLines[0] };

        var luckyNumberParts = schoolClassLines[1].Split('|');
        if (luckyNumberParts.Length >= 2)
        {
            if (int.TryParse(luckyNumberParts[0], out var luckyNumber))
                schoolClass.LuckyNumber = luckyNumber;

            if (DateTime.TryParse(luckyNumberParts[1], out var luckyNumberDate))
                schoolClass.LuckyNumberDate = luckyNumberDate;
        }

        var nextAutomaticStudentNumber = 1;

        for (int lineIndex = 2; lineIndex < schoolClassLines.Count; lineIndex++)
        {
            var studentParts = schoolClassLines[lineIndex].Split('|');
            if (studentParts.Length < 2)
                continue;

            int studentNumber;

            if (int.TryParse(studentParts[0], out var parsedStudentNumber) && parsedStudentNumber > 0)
            {
                studentNumber = parsedStudentNumber;
                nextAutomaticStudentNumber = Math.Max(nextAutomaticStudentNumber, parsedStudentNumber + 1);
            }
            else
            {
                studentNumber = nextAutomaticStudentNumber++;
            }

            bool isPresent = true;
            if (studentParts.Length > 2 && bool.TryParse(studentParts[2], out var parsedIsPresent))
                isPresent = parsedIsPresent;

            bool wasAnswered = false;
            if (studentParts.Length > 3 && bool.TryParse(studentParts[3], out var parsedWasAnswered))
                wasAnswered = parsedWasAnswered;

            int answeredCounter = 0;
            if (studentParts.Length > 4 && int.TryParse(studentParts[4], out var parsedAnsweredCounter))
                answeredCounter = parsedAnsweredCounter;

            var student = new Student
            {
                Number = studentNumber,
                Name = studentParts[1],
                IsPresent = isPresent,
                WasAnswered = wasAnswered,
                AnsweredCounter = answeredCounter
            };

            schoolClass.Students.Add(student);
        }

        schoolClass.Students = schoolClass.Students.OrderBy(student => student.Number).ToList();
        return schoolClass;
    }
}