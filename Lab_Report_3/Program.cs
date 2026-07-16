using System;
using System.Collections.Generic;
using System.IO;

// Employee Class
class Employee
{
    public int Id;
    public string Name;
}

// Delegate
delegate void Notify();

// Event Class
class EmployeeManager
{
    public List<Employee> Employees = new List<Employee>();

    public event Notify EmployeeAdded;

    public void AddEmployee(Employee e)
    {
        Employees.Add(e);
        EmployeeAdded?.Invoke();
    }
}

// Generic Class
class Display<T>
{
    public void Show(T value)
    {
        Console.WriteLine(value);
    }
}

class Program
{
    static void Main()
    {
        // Task 1: Delegate & Event
        EmployeeManager manager = new EmployeeManager();

        manager.EmployeeAdded += () =>
        {
            Console.WriteLine("Employee added successfully!");
        };

        manager.AddEmployee(new Employee { Id = 1, Name = "Samikshya" });
        manager.AddEmployee(new Employee { Id = 2, Name = "Shakshi" });

        // Task 2: Collections
        Console.WriteLine("\nEmployee List:");

        foreach (var emp in manager.Employees)
        {
            Console.WriteLine($"{emp.Id} - {emp.Name}");
        }

        // Search
        Console.WriteLine("\nSearch Result:");

        foreach (var emp in manager.Employees)
        {
            if (emp.Id == 1)
            {
                Console.WriteLine($"{emp.Id} - {emp.Name}");
            }
        }

        // Update
        manager.Employees[0].Name = "Samikshya Saud";

        // Remove
        manager.Employees.RemoveAt(1);

        Console.WriteLine("\nAfter Update & Remove:");

        foreach (var emp in manager.Employees)
        {
            Console.WriteLine($"{emp.Id} - {emp.Name}");
        }

        // Task 3: Generics
        Console.WriteLine("\nGeneric Class:");

        Display<int> num = new Display<int>();
        num.Show(100);

        Display<string> text = new Display<string>();
        text.Show("Hello C#");

        Display<Employee> employee = new Display<Employee>();
        employee.Show(manager.Employees[0]);

        // Task 4: File I/O
        string file = "employees.txt";

        try
        {
            using (StreamWriter sw = new StreamWriter(file))
            {
                foreach (var emp in manager.Employees)
                {
                    sw.WriteLine($"{emp.Id},{emp.Name}");
                }
            }

            Console.WriteLine("\nFile Contents:");

            foreach (string line in File.ReadAllLines(file))
            {
                Console.WriteLine(line);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}