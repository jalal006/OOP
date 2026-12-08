using GenericsApp.Data;
using GenericsApp.Models;

var students = new InMemoryRepository<Student>();
students.Add(new Student(1, "Ann Smith", 20));
students.Add(new Student(2, "Sam Peterson", 23));
students.Add(new Student(3, "Mary Kim", 19));

var products = new InMemoryRepository<Product>();
products.Add(new Product(1, "Keyboard", 49.90m));
products.Add(new Product(2, "Monitor", 199.99m));

Console.WriteLine($"Students: {students.GetAll().Count}");
Console.WriteLine($"Products: {products.GetAll().Count}");
