using System;
using System.Collections.Generic;
using System.IO;

// Delegate
public delegate void EmployeeAddedHandler(string message);

// Employee Class
class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Department { get; set; }

    public override string ToString()
    {
        return $"{Id},{Name},{Department}";
    }
}

// Manager Class with Event
class EmployeeManager
{
    public event EmployeeAddedHandler OnEmployeeAdded;
    private List<Employee> employees = new List<Employee>();

    public void AddEmployee(Employee emp)
    {
        employees.Add(emp);
        OnEmployeeAdded?.Invoke($"Employee {emp.Name} added successfully!");
    }

    public void DisplayEmployees()
    {
        foreach (var emp in employees)
        {
            Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}, Dept: {emp.Department}");
        }
    }

    public Employee SearchById(int id)
    {
        return employees.Find(e => e.Id == id);
    }

    public void RemoveEmployee(int id)
    {
        employees.RemoveAll(e => e.Id == id);
    }

    public List<Employee> GetEmployees()
    {
        return employees;
    }
}

// Generic Class
class GenericPrinter<T>
{
    public void Print(T data)
    {
        Console.WriteLine("Generic Output: " + data);
    }
}

class Program
{
    static void Main()
    {
        EmployeeManager manager = new EmployeeManager();

        // Subscribe to event
        manager.OnEmployeeAdded += DisplayNotification;

        // Add employees
        manager.AddEmployee(new Employee { Id = 1, Name = "Nirmit", Department = "IT" });
        manager.AddEmployee(new Employee { Id = 2, Name = "Ramesh", Department = "HR" });

        Console.WriteLine("\nEmployee List:");
        manager.DisplayEmployees();

        // Search
        var emp = manager.SearchById(1);
        if (emp != null)
        {
            Console.WriteLine("\nFound Employee: " + emp.Name);
        }

        // Remove
        manager.RemoveEmployee(2);

        Console.WriteLine("\nAfter Removal:");
        manager.DisplayEmployees();

        // Generics Demo
        GenericPrinter<int> intPrinter = new GenericPrinter<int>();
        intPrinter.Print(100);

        GenericPrinter<string> stringPrinter = new GenericPrinter<string>();
        stringPrinter.Print("Hello Generics");

        // File I/O
        string filePath = "employees.txt";

        try
        {
            // Write to file
            using (StreamWriter sw = new StreamWriter(filePath))
            {
                foreach (var e in manager.GetEmployees())
                {
                    sw.WriteLine(e.ToString());
                }
            }

            // Read from file
            Console.WriteLine("\nReading from file:");
            using (StreamReader sr = new StreamReader(filePath))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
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

    // Event handler
    static void DisplayNotification(string message)
    {
        Console.WriteLine("Notification: " + message);
    }
}
