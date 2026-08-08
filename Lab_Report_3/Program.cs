using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

// Delegate used for employee notifications
public delegate void EmployeeNotification(string message);

// Employee model
public class Employee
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

// Generic class that can store any type of data
public class DataBox<T>
{
    public T Value { get; set; }

    public DataBox(T value)
    {
        Value = value;
    }

    public void Display()
    {
        Console.WriteLine($"Stored value: {Value}");
    }
}

// Manages employee collection
public class EmployeeManager
{
    private readonly List<Employee> employees = new List<Employee>();

    // Event triggered when an employee is added
    public event EmployeeNotification? EmployeeAdded;

    public List<Employee> Employees
    {
        get
        {
            return employees;
        }
    }

    // Add employee
    public void AddEmployee(Employee employee)
    {
        employees.Add(employee);

        EmployeeAdded?.Invoke(
            $"Employee '{employee.Name}' was added successfully."
        );
    }

    // Update employee
    public bool UpdateEmployee(
        int id,
        string newName,
        string newDepartment
    )
    {
        Employee? employee = employees.FirstOrDefault(
            employee => employee.Id == id
        );

        if (employee == null)
        {
            return false;
        }

        employee.Name = newName;
        employee.Department = newDepartment;

        return true;
    }

    // Remove employee
    public bool RemoveEmployee(int id)
    {
        Employee? employee = employees.FirstOrDefault(
            employee => employee.Id == id
        );

        if (employee == null)
        {
            return false;
        }

        employees.Remove(employee);
        return true;
    }

    // Display all employees
    public void DisplayEmployees()
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("No employee records found.");
            return;
        }

        foreach (Employee employee in employees)
        {
            Console.WriteLine(employee);
        }
    }

    // Search employee by ID
    public Employee? SearchById(int id)
    {
        return employees.FirstOrDefault(
            employee => employee.Id == id
        );
    }

    // Search employee by name
    public List<Employee> SearchByName(string name)
    {
        return employees
            .Where(employee =>
                employee.Name.Contains(
                    name,
                    StringComparison.OrdinalIgnoreCase
                )
            )
            .ToList();
    }
}

// Handles employee file operations
public static class EmployeeFileService
{
    public static void SaveEmployees(
        string filePath,
        List<Employee> employees
    )
    {
        try
        {
            using StreamWriter writer = new StreamWriter(filePath);

            foreach (Employee employee in employees)
            {
                writer.WriteLine(
                    $"{employee.Id}|{employee.Name}|{employee.Department}"
                );
            }

            Console.WriteLine("Employee records saved successfully.");
            Console.WriteLine($"File location: {filePath}");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine(
                "File error: Permission was denied."
            );
        }
        catch (IOException exception)
        {
            Console.WriteLine(
                $"File error: {exception.Message}"
            );
        }
        catch (Exception exception)
        {
            Console.WriteLine(
                $"Unexpected error: {exception.Message}"
            );
        }
    }

    public static List<Employee> LoadEmployees(string filePath)
    {
        List<Employee> employees = new List<Employee>();

        try
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("Employee file does not exist.");
                return employees;
            }

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                string[] values = line.Split('|');

                if (
                    values.Length == 3 &&
                    int.TryParse(values[0], out int id)
                )
                {
                    Employee employee = new Employee(
                        id,
                        values[1],
                        values[2]
                    );

                    employees.Add(employee);
                }
            }
        }
        catch (IOException exception)
        {
            Console.WriteLine(
                $"File error: {exception.Message}"
            );
        }
        catch (Exception exception)
        {
            Console.WriteLine(
                $"Unexpected error: {exception.Message}"
            );
        }

        return employees;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        EmployeeManager manager = new EmployeeManager();

        // Task 1: Delegates and Events
        Console.WriteLine("TASK 1: DELEGATES AND EVENTS");
        Console.WriteLine("============================");

        manager.EmployeeAdded += DisplayNotification;

        manager.AddEmployee(
            new Employee(101, "Shreebisha Shrestha", "IT")
        );

        manager.AddEmployee(
            new Employee(102, "Dinesh Karki", "Administration")
        );

        manager.AddEmployee(
            new Employee(103, "Priya Thapa", "Finance")
        );

        // Task 2: Collections
        Console.WriteLine("\nTASK 2: COLLECTIONS");
        Console.WriteLine("===================");

        Console.WriteLine("\nInitial employee records:");
        manager.DisplayEmployees();

        Console.WriteLine("\nUpdating employee with ID 102:");

        bool updated = manager.UpdateEmployee(
            102,
            "Dinesh Karki",
            "Human Resources"
        );

        if (updated)
        {
            Console.WriteLine(
                "Employee record updated successfully."
            );
        }
        else
        {
            Console.WriteLine("Employee was not found.");
        }

        Console.WriteLine("\nRemoving employee with ID 103:");

        bool removed = manager.RemoveEmployee(103);

        if (removed)
        {
            Console.WriteLine(
                "Employee record removed successfully."
            );
        }
        else
        {
            Console.WriteLine("Employee was not found.");
        }

        Console.WriteLine("\nEmployee records after update and removal:");
        manager.DisplayEmployees();

        Console.WriteLine("\nSearch employee by ID 102:");

        Employee? employeeById = manager.SearchById(102);

        if (employeeById != null)
        {
            Console.WriteLine(employeeById);
        }
        else
        {
            Console.WriteLine("Employee was not found.");
        }

        Console.WriteLine("\nSearch employee by name 'Shree':");

        List<Employee> employeesByName =
            manager.SearchByName("Shree");

        if (employeesByName.Count > 0)
        {
            foreach (Employee employee in employeesByName)
            {
                Console.WriteLine(employee);
            }
        }
        else
        {
            Console.WriteLine("Employee was not found.");
        }

        // Task 3: Generics
        Console.WriteLine("\nTASK 3: GENERICS");
        Console.WriteLine("================");

        DataBox<int> integerBox = new DataBox<int>(100);
        DataBox<string> stringBox =
            new DataBox<string>("Advanced C# Programming");

        DataBox<Employee> employeeBox = new DataBox<Employee>(
            new Employee(104, "Suman Rai", "Marketing")
        );

        Console.WriteLine("\nGeneric class with integer:");
        integerBox.Display();

        Console.WriteLine("\nGeneric class with string:");
        stringBox.Display();

        Console.WriteLine("\nGeneric class with Employee:");
        employeeBox.Display();

        Console.WriteLine(
            "\nGenerics improve code reusability because the same " +
            "class can work with different data types."
        );

        // Task 4: File I/O
        Console.WriteLine("\nTASK 4: FILE I/O");
        Console.WriteLine("================");

        string filePath = Path.Combine(
            Environment.CurrentDirectory,
            "employees.txt"
        );

        Console.WriteLine("\nWriting employee records to file:");

        EmployeeFileService.SaveEmployees(
            filePath,
            manager.Employees
        );

        Console.WriteLine("\nReading employee records from file:");

        List<Employee> storedEmployees =
            EmployeeFileService.LoadEmployees(filePath);

        if (storedEmployees.Count > 0)
        {
            foreach (Employee employee in storedEmployees)
            {
                Console.WriteLine(employee);
            }
        }
        else
        {
            Console.WriteLine(
                "No employee records were loaded."
            );
        }

        Console.WriteLine(
            "\nAll Lab Report 3 tasks completed successfully."
        );
    }

    // Event handler
    public static void DisplayNotification(string message)
    {
        Console.WriteLine($"Notification: {message}");
    }
}