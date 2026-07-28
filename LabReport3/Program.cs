using System;
using System.Collections.Generic;
using System.IO;

public delegate void NotificationHandler(string message);

class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }

    public Employee(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public override string ToString()
    {
        return $"ID: {Id}, Name: {Name}";
    }
}

class EmployeeManager
{
    public event NotificationHandler EmployeeAdded;

    public List<Employee> Employees = new List<Employee>();

    public void AddEmployee(Employee employee)
    {
        Employees.Add(employee);

        if (EmployeeAdded != null)
        {
            EmployeeAdded($"Employee '{employee.Name}' added successfully.");
        }
    }

    public void DisplayEmployees()
    {
        foreach (var emp in Employees)
        {
            Console.WriteLine(emp);
        }
    }

    public Employee SearchById(int id)
    {
        return Employees.Find(e => e.Id == id);
    }

    public void RemoveEmployee(int id)
    {
        Employees.RemoveAll(e => e.Id == id);
    }
}

class GenericDemo
{
    public static void Display<T>(T data)
    {
        Console.WriteLine("Generic Value: " + data);
    }
}

class Program
{
    static void ShowNotification(string message)
    {
        Console.WriteLine(message);
    }

    static void Main(string[] args)
    {
        EmployeeManager manager = new EmployeeManager();

        // Delegate and Event
        manager.EmployeeAdded += ShowNotification;

        manager.AddEmployee(new Employee(1, "Alice"));
        manager.AddEmployee(new Employee(2, "Bob"));

        // Collections
        Console.WriteLine("\nEmployee Records:");
        manager.DisplayEmployees();

        Employee found = manager.SearchById(1);
        Console.WriteLine("\nSearch Result:");
        Console.WriteLine(found);

        // Generics
        Console.WriteLine("\nGeneric Demonstration:");
        GenericDemo.Display<int>(100);
        GenericDemo.Display<string>("Hello C#");
        GenericDemo.Display<Employee>(
            new Employee(3, "Charlie"));

        // File I/O
        string path = "employees.txt";

        try
        {
            using (StreamWriter writer =
                   new StreamWriter(path))
            {
                foreach (var emp in manager.Employees)
                {
                    writer.WriteLine(emp);
                }
            }

            Console.WriteLine(
                "\nEmployee records saved successfully.");

            Console.WriteLine("\nReading File Contents:");

            string[] lines = File.ReadAllLines(path);

            foreach (string line in lines)
            {
                Console.WriteLine(line);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                "File Error: " + ex.Message);
        }

        Console.ReadKey();
    }
}

