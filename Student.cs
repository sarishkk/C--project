using System;
public class Student : Person, IDateAndCopy
{
    private Person person;
    private Education education;
    private ArrayList tests;
    private ArrayList exams;

    public Student(Person person, Education education, int group, Exam[] info)
    {
        this.person = person;
        this.education = education;
        this.group = group;
        this.info = info;
    }
    public Student()
    {
        person = new Person();
        education = Education.Specialist;
        group = 0;
        info = Array.Empty<Exam>();
    }
    public Person Person
    {
        get { return person; }
        set
        {
            if (value == null)
                throw new ArgumentNullException(nameof(value), "Ошибка: Пустые поля");
            person = value;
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
    public Exam[] Info
    {
        get { return info; }
        set
        {
            if (value == null)
                throw new ArgumentNullException(nameof(value), "Ошибка: Пустые поля");
            info = value;
        }
    }
    public double Average
    {
        get
        {
            if (info == null || info.Length == 0)
                return 0;
            double sum = 0;
            int count = 0;

            foreach (var inf in info)
            {
                if (inf != null)
                {
                    sum += inf.mark;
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
    public void AddExams(params Exam[] exams)
    {
        if (exams == null || exams.Length == 0)
            return;
        int oldLength = info.Length;
        Array.Resize(ref info, oldLength + exams.Length);

        for (int i = 0; i < exams.Length; i++)
        {
            info[oldLength + i] = exams[i];
        }
    }
    public override string ToString()
    {
        string examsStr;

        if (info == null || info.Length == 0)
        {
            examsStr = "нет экзаменов";
        }
        else
        {
            var parts = new string[info.Length];
            for (int i = 0; i < info.Length; i++)
            {
                parts[i] = info[i] != null ? info[i].ToString() : "null";
            }
            examsStr = string.Join(", ", parts);
        }

        return $"Студент: {person}, Форма обучения: {education}, " +
           $"Группа: {group}, Экзамены: [{examsStr}], " +
           $"Средний балл: {Average:F2}";
    }
    public virtual string ToShortString()
    {
        return $"Студент: {person}, Форма обучения: {education}, " +
               $"Группа: {group}, Средний балл: {Average:F2}";
    }
}

