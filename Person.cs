using System;
using System.ComponentModel.DataAnnotations;
class Person
{
    private string name;
    private string secondName;
    private DateTime birthDate;

    public Person(string name, string secondName, DateTime birthDate)
    {
        this.name = name;
        this.secondName = secondName;
        this.birthDate = birthDate;
    }
    public Person()
    {
        name = "Неизестно";
        secondName = "Неизвестно";
        birthDate = new DateTime(2000, 1, 1);
    }
    public string Name
    {
        get { return name; }
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException(nameof(value), "Ошибка: Имя не может быть пустым.");
            name = value;
        }
    }

    public string SecondName
    {
        get { return secondName; }
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException(nameof(value), "Ошибка: Фамилия не может быть пуста.");
            secondName = value;
        }
    }

    public DateTime BirthDate
    {
        get { return birthDate; }
        set
        {
            if (value > DateTime.Today)
                throw new ArgumentException(nameof(value), "Ошибка: Дата рождения не может быть в будущем.");
            birthDate = value;
        }
    }

    public int BirthYear
    {
        get { return birthDate.Year; }
        set
        {
            if (value < 1 || value > DateTime.Today.Year)
                throw new ArgumentException(nameof(value), "Ошибка: Год рождения некорректный.");

            int maxDay = DateTime.DaysInMonth(value, birthDate.Month);
            int day = Math.Min(birthDate.Day, maxDay);

            DateTime updatedDate = new DateTime(value, birthDate.Month, day);
            BirthDate = updatedDate;
        }
    }

    public override string ToString()
    {
        return $"Имя: {name}, Фамилия: {secondName}, Дата рождения: {birthDate}";
    }
    public virtual string ToShortString()
    {
        return $"Имя: {name}, Фамилия: {secondName}";
    }

}


