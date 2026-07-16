using System;
using System.Collections.Generic;
using System.IO;


public delegate void EmployeeAddedHandler(string message);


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


class GenericClass<T>
{
    public void Display(T value)
    {
        Console.WriteLine("Generic Value: " + value);
    }
}


class EmployeeManager
{
    // Task 2: Collection
    private List<Employee> employees = new List<Employee>();

    // Task 1: Event
    public event EmployeeAddedHandler EmployeeAdded;

    // Add Employee
    public void AddEmployee(Employee emp)
    {
        employees.Add(emp);

        // Trigger Event
        EmployeeAdded?.Invoke("Employee Added Successfully: " + emp.Name);
    }

    // Display Employees
    public void DisplayEmployees()
    {
        Console.WriteLine("\nEmployee Records:");

        foreach (Employee emp in employees)
        {
            Console.WriteLine(emp);
        }
    }

    // Update Employee
    public void UpdateEmployee(int id, string department)
    {
        foreach (Employee emp in employees)
        {
            if (emp.Id == id)
            {
                emp.Department = department;
                Console.WriteLine("\nEmployee Updated Successfully.");
                return;
            }
        }

        Console.WriteLine("\nEmployee Not Found.");
    }

    // Remove Employee
    public void RemoveEmployee(int id)
    {
        Employee emp = employees.Find(e => e.Id == id);

        if (emp != null)
        {
            employees.Remove(emp);
            Console.WriteLine("\nEmployee Removed Successfully.");
        }
        else
        {
            Console.WriteLine("\nEmployee Not Found.");
        }
    }

    // Search by ID
    public void SearchById(int id)
    {
        Console.WriteLine("\nSearch By ID:");

        foreach (Employee emp in employees)
        {
            if (emp.Id == id)
            {
                Console.WriteLine(emp);
                return;
            }
        }

        Console.WriteLine("Employee Not Found.");
    }

    // Search by Name
    public void SearchByName(string name)
    {
        Console.WriteLine("\nSearch By Name:");

        foreach (Employee emp in employees)
        {
            if (emp.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(emp);
                return;
            }
        }

        Console.WriteLine("Employee Not Found.");
    }

    // Task 4: Write to File
    public void SaveToFile(string filePath)
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(filePath))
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
            Console.WriteLine("Error Writing File: " + ex.Message);
        }
    }

    // Task 4: Read from File
    public void ReadFromFile(string filePath)
    {
        try
        {
            Console.WriteLine("\nEmployee Records From File:");

            using (StreamReader reader = new StreamReader(filePath))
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
            Console.WriteLine("Error Reading File: " + ex.Message);
        }
    }
}


class Program
{
    // Notification Method
    static void ShowNotification(string message)
    {
        Console.WriteLine(message);
    }

    static void Main(string[] args)
    {
        Console.WriteLine("===== Employee Record Management System =====");

        EmployeeManager manager = new EmployeeManager();

        // Subscribe to Event
        manager.EmployeeAdded += ShowNotification;

        //===========================================
        // Task 1: Delegates and Events
        //===========================================
        manager.AddEmployee(new Employee(101, "Ram", "IT"));
        manager.AddEmployee(new Employee(102, "Sita", "HR"));
        manager.AddEmployee(new Employee(103, "Hari", "Finance"));

        //===========================================
        // Task 2: Collections
        //===========================================
        manager.DisplayEmployees();

        manager.UpdateEmployee(102, "Administration");
        manager.DisplayEmployees();

        manager.SearchById(101);
        manager.SearchByName("Hari");

        manager.RemoveEmployee(103);
        manager.DisplayEmployees();

        //===========================================
        // Task 3: Generics
        //===========================================
        Console.WriteLine("\nGeneric Class Demonstration");

        GenericClass<int> number = new GenericClass<int>();
        number.Display(500);

        GenericClass<string> text = new GenericClass<string>();
        text.Display("Hello C#");

        GenericClass<Employee> employee = new GenericClass<Employee>();
        employee.Display(new Employee(104, "Gayatri", "Developer"));

        //===========================================
        // Task 4: File I/O
        //===========================================
        string filePath = "EmployeeRecords.txt";

        manager.SaveToFile(filePath);
        manager.ReadFromFile(filePath);

        Console.WriteLine("\nProgram Executed Successfully.");

        Console.ReadKey();
    }
}