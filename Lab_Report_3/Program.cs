using System;
using System.Collections.Generic;
using System.IO;

// Employee Class
class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Department { get; set; }

    public override string ToString()
    {
        return $"{Id}, {Name}, {Department}";
    }
}

// Delegate
public delegate void EmployeeAddedHandler(string message);

// Employee Manager Class
class EmployeeManager
{
    // Event
    public event EmployeeAddedHandler EmployeeAdded;

    private List<Employee> employees = new List<Employee>();

    // Add Employee
    public void AddEmployee(Employee emp)
    {
        employees.Add(emp);

        // Trigger Event
        EmployeeAdded?.Invoke($"Employee '{emp.Name}' added successfully.");
    }

    // Display Employees
    public void DisplayEmployees()
    {
        Console.WriteLine("\nEmployee Records:");
        foreach (Employee emp in employees)
        {
            Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}, Department: {emp.Department}");
        }
    }

    // Update Employee
    public void UpdateEmployee(int id, string newName, string newDept)
    {
        Employee emp = employees.Find(e => e.Id == id);

        if (emp != null)
        {
            emp.Name = newName;
            emp.Department = newDept;
            Console.WriteLine("Employee updated successfully.");
        }
        else
        {
            Console.WriteLine("Employee not found.");
        }
    }

    // Remove Employee
    public void RemoveEmployee(int id)
    {
        Employee emp = employees.Find(e => e.Id == id);

        if (emp != null)
        {
            employees.Remove(emp);
            Console.WriteLine("Employee removed successfully.");
        }
        else
        {
            Console.WriteLine("Employee not found.");
        }
    }

    // Search by ID
    public void SearchById(int id)
    {
        Employee emp = employees.Find(e => e.Id == id);

        if (emp != null)
            Console.WriteLine($"Found: {emp}");
        else
            Console.WriteLine("Employee not found.");
    }

    // Search by Name
    public void SearchByName(string name)
    {
        Employee emp = employees.Find(e => e.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (emp != null)
            Console.WriteLine($"Found: {emp}");
        else
            Console.WriteLine("Employee not found.");
    }

    // Save to File
    public void SaveToFile(string fileName)
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(fileName))
            {
                foreach (Employee emp in employees)
                {
                    writer.WriteLine(emp);
                }
            }

            Console.WriteLine("\nEmployee records saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("File Write Error: " + ex.Message);
        }
    }

    // Read from File
    public void ReadFromFile(string fileName)
    {
        try
        {
            Console.WriteLine("\nReading Employee Records From File:");

            using (StreamReader reader = new StreamReader(fileName))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("File Read Error: " + ex.Message);
        }
    }
}

// Generic Class
class GenericPrinter<T>
{
    public void Print(T value)
    {
        Console.WriteLine("Generic Value: " + value);
    }
}

class Program
{
    static void Main(string[] args)
    {
        EmployeeManager manager = new EmployeeManager();

        // Subscribe Event
        manager.EmployeeAdded += ShowNotification;

        // Add Employees
        manager.AddEmployee(new Employee
        {
            Id = 101,
            Name = "Preshu",
            Department = "IT"
        });

        manager.AddEmployee(new Employee
        {
            Id = 102,
            Name = "Aayush",
            Department = "HR"
        });

        // Display
        manager.DisplayEmployees();

        // Update
        manager.UpdateEmployee(102, "Aayush Sharma", "Finance");

        // Search
        manager.SearchById(101);
        manager.SearchByName("Aayush Sharma");

        // Remove
        manager.RemoveEmployee(101);

        // Display Again
        manager.DisplayEmployees();

        // Generic Class Demo
        Console.WriteLine("\nGeneric Class Demonstration:");

        GenericPrinter<int> intPrinter = new GenericPrinter<int>();
        intPrinter.Print(100);

        GenericPrinter<string> stringPrinter = new GenericPrinter<string>();
        stringPrinter.Print("Hello C#");

        GenericPrinter<Employee> employeePrinter = new GenericPrinter<Employee>();
        employeePrinter.Print(new Employee
        {
            Id = 103,
            Name = "Sita",
            Department = "Marketing"
        });

        // File Handling
        string fileName = "employees.txt";

        manager.SaveToFile(fileName);
        manager.ReadFromFile(fileName);

        Console.ReadKey();
    }

    // Event Handler
    static void ShowNotification(string message)
    {
        Console.WriteLine("\nNotification: " + message);
    }
}