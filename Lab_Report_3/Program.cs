using System;
using System.Collections.Generic;
using System.IO;
namespace EmployeeRecordManagement
{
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
    public delegate void EmployeeAddedHandler(string message);
    class EmployeeManager
    {
        public event EmployeeAddedHandler EmployeeAdded;
        public List<Employee> Employees = new List<Employee>();
        public void AddEmployee(Employee emp)
        {
            Employees.Add(emp);
            EmployeeAdded?.Invoke($"Employee '{emp.Name}' added successfully!");
        }
    }
    class GenericPrinter<T>
    {
        public void Print(T value)
        {
            Console.WriteLine("Value: " + value);
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            EmployeeManager manager = new EmployeeManager();
            manager.EmployeeAdded += ShowNotification;
            Employee emp1 = new Employee
            {
                Id = 101,
                Name = "Ram",
                Department = "IT"
            };
            Employee emp2 = new Employee
            {
                Id = 102,
                Name = "Sita",
                Department = "HR"
            };
            manager.AddEmployee(emp1);
            manager.AddEmployee(emp2);
            Console.WriteLine("\nEmployee List");
            foreach (Employee e in manager.Employees)
            {
                Console.WriteLine(e);
            }
            manager.Employees[0].Department = "Software";
            manager.Employees.RemoveAt(1);
            Console.WriteLine("\nAfter Update and Remove");
            foreach (Employee e in manager.Employees)
            {
                Console.WriteLine(e);
            }
            Console.WriteLine("\nSearch by ID");
            Employee search = manager.Employees.Find(x => x.Id == 101);
            if (search != null)
                Console.WriteLine(search);
            Console.WriteLine("\nSearch by Name");
            Employee search2 = manager.Employees.Find(x => x.Name == "Ram");
            if (search2 != null)
                Console.WriteLine(search2);
            Console.WriteLine("\nGeneric Class Demo");
            GenericPrinter<int> g1 = new GenericPrinter<int>();
            g1.Print(100);
            GenericPrinter<string> g2 = new GenericPrinter<string>();
            g2.Print("Hello C#");
            GenericPrinter<Employee> g3 = new GenericPrinter<Employee>();
            g3.Print(emp1);
            string file = "employees.txt";
            try
            {
                StreamWriter writer = new StreamWriter(file);
                foreach (Employee e in manager.Employees)
                {
                    writer.WriteLine(e);
                }
                writer.Close();
                Console.WriteLine("\nEmployee data written successfully.");
                Console.WriteLine("\nReading Employee Data");
                StreamReader reader = new StreamReader(file);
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
        static void ShowNotification(string message)
        {
            Console.WriteLine(message);
        }
    }
}