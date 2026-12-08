namespace CollectionsApp.Models;

public class Student
{
    public int Id { get; }
    public string FullName { get; }
    public int Age { get; }
    public string Major { get; }

    public Student(int id, string fullName, int age, string major)
    {
        Id = id;
        FullName = fullName;
        Age = age;
        Major = major;
    }

    public override string ToString()
    {
        return $"#{Id} - {FullName}, {Age}, {Major}";
    }
}
