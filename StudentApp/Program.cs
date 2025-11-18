using System;

class Program
{
    static void Main(string[] args)
    {
        // Create first object
        Student s1 = new Student();
        s1.name = "Ram";
        s1.age = 20;
        s1.address = "Kathmandu";

        // Create second object
        Student s2 = new Student();
        s2.name = "Sita";
        s2.age = 22;
        s2.address = "Lalitpur";

        // Display values of first object
        Console.WriteLine("Student 1 Details:");
        Console.WriteLine("Name: " + s1.name);
        Console.WriteLine("Age: " + s1.age);
        Console.WriteLine("Address: " + s1.address);

        Console.WriteLine();

        // Display values of second object
        Console.WriteLine("Student 2 Details:");
        Console.WriteLine("Name: " + s2.name);
        Console.WriteLine("Age: " + s2.age);
        Console.WriteLine("Address: " + s2.address);

        Console.WriteLine();

        // Display static field
        Console.WriteLine("College Name: " + Student.collegeName);
    }
}
