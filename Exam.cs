using System;
class Exam : IDateAndCopy
{
    public string name {  get; set; }
    public int mark { get; set;  }
    public DateTime examDate { get; set; }

    public Exam (string name, int mark, DateTime examDate)
    {
        this.name = name;
        this.mark = mark;
        this.examDate= examDate;
    }

    public Exam()
    {
        name = "Неизестно";
        mark = 0;
        examDate = new DateTime(2000, 1, 1);
    }

    public override string ToString()
    {
        return $"Название предмета: {name}, Оценка: {mark}, Дата экзамена: {examDate}";
    }
}