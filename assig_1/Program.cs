Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Console.Write("name: ");
string name = Console.ReadLine() ?? string.Empty;

int age;
Console.Write("age: ");
while (!int.TryParse(Console.ReadLine(), out age) || age < 0)
{
    Console.Write("Invalid age. Enter a valid age.: ");
}

Console.Write("Specialization: ");
string specialization = Console.ReadLine() ?? string.Empty;

int grade;
Console.Write("Enter the grade (0-100): ");
while (!int.TryParse(Console.ReadLine(), out grade) || grade < 0 || grade > 100)
{
    Console.Write("The grade is invalid. Enter a value between 0 and 100: ");
}

string letter;
if (grade >= 90) letter = "A";
else if (grade >= 80) letter = "B";
else if (grade >= 70) letter = "C";
else if (grade >= 60) letter = "D";
else letter = "F";

Console.WriteLine();
Console.WriteLine($"name: {name}");
Console.WriteLine($"age: {age}");
Console.WriteLine($"specialization: {specialization}");
Console.WriteLine($"grade: {grade} — letter: {letter}");
Console.WriteLine(grade >= 50 ? "Result: Pass" : "Result: Failed");

