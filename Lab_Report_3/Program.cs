using System;
using System.Collections.Generic;
using System.IO;

// Delegate
public delegate void EmployeeNotification(string message);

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

// Employee Manager
class EmployeeManager
{
    public event EmployeeNotification EmployeeAdded;

    private List<Employee> employees = new List<Employee>();

    public void AddEmployee(Employee emp)
    {
        employees.Add(emp);
        EmployeeAdded?.Invoke($"Employee '{emp.Name}' added successfully.");
    }

    public void UpdateEmployee(int id, string newDepartment)
    {
        Employee emp = employees.Find(e => e.Id == id);

        if (emp != null)
        {
            emp.Department = newDepartment;
            Console.WriteLine("Employee updated successfully.");
        }
    }

    public void RemoveEmployee(int id)
    {
        Employee emp = employees.Find(e => e.Id == id);

        if (emp != null)
        {
            employees.Remove(emp);
            Console.WriteLine("Employee removed successfully.");
        }
    }

    public void SearchEmployee(int id)
    {
        Employee emp = employees.Find(e => e.Id == id);

        if (emp != null)
            Console.WriteLine(emp);
        else
            Console.WriteLine("Employee not found.");
    }

    public void DisplayEmployees()
    {
        Console.WriteLine("\nEmployee Records:");

        foreach (Employee emp in employees)
        {
            Console.WriteLine(emp);
        }
    }

    public List<Employee> GetEmployees()
    {
        return employees;
    }
}

// Generic Class
class Box<T>
{
    public T Value { get; set; }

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

        // Event Subscription
        manager.EmployeeAdded += ShowMessage;

        // Add Employees
        manager.AddEmployee(new Employee
        {
            Id = 101,
            Name = "Samikshya",
            Department = "IT"
        });

        manager.AddEmployee(new Employee
        {
            Id = 102,
            Name = "Ram",
            Department = "HR"
        });

        // Display
        manager.DisplayEmployees();

        // Update
        manager.UpdateEmployee(102, "Finance");

        // Search
        manager.SearchEmployee(102);

        // Remove
        manager.RemoveEmployee(101);

        manager.DisplayEmployees();

        Console.WriteLine("\nGeneric Class");

        Box<int> number = new Box<int>();
        number.Value = 100;
        number.Display();

        Box<string> text = new Box<string>();
        text.Value = "Advanced C#";
        text.Display();

        Box<Employee> employeeBox = new Box<Employee>();
        employeeBox.Value = new Employee
        {
            Id = 201,
            Name = "Hari",
            Department = "Sales"
        };

        employeeBox.Display();

        Console.WriteLine("\nFile Handling");

        string file = "employees.txt";

        try
        {
            List<string> data = new List<string>();

            foreach (Employee emp in manager.GetEmployees())
            {
                data.Add(emp.ToString());
            }

            File.WriteAllLines(file, data);

            Console.WriteLine("Employee records saved successfully.");

            Console.WriteLine("\nReading File");

            string[] lines = File.ReadAllLines(file);

            foreach (string line in lines)
            {
                Console.WriteLine(line);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    static void ShowMessage(string message)
    {
        Console.WriteLine(message);
    }
}