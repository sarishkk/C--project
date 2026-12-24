using System;
using System.Data.SqlTypes;
class Test
{
    private string subjectName;
    private bool isPassed;
    public string SubjectName
    {
        get { return subjectName; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(nameof(SubjectName), "Название предмета не может быть пустым!");
            subjectName = value;
        }
    }
    public bool IsPassed { get; set; }
    public Test(string subjectName, bool isPassed)
    {
        SubjectName = subjectName;
        IsPassed = isPassed;
    }
    public Test()
    {
        subjectName = "Не указанно";
        isPassed = false;
    }
    public override string ToString()
    {
        string statusText = IsPassed ? "сдан" : "не сдан";
        return $"Прежмет:{SubjectName} , зачет: {statusText}";
    }
}

