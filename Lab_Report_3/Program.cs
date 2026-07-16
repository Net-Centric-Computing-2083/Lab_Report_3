using System;
using System.Collections.Generic;
using System.IO;

// =========================
// Delegate
// =========================
delegate void EmployeeNotification(string message);

// =========================
// Employee Class
// =========================
class Employee
{
    public int ID { get; set; }
    public string Name { get; set; }
    public string Department { get; set; }

    public Employee(int id, string name, string department)
    {
        ID = id;
        Name = name;
        Department = department;
    }

    public override string ToString()
    {
        return $"ID: {ID}, Name: {Name}, Department: {Department}";
    }
}

// =========================
// Generic Class
// =========================
class Box<T>
{
    public T Value { get; set; }

    public void Display()
    {
        Console.WriteLine("Value: " + Value);
    }
}

// =========================
// Employee Manager
// =========================
class EmployeeManager
{
    // Event
    public event EmployeeNotification EmployeeAdded;

    // Collection
    private List<Employee> employees = new List<Employee>();

    // Add Employee
    public void AddEmployee(Employee emp)
    {
        employees.Add(emp);

        if (EmployeeAdded != null)
            EmployeeAdded($"Employee '{emp.Name}' added successfully.");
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
    public void UpdateEmployee(int id, string newName, string newDepartment)
    {
        foreach (Employee emp in employees)
        {
            if (emp.ID == id)
            {
                emp.Name = newName;
                emp.Department = newDepartment;
                Console.WriteLine("Employee Updated Successfully.");
                return;
            }
        }

        Console.WriteLine("Employee Not Found.");
    }

    // Remove Employee
    public void RemoveEmployee(int id)
    {
        Employee employee = employees.Find(e => e.ID == id);

        if (employee != null)
        {
            employees.Remove(employee);
            Console.WriteLine("Employee Removed Successfully.");
        }
        else
        {
            Console.WriteLine("Employee Not Found.");
        }
    }

    // Search by ID
    public void SearchByID(int id)
    {
        Employee employee = employees.Find(e => e.ID == id);

        if (employee != null)
            Console.WriteLine(employee);
        else
            Console.WriteLine("Employee Not Found.");
    }

    // Search by Name
    public void SearchByName(string name)
    {
        Employee employee = employees.Find(e => e.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (employee != null)
            Console.WriteLine(employee);
        else
            Console.WriteLine("Employee Not Found.");
    }

    // Save File
    public void SaveToFile(string fileName)
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(fileName))
            {
                foreach (Employee emp in employees)
                {
                    writer.WriteLine($"{emp.ID},{emp.Name},{emp.Department}");
                }
            }

            Console.WriteLine("\nEmployee data saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("File Write Error: " + ex.Message);
        }
    }

    // Read File
    public void ReadFromFile(string fileName)
    {
        try
        {
            Console.WriteLine("\nEmployee Data From File:\n");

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

// =========================
// Main Program
// =========================
class Program
{
    // Notification Method
    static void ShowNotification(string message)
    {
        Console.WriteLine("Notification: " + message);
    }

    static void Main(string[] args)
    {
        EmployeeManager manager = new EmployeeManager();

        // Subscribe Event
        manager.EmployeeAdded += ShowNotification;

        // -----------------------------
        // Task 1: Delegates and Events
        // -----------------------------
        Console.WriteLine("===== TASK 1: DELEGATES & EVENTS =====");

        manager.AddEmployee(new Employee(101, "Ram", "IT"));
        manager.AddEmployee(new Employee(102, "Sita", "HR"));
        manager.AddEmployee(new Employee(103, "Hari", "Finance"));

        // -----------------------------
        // Task 2: Collections
        // -----------------------------
        Console.WriteLine("\n===== TASK 2: COLLECTIONS =====");

        manager.DisplayEmployees();

        Console.WriteLine("\nSearching Employee by ID (102)");
        manager.SearchByID(102);

        Console.WriteLine("\nSearching Employee by Name (Hari)");
        manager.SearchByName("Hari");

        Console.WriteLine("\nUpdating Employee");
        manager.UpdateEmployee(103, "Hari Prasad", "Accounts");

        Console.WriteLine("\nRemoving Employee");
        manager.RemoveEmployee(101);

        manager.DisplayEmployees();

        // -----------------------------
        // Task 3: Generics
        // -----------------------------
        Console.WriteLine("\n===== TASK 3: GENERICS =====");

        Box<int> box1 = new Box<int>();
        box1.Value = 100;
        box1.Display();

        Box<string> box2 = new Box<string>();
        box2.Value = "Hello C#";
        box2.Display();

        Box<Employee> box3 = new Box<Employee>();
        box3.Value = new Employee(200, "Gita", "Marketing");
        box3.Display();

        // -----------------------------
        // Task 4: File I/O
        // -----------------------------
        Console.WriteLine("\n===== TASK 4: FILE I/O =====");

        string file = "employees.txt";

        manager.SaveToFile(file);

        manager.ReadFromFile(file);

        Console.WriteLine("\nProgram Completed Successfully.");

        Console.ReadKey();
    }
}