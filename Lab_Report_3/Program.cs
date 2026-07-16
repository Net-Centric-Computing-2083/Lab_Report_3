using System;
using System.Collections.Generic;
using System.IO;

// Employee Class
class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Department { get; set; }

    public Employee(int id, string name, string department)
    {
        Id = id;
        Name = name;
        Department = department;
    }

    public override string ToString()
    {
        return $"ID: {Id}, Name: {Name}, Department: {Department}";
    }
}

// Delegate
public delegate void EmployeeAddedHandler(string message);

// Employee Manager
class EmployeeManager
{
    // Collection
    private List<Employee> employees = new List<Employee>();

    // Event
    public event EmployeeAddedHandler EmployeeAdded;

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
        Console.WriteLine("\nEmployee List:");

        foreach (Employee emp in employees)
        {
            Console.WriteLine(emp);
        }
    }

    // Search by ID
    public void SearchById(int id)
    {
        Employee emp = employees.Find(e => e.Id == id);

        if (emp != null)
            Console.WriteLine("\nEmployee Found:");
        else
        {
            Console.WriteLine("\nEmployee not found.");
            return;
        }

        Console.WriteLine(emp);
    }

    // Search by Name
    public void SearchByName(string name)
    {
        Employee emp = employees.Find(e => e.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (emp != null)
            Console.WriteLine("\nEmployee Found:");
        else
        {
            Console.WriteLine("\nEmployee not found.");
            return;
        }

        Console.WriteLine(emp);
    }

    // Update Employee
    public void UpdateEmployee(int id, string newName, string newDepartment)
    {
        Employee emp = employees.Find(e => e.Id == id);

        if (emp != null)
        {
            emp.Name = newName;
            emp.Department = newDepartment;
            Console.WriteLine("\nEmployee updated successfully.");
        }
        else
        {
            Console.WriteLine("\nEmployee not found.");
        }
    }

    // Remove Employee
    public void RemoveEmployee(int id)
    {
        Employee emp = employees.Find(e => e.Id == id);

        if (emp != null)
        {
            employees.Remove(emp);
            Console.WriteLine("\nEmployee removed successfully.");
        }
        else
        {
            Console.WriteLine("\nEmployee not found.");
        }
    }

    // Save to File
    public void SaveToFile(string fileName)
    {
        try
        {
            StreamWriter writer = new StreamWriter(fileName);

            foreach (Employee emp in employees)
            {
                writer.WriteLine($"{emp.Id},{emp.Name},{emp.Department}");
            }

            writer.Close();
            Console.WriteLine("\nEmployee data saved to file.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("File Error: " + ex.Message);
        }
    }

    // Read File
    public void ReadFromFile(string fileName)
    {
        try
        {
            Console.WriteLine("\nEmployee Records from File:");

            StreamReader reader = new StreamReader(fileName);

            while (!reader.EndOfStream)
            {
                Console.WriteLine(reader.ReadLine());
            }

            reader.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("File Error: " + ex.Message);
        }
    }
}

// Generic Class
class Box<T>
{
    public T Value;

    public Box(T value)
    {
        Value = value;
    }

    public void Display()
    {
        Console.WriteLine(Value);
    }
}

class Program
{
    // Event Listener
    static void ShowNotification(string message)
    {
        Console.WriteLine("\nNotification: " + message);
    }

    static void Main()
    {
        EmployeeManager manager = new EmployeeManager();

        // Subscribe to Event
        manager.EmployeeAdded += ShowNotification;

        // Add Employees
        manager.AddEmployee(new Employee(101, "Ram", "IT"));
        manager.AddEmployee(new Employee(102, "Sita", "HR"));
        manager.AddEmployee(new Employee(103, "Harry", "Finance"));

        // Display Employees
        manager.DisplayEmployees();

        // Search
        manager.SearchById(102);
        manager.SearchByName("Harry");

        // Update
        manager.UpdateEmployee(101, "Jennie shrestha", "Software");

        // Remove
        manager.RemoveEmployee(102);

        // Display Again
        manager.DisplayEmployees();

        // Generics
        Console.WriteLine("\nGeneric Class:");

        Box<int> number = new Box<int>(500);
        Box<string> text = new Box<string>("Advanced C#");
        Box<Employee> employee = new Box<Employee>(new Employee(200, "Ashna", "Admin"));

        number.Display();
        text.Display();
        employee.Display();

        // File Handling
        string file = "employees.txt";

        manager.SaveToFile(file);
        manager.ReadFromFile(file);

        Console.WriteLine("\nProgram Finished.");
    }
}