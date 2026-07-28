using System;
using System.Collections.Generic;
using System.IO;

public delegate void EmployeeAddedHandler(string message);

class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Department { get; set; } = "";

    public override string ToString()
    {
        return $"{Id}, {Name}, {Department}";
    }
}

class EmployeeManager
{
    public List<Employee> Employees = new List<Employee>();

    public event EmployeeAddedHandler? EmployeeAdded;

    public void AddEmployee(Employee emp)
    {
        Employees.Add(emp);
        EmployeeAdded?.Invoke("Employee added successfully!");
    }

    public void UpdateEmployee(int id, string newName, string newDepartment)
    {
        Employee? emp = Employees.Find(e => e.Id == id);

        if (emp != null)
        {
            emp.Name = newName;
            emp.Department = newDepartment;
        }
    }

    public void RemoveEmployee(int id)
    {
        Employees.RemoveAll(e => e.Id == id);
    }

    public void DisplayEmployees()
    {
        foreach (Employee emp in Employees)
        {
            Console.WriteLine(emp);
        }
    }

    public void SearchById(int id)
    {
        Employee? emp = Employees.Find(e => e.Id == id);

        if (emp != null)
            Console.WriteLine("Found: " + emp);
        else
            Console.WriteLine("Employee not found.");
    }

    public void SearchByName(string name)
    {
        Employee? emp = Employees.Find(e => e.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (emp != null)
            Console.WriteLine("Found: " + emp);
        else
            Console.WriteLine("Employee not found.");
    }
}

class GenericBox<T>
{
    public T Value { get; set; }

    public GenericBox(T value)
    {
        Value = value;
    }

    public void Display()
    {
        Console.WriteLine("Value: " + Value);
    }
}

class Program
{
    static void Main()
    {
        EmployeeManager manager = new EmployeeManager();

        manager.EmployeeAdded += ShowNotification;

        manager.AddEmployee(new Employee
        {
            Id = 101,
            Name = "Jhon",
            Department = "IT"
        });

        manager.AddEmployee(new Employee
        {
            Id = 102,
            Name = "Ram",
            Department = "HR"
        });

        Console.WriteLine("\nEmployee List:");
        manager.DisplayEmployees();

        Console.WriteLine("\nUpdating Employee...");
        manager.UpdateEmployee(102, "Ram Sharma", "Finance");
        manager.DisplayEmployees();

        Console.WriteLine("\nSearching by ID:");
        manager.SearchById(101);

        Console.WriteLine("\nSearching by Name:");
        manager.SearchByName("Ram Sharma");

        Console.WriteLine("\nRemoving Employee...");
        manager.RemoveEmployee(101);
        manager.DisplayEmployees();

        Console.WriteLine("\nGenerics Demonstration:");

        GenericBox<int> number = new GenericBox<int>(100);
        number.Display();

        GenericBox<string> text = new GenericBox<string>("Advanced C#");
        text.Display();

        GenericBox<Employee> employee = new GenericBox<Employee>(
            new Employee
            {
                Id = 103,
                Name = "Sita",
                Department = "Accounts"
            });

        employee.Display();

        string filePath = "employees.txt";

        try
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (Employee emp in manager.Employees)
                {
                    writer.WriteLine(emp);
                }
            }

            Console.WriteLine("\nEmployee data written successfully.");

            Console.WriteLine("\nReading File:");

            using (StreamReader reader = new StreamReader(filePath))
            {
                string? line;

                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("File Error: " + ex.Message);
        }
    }

    static void ShowNotification(string message)
    {
        Console.WriteLine(message);
    }
}
