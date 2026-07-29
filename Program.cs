using System;
using System.Collections.Generic;
using System.IO;


delegate void Notification();

class Employee
{
    public int Id;
    public string Name;
    public string Department;

    public override string ToString()
    {
        return Id + " " + Name + " " + Department;
    }
}

class EmployeeManager
{
    public event Notification EmployeeAdded;

    List<Employee> employees = new List<Employee>();

    public void AddEmployee(Employee emp)
    {
        employees.Add(emp);

        Console.WriteLine("Employee Added Successfully.");

        if (EmployeeAdded != null)
            EmployeeAdded();
    }

    public void DisplayEmployees()
    {
        foreach (Employee e in employees)
        {
            Console.WriteLine(e);
        }
    }

    public List<Employee> GetEmployees()
    {
        return employees;
    }
}

class GenericClass<T>
{
    public void Show(T value)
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

        Console.WriteLine("\nEmployee List");

        manager.DisplayEmployees();

        Console.WriteLine("\nGenerics");

        GenericClass<int> num = new GenericClass<int>();
        num.Show(100);

        GenericClass<string> str = new GenericClass<string>();
        str.Show("Hello");

        GenericClass<Employee> emp = new GenericClass<Employee>();
        emp.Show(new Employee
        {
            Id = 3,
            Name = "Hari",
            Department = "Finance"
        });

        Console.WriteLine("\nFile Handling");

        string path = "employee.txt";

        try
        {
            using (StreamWriter writer = new StreamWriter(path))
            {
                foreach (Employee e in manager.GetEmployees())
                {
                    writer.WriteLine(e);
                }
            }

            Console.WriteLine("Employee data saved.");

            Console.WriteLine("\nReading File\n");

            using (StreamReader reader = new StreamReader(path))
            {
                Console.WriteLine(reader.ReadToEnd());
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.ReadKey();
    }

}


