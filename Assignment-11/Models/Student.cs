namespace GenericsApp.Models;

public record Student(int Id, string FullName, int Age) : IEntity;
