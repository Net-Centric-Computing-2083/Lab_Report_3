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
delegate void EmployeeAddedHandler(string message);

// Employee Manager
class EmployeeManager
{
    // Event
    public event EmployeeAddedHandler EmployeeAdded;

    // Collection
    public List<Employee> employees = new List<Employee>();

    // Add Employee
    public void AddEmployee(Employee emp)
    {
        employees.Add(emp);
        EmployeeAdded?.Invoke("Employee Added Successfully: " + emp.Name);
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
    public void UpdateEmployee(int id, string newName)
    {
        foreach (Employee emp in employees)
        {
            if (emp.Id == id)
            {
                emp.Name = newName;
                Console.WriteLine("Employee Updated Successfully.");
                return;
            }
        }
        Console.WriteLine("Employee Not Found.");
    }

    // Remove Employee
    public void RemoveEmployee(int id)
    {
        Employee emp = employees.Find(e => e.Id == id);

        if (emp != null)
        {
            employees.Remove(emp);
            Console.WriteLine("Employee Removed Successfully.");
        }
        else
        {
            Console.WriteLine("Employee Not Found.");
        }
    }

    // Search Employee
    public void SearchEmployee(string keyword)
    {
        foreach (Employee emp in employees)
        {
            if (emp.Id.ToString() == keyword ||
                emp.Name.ToLower() == keyword.ToLower())
            {
                Console.WriteLine($"Found: ID={emp.Id}, Name={emp.Name}, Department={emp.Department}");
                return;
            }
        }

        Console.WriteLine("Employee Not Found.");
    }
}

// Generic Class
class GenericClass<T>
{
    public void Display(T value)
    {
        Console.WriteLine("Generic Value: " + value);
    }
}

class Program
{
    static void Main()
    {
        EmployeeManager manager = new EmployeeManager();

        
        // Task 1: Delegate & Event
        
        manager.EmployeeAdded += ShowMessage;

        manager.AddEmployee(new Employee
        {
            Id = 1,
            Name = "Sumit",
            Department = "IT"
        });

        manager.AddEmployee(new Employee
        {
            Id = 2,
            Name = "Aayush",
            Department = "HR"
        });

        
        // Task 2: Collections
        
        manager.DisplayEmployees();

        manager.UpdateEmployee(1, "Hari");
        manager.DisplayEmployees();

        manager.SearchEmployee("Hari");

        manager.RemoveEmployee(2);
        manager.DisplayEmployees();

        
        // Task 3: Generics
      
        Console.WriteLine("\nGeneric Class:");

        GenericClass<int> number = new GenericClass<int>();
        number.Display(100);

        GenericClass<string> text = new GenericClass<string>();
        text.Display("Hello");

        GenericClass<Employee> employee = new GenericClass<Employee>();
        employee.Display(new Employee
        {
            Id = 3,
            Name = "Gita",
            Department = "Finance"
        });

        Console.WriteLine("Generics improve code reusability by allowing one class to work with different data types.");

        
        // Task 4: File I/O
        
        Console.WriteLine("\nFile Handling:");

        string filePath = "employees.txt";

        try
        {
            StreamWriter writer = new StreamWriter(filePath);

            foreach (Employee emp in manager.employees)
            {
                writer.WriteLine(emp);
            }

            writer.Close();

            Console.WriteLine("Employee records saved successfully.");

            Console.WriteLine("\nReading File:");

            StreamReader reader = new StreamReader(filePath);

            string line;

            while ((line = reader.ReadLine()) != null)
            {
                Console.WriteLine(line);
            }

            reader.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("File Error: " + ex.Message);
        }

        Console.ReadKey();
    }

    // Event Method
    static void ShowMessage(string message)
    {
        Console.WriteLine(message);
    }
}