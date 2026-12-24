using System;
using System.Collections;
using static System.Net.Mime.MediaTypeNames;
public class Student : Person, IDateAndCopy
{
    private Education education;
    private int group;
    private ArrayList tests;
    private ArrayList exams;

    public Student(string firstName, string lastName, DateTime birthDate, Education education, int group) : base(firstName, lastName, birthDate)
    {
        this.education = education;
        Group = group;
        tests = new ArrayList();
        exams = new ArrayList();
    }
    public Student() : base()
    {
        education = Education.Specialist;
        group = 1;
        tests = new ArrayList();
        exams = new ArrayList();
    }
    public Person Person
    {
        get
        {
            return new Person(FirstName, LastName, BirthDate);
        }
        set
        {
            if (value == null)
                throw new ArgumentNullException(nameof(value), "Ошибка: Пустые поля");

            FirstName = value.FirstName;
            LastName = value.LastName;
            BirthDate = value.BirthDate;
        }
    }
    public Education Education
    {
        get { return education; }
        set { education = value; }
    }
    public int Group
    {
        get { return group; }
        set
        {
            if (value <= 0 || value >= 1000)
                throw new ArgumentOutOfRangeException(nameof(value), "Ошибка: Номер группы не может быть");
            group = value;
        }
    }
    public ArrayList Tests
    {
        get { return tests; }
        set
        {
            tests = value ?? throw new ArgumentNullException(nameof(value), "Ошибка: Список зачётов не может быть null");
        }
    }
    public ArrayList Exams
    {
        get { return exams; }
        set
        {
            exams = value ?? throw new ArgumentNullException(nameof(value), "Ошибка: Список экзаменов не может быть null");
        }
    }
    public double Average
    {
        get
        {
            if (exams == null || exams.Count == 0)
                return 0;

            double sum = 0;
            int count = 0;

            foreach (object item in exams)
            {
                if (item is Exam exam)
                {
                    sum += exam.mark;
                    count++;
                }
            }

            return count == 0 ? 0 : sum / count;
        }
    }
    public bool this[Education form]
    {
        get
        {
            return education == form;
        }
    }
    public void AddTests(params Test[] newTests)
    {
        if (newTests == null || newTests.Length == 0)
            return;

        tests ??= new ArrayList();
        foreach (var t in newTests)
        {
            if (t != null)
                tests.Add(t);
        }
    }
    public void AddExams(params Exam[] newExams)
    {
        if (newExams == null || newExams.Length == 0)
            return;

        exams ??= new ArrayList();
        foreach (var e in newExams)
        {
            if (e != null)
                exams.Add(e);
        }
    }
    public override string ToString()
    {
        string testsStr = tests?.Count > 0 ? string.Join(", ", tests.ToArray()) : "нет";
        string examsStr = exams?.Count > 0 ? string.Join(", ", exams.ToArray()) : "нет";

        return $"{ToShortString()}, Зачёты: [{testsStr}], Экзамены: [{examsStr}]";
    }
    public override string ToShortString()
    {
        return $"Студент: {base.ToString()}, Форма обучения: {education}, " +
               $"Группа: {group}, Средний балл: {Average:F2}";
    }
    public override object DeepCopy()
    {
        var copy = new Student(FirstName, LastName, BirthDate, education, group);

        if (tests != null)
        {
            foreach (object item in tests)
            {
                if (item is Test t)
                    copy.tests.Add(t.DeepCopy());
            }
        }

        if (exams != null)
        {
            foreach (object item in exams)
            {
                if (item is Exam e)
                    copy.exams.Add(e.DeepCopy());
            }
        }

        return copy;
    }
}

