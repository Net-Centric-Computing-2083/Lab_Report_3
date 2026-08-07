using System;
using System.Collections.Generic;
using System.IO;

delegate void Notification();

class Employee
{
    public int Id;
    public string Name = "";
    public string Department = "";

    public override string ToString()
    {
        return $"{Id} {Name} {Department}";
    }
}

class EmployeeManager
{
    public event Notification? EmployeeAdded;

    private List<Employee> employees = new List<Employee>();

    // Add Employee
    public void AddEmployee(Employee emp)
    {
        employees.Add(emp);

        Console.WriteLine("Employee Added Successfully.");

        EmployeeAdded?.Invoke();
    }


    // Display Employees
    public void DisplayEmployees()
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("No employees available.");
            return;
        }

        foreach (Employee e in employees)
        {
            Console.WriteLine(e);
        }
    }


    // Update Employee
    public void UpdateEmployee(int id, string department)
    {
        Employee? emp = employees.Find(e => e.Id == id);

        if (emp != null)
        {
            emp.Department = department;
            Console.WriteLine("Employee Updated Successfully.");
        }
        else
        {
            Console.WriteLine("Employee not found.");
        }
    }


    // Remove Employee
    public void RemoveEmployee(int id)
    {
        Employee? emp = employees.Find(e => e.Id == id);

        if (emp != null)
        {
            employees.Remove(emp);
            Console.WriteLine("Employee Removed Successfully.");
        }
        else
        {
            Console.WriteLine("Employee not found.");
        }
    }


    // Search Employee By ID
    public void SearchEmployeeById(int id)
    {
        Employee? emp = employees.Find(e => e.Id == id);

        if (emp != null)
        {
            Console.WriteLine("Employee Found:");
            Console.WriteLine(emp);
        }
        else
        {
            Console.WriteLine("Employee not found.");
        }
    }


    // Search Employee By Name
    public void SearchEmployeeByName(string name)
    {
        Employee? emp = employees.Find(e => e.Name == name);

        if (emp != null)
        {
            Console.WriteLine("Employee Found:");
            Console.WriteLine(emp);
        }
        else
        {
            Console.WriteLine("Employee not found.");
        }
    }


    public List<Employee> GetEmployees()
    {
        return employees;
    }
}


// Generic Class
class GenericClass<T>
{
    public void Display(T value)
    {
        Console.WriteLine(value);
    }
}


class Program
{
    static void ShowNotification()
    {
        Console.WriteLine("Notification: New Employee Added!");
    }


    static void Main(string[] args)
    {
        EmployeeManager manager = new EmployeeManager();


        // ==========================
        // Task 1: Delegates and Events
        // ==========================

        manager.EmployeeAdded += ShowNotification;


        manager.AddEmployee(new Employee
        {
            Id = 1,
            Name = "Ram",
            Department = "IT"
        });


        manager.AddEmployee(new Employee
        {
            Id = 2,
            Name = "Sita",
            Department = "HR"
        });


        manager.AddEmployee(new Employee
        {
            Id = 3,
            Name = "Hari",
            Department = "Finance"
        });



        // ==========================
        // Task 2: Collections
        // ==========================

        Console.WriteLine("\n===== Employee List =====");

        manager.DisplayEmployees();


        Console.WriteLine("\n===== Update Employee =====");

        manager.UpdateEmployee(1, "Software");


        Console.WriteLine("\nUpdated Employee List");

        manager.DisplayEmployees();



        Console.WriteLine("\n===== Search Employee By ID =====");

        manager.SearchEmployeeById(2);



        Console.WriteLine("\n===== Search Employee By Name =====");

        manager.SearchEmployeeByName("Hari");



        Console.WriteLine("\n===== Remove Employee =====");

        manager.RemoveEmployee(3);


        Console.WriteLine("\nEmployee List After Removal");

        manager.DisplayEmployees();



        // ==========================
        // Task 3: Generics
        // ==========================

        Console.WriteLine("\n===== Generics =====");


        GenericClass<int> number = new GenericClass<int>();

        number.Display(100);



        GenericClass<string> text = new GenericClass<string>();

        text.Display("Hello Generics");



        GenericClass<Employee> employee =
            new GenericClass<Employee>();

        employee.Display(new Employee
        {
            Id = 4,
            Name = "John",
            Department = "Management"
        });



        // ==========================
        // Task 4: File I/O
        // ==========================

        Console.WriteLine("\n===== File Handling =====");


        string path = "employee.txt";


        try
        {
            // Write data to file
            using (StreamWriter writer = new StreamWriter(path))
            {
                foreach (Employee e in manager.GetEmployees())
                {
                    writer.WriteLine(e);
                }
            }


            Console.WriteLine("Employee data saved successfully.");


            // Read data from file
            Console.WriteLine("\nReading Employee File\n");


            using (StreamReader reader = new StreamReader(path))
            {
                string data = reader.ReadToEnd();

                Console.WriteLine(data);
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("File not found.");
        }
        catch (IOException)
        {
            Console.WriteLine("File handling error occurred.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }


        Console.WriteLine("\nProgram Completed.");

        Console.ReadKey();
    }
}