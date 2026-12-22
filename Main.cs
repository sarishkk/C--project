using System;
class Program
{
    static void Main()
    {
        Student student = new Student();
        Console.WriteLine("ToShortString()");
        Console.WriteLine(student.ToShortString());

        Console.WriteLine("Индексатор");
        Console.WriteLine($"Education.Specialist:      {student[Education.Specialist]}");
        Console.WriteLine($"Education.Bachelor:        {student[Education.Bachelor]}");
        Console.WriteLine($"Education.SecondEducation: {student[Education.SecondEducation]}");

        student.Person = new Person("Сафонова Арина Александровна");
        student.Education = Education.Bachelor;
        student.Group = 101;
        student.Info = new Exam[]
        {
            new Exam("Математика", 5),
            new Exam("Физика", 4)
        };

        Console.WriteLine("ToString() после присвоения свойств");
        Console.WriteLine(student.ToString());

        student.AddExams(
            new Exam("История", 3),
            new Exam("Программирование", 5)
        );

        Console.WriteLine("ToString() после AddExams");
        Console.WriteLine(student.ToString());
    }
}

