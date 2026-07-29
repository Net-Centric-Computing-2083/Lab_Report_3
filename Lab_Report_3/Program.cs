using System;
using System.Collections.Generic;
using System.IO;

namespace EmployeeRecordManagement
{
    // Delegate
    public delegate void EmployeeNotification(string message);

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
            return $"{Id}, {Name}, {Department}";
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

    // Employee Manager
    class EmployeeManager
    {
        public List<Employee> Employees = new List<Employee>();

        public event EmployeeNotification EmployeeAdded;

        public void AddEmployee(Employee employee)
        {
            Employees.Add(employee);
            EmployeeAdded?.Invoke($"Employee '{employee.Name}' added successfully.");
        }

        public void UpdateEmployee(int id, string newDepartment)
        {
            foreach (Employee emp in Employees)
            {
                if (emp.Id == id)
                {
                    emp.Department = newDepartment;
                    Console.WriteLine("Employee updated successfully.");
                    return;
                }
            }

            Console.WriteLine("Employee not found.");
        }

        public void RemoveEmployee(int id)
        {
            Employee employee = Employees.Find(e => e.Id == id);

            if (employee != null)
            {
                Employees.Remove(employee);
                Console.WriteLine("Employee removed successfully.");
            }
            else
            {
                Console.WriteLine("Employee not found.");
            }
        }

        public void SearchEmployee(string keyword)
        {
            foreach (Employee emp in Employees)
            {
                if (emp.Id.ToString() == keyword ||
                    emp.Name.Equals(keyword, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine(emp);
                    return;
                }
            }

            Console.WriteLine("Employee not found.");
        }

        public void DisplayEmployees()
        {
            Console.WriteLine("\nEmployee Records");

            foreach (Employee emp in Employees)
            {
                Console.WriteLine(emp);
            }
        }

        public void SaveToFile(string fileName)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(fileName))
                {
                    foreach (Employee emp in Employees)
                    {
                        writer.WriteLine(emp);
                    }
                }

                Console.WriteLine("Employee data saved successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        public void ReadFromFile(string fileName)
        {
            try
            {
                Console.WriteLine("\nEmployee Data from File");

                if (File.Exists(fileName))
                {
                    string[] lines = File.ReadAllLines(fileName);

                    foreach (string line in lines)
                    {
                        Console.WriteLine(line);
                    }
                }
                else
                {
                    Console.WriteLine("File not found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            EmployeeManager manager = new EmployeeManager();

            // Delegate & Event
            manager.EmployeeAdded += ShowNotification;

            manager.AddEmployee(new Employee(101, "Alice", "HR"));
            manager.AddEmployee(new Employee(102, "Bob", "IT"));
            manager.AddEmployee(new Employee(103, "Charlie", "Finance"));

            // Collections
            manager.DisplayEmployees();

            manager.UpdateEmployee(102, "Software Development");

            manager.RemoveEmployee(103);

            manager.SearchEmployee("Alice");

            manager.DisplayEmployees();

            // Generics
            Console.WriteLine("\nGeneric Class Demonstration");

            GenericPrinter<int> intPrinter = new GenericPrinter<int>();
            intPrinter.Print(100);

            GenericPrinter<string> stringPrinter = new GenericPrinter<string>();
            stringPrinter.Print("Hello C#");

            GenericPrinter<Employee> employeePrinter = new GenericPrinter<Employee>();
            employeePrinter.Print(new Employee(200, "David", "Sales"));

            // File I/O
            string fileName = "employees.txt";

            manager.SaveToFile(fileName);

            manager.ReadFromFile(fileName);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static void ShowNotification(string message)
        {
            Console.WriteLine("Notification: " + message);
        }
    }
}
