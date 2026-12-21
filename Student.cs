using System;
public class Student
{
    private Person person;
    private Education education;
    private int group;
    private Exam[] info;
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
        set { return education = value; }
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
}

