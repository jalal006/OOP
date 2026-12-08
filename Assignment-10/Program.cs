using CollectionsApp.Models;
using System.Linq;

Console.WriteLine("List");

List<Student> students = new();

students.Add(new Student(101, "Ana Lopez", 20, "Computer Science"));
students.Add(new Student(102, "Luis Perez", 22, "Mathematics"));

students.AddRange(
[
    new Student(103, "Sara Kim", 21, "Physics"),
    new Student(104, "Omar Diaz", 23, "Engineering")
]);

students.Insert(1, new Student(105, "Mia Chen", 19, "Biology"));

Console.WriteLine($"Student count: {students.Count}");
Console.WriteLine($"First student: {students[0]}");

foreach (Student student in students)
{
    Console.WriteLine(student);
}

Student? computerScienceStudent =
    students.Find(student => student.Major == "Computer Science");

if (computerScienceStudent is not null)
{
    Console.WriteLine($"Found: {computerScienceStudent}");
}

List<Student> olderStudents =
    students.FindAll(student => student.Age >= 21);

Console.WriteLine("Students age 21 or older:");
foreach (Student student in olderStudents)
{
    Console.WriteLine(student);
}

List<Student> studentsAtLeast22 =
    students.FindAll(student => student.Age >= 22);

Console.WriteLine("Students age 22 or older:");
foreach (Student student in studentsAtLeast22)
{
    Console.WriteLine(student);
}

bool hasEngineeringStudent =
    students.Exists(student => student.Major == "Engineering");

Console.WriteLine($"Has an engineering student: {hasEngineeringStudent}");

var sortedStudents = students.OrderBy(s => s.Age).ToList();

Console.WriteLine("Sorted by age:");
foreach (Student student in sortedStudents)
{
    Console.WriteLine(student);
}

students.RemoveAt(0);

int removedCount =
    students.RemoveAll(student => student.Major == "Mathematics");

Console.WriteLine($"Removed {removedCount} mathematics student(s).");

int removedBiology =
    students.RemoveAll(student => student.Major == "Biology");

Console.WriteLine($"Removed {removedBiology} biology student(s).");

students.Clear();
Console.WriteLine($"Student count after Clear: {students.Count}");

Console.WriteLine();
Console.WriteLine("Queue");

Queue<Student> registrationQueue = new();

registrationQueue.Enqueue(new Student(201, "Ana Lopez", 20, "Computer Science"));
registrationQueue.Enqueue(new Student(202, "Luis Perez", 22, "Mathematics"));
registrationQueue.Enqueue(new Student(203, "Sara Kim", 21, "Physics"));
registrationQueue.Enqueue(new Student(204, "Omar Diaz", 23, "Engineering"));
registrationQueue.Enqueue(new Student(205, "Mia Chen", 19, "Biology"));

Console.WriteLine($"Students waiting: {registrationQueue.Count}");

Student nextStudent = registrationQueue.Peek();
Console.WriteLine($"Next: {nextStudent}");

Student registeredStudent = registrationQueue.Dequeue();
Console.WriteLine($"Registered: {registeredStudent}");

Student secondRegisteredStudent = registrationQueue.Dequeue();
Console.WriteLine($"Registered: {secondRegisteredStudent}");

Console.WriteLine($"Students still waiting: {registrationQueue.Count}");

if (registrationQueue.TryPeek(out Student? studentAtFront))
{
    Console.WriteLine($"At the front: {studentAtFront}");
}
else
{
    Console.WriteLine("No students are waiting.");
}

Student[] waitingStudents = registrationQueue.ToArray();

foreach (Student student in waitingStudents)
{
    Console.WriteLine(student);
}

while (registrationQueue.TryDequeue(out Student? currentStudent))
{
    Console.WriteLine($"Registering: {currentStudent}");
}

Console.WriteLine($"Finished with {registrationQueue.Count} student(s).");

Student sara = new(206, "Sara Kim", 21, "Physics");
registrationQueue.Enqueue(sara);

Console.WriteLine($"Sara is queued: {registrationQueue.Contains(sara)}");

registrationQueue.Clear();

Console.WriteLine();
Console.WriteLine("Stack");

Stack<Student> recentlyViewedStudents = new();

recentlyViewedStudents.Push(
    new Student(301, "Ana Lopez", 20, "Computer Science"));
recentlyViewedStudents.Push(
    new Student(302, "Luis Perez", 22, "Mathematics"));
recentlyViewedStudents.Push(
    new Student(303, "Sara Kim", 21, "Physics"));
recentlyViewedStudents.Push(
    new Student(304, "Omar Diaz", 23, "Engineering"));

Console.WriteLine($"History size: {recentlyViewedStudents.Count}");

Student topStudent = recentlyViewedStudents.Peek();
Console.WriteLine($"Most recently viewed: {topStudent}");

Student removedStudent = recentlyViewedStudents.Pop();
Console.WriteLine($"Removed from history: {removedStudent}");

Student secondRemovedStudent = recentlyViewedStudents.Pop();
Console.WriteLine($"Removed from history: {secondRemovedStudent}");

if (recentlyViewedStudents.TryPeek(out Student? top))
{
    Console.WriteLine($"Top: {top}");
}

while (recentlyViewedStudents.TryPop(out Student? currentStudent))
{
    Console.WriteLine($"Undo view of: {currentStudent}");
}

Student omar = new(305, "Omar Diaz", 23, "Engineering");
recentlyViewedStudents.Push(omar);

Console.WriteLine(
    $"Omar is in the stack: {recentlyViewedStudents.Contains(omar)}");

Student[] history = recentlyViewedStudents.ToArray();

foreach (Student student in history)
{
    Console.WriteLine(student);
}

recentlyViewedStudents.Clear();

Console.WriteLine();
Console.WriteLine("Dictionary");

Dictionary<int, Student> studentsById = new();

studentsById.Add(
    401,
    new Student(401, "Ana Lopez", 20, "Computer Science"));

studentsById.Add(
    402,
    new Student(402, "Luis Perez", 22, "Mathematics"));

bool wasAdded = studentsById.TryAdd(
    402,
    new Student(402, "Different Student", 22, "Mathematics"));

Console.WriteLine($"Added duplicate ID: {wasAdded}");

studentsById[403] = new Student(403, "Sara Kim", 21, "Physics");

Student ana = studentsById[401];
Console.WriteLine(ana);

if (studentsById.TryGetValue(402, out Student? luis))
{
    Console.WriteLine($"Found: {luis}");
}
else
{
    Console.WriteLine("Student 402 was not found.");
}

Console.WriteLine(
    $"Contains student 401: {studentsById.ContainsKey(401)}");

Console.WriteLine(
    $"Contains Ana: {studentsById.ContainsValue(ana)}");

foreach (int studentId in studentsById.Keys)
{
    Console.WriteLine($"Key: {studentId}");
}

foreach (Student student in studentsById.Values)
{
    Console.WriteLine($"Value: {student}");
}

foreach (KeyValuePair<int, Student> entry in studentsById)
{
    Console.WriteLine($"{entry.Key}: {entry.Value}");
}

studentsById[403] =
    new Student(403, "Sara Kim", 22, "Data Science");

Console.WriteLine($"Updated: {studentsById[403]}");

if (studentsById.TryGetValue(404, out Student? missingStudent))
{
    Console.WriteLine($"Found: {missingStudent}");
}
else
{
    Console.WriteLine("Student 404 was not found.");
}

bool wasRemoved = studentsById.Remove(402);
Console.WriteLine($"Student 402 removed: {wasRemoved}");

studentsById.Clear();
Console.WriteLine($"Dictionary count: {studentsById.Count}");
