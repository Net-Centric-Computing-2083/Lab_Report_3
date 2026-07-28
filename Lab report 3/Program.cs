using System;
using System.Collections.Generic;
using System.IO;

namespace EmployeeManagementSystem
{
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
    public delegate void NotificationDelegate(string message);

    class EmployeeManager
    {
        // Event
        public event NotificationDelegate EmployeeAdded;

        private List<Employee> employees = new List<Employee>();

        public void AddEmployee(Employee emp)
        {
            employees.Add(emp);
            EmployeeAdded?.Invoke($"Employee Added: {emp.Name}");
        }

        public void DisplayEmployees()
        {
            Console.WriteLine("\nEmployee Records:");
            foreach (var emp in employees)
            {
                Console.WriteLine(emp);
            }
        }

        public void SearchEmployee(int id)
        {
            Employee emp = employees.Find(e => e.Id == id);

            if (emp != null)
                Console.WriteLine("\nEmployee Found:");
            else
                Console.WriteLine("\nEmployee Not Found");

            if (emp != null)
                Console.WriteLine(emp);
        }

        public void RemoveEmployee(int id)
        {
            employees.RemoveAll(e => e.Id == id);
            Console.WriteLine("Employee Removed Successfully.");
        }

        public List<Employee> GetEmployees()
        {
            return employees;
        }
    }

    // Generic Class
    class GenericStorage<T>
    {
        public T Data { get; set; }

        public void Display()
        {
            Console.WriteLine("Stored Data: " + Data);
        }
    }

    class Program
    {
        static void ShowNotification(string message)
        {
            Console.WriteLine("Notification: " + message);
        }

        static void Main(string[] args)
        {
            EmployeeManager manager = new EmployeeManager();

            // Subscribe Event
            manager.EmployeeAdded += ShowNotification;

            // Add Employees
            manager.AddEmployee(new Employee(101, "John", "IT"));
            manager.AddEmployee(new Employee(102, "Alice", "HR"));

            // Display Employees
            manager.DisplayEmployees();

            // Search Employee
            manager.SearchEmployee(101);

            // Remove Employee
            manager.RemoveEmployee(102);

            // Generic Class Demonstration
            Console.WriteLine("\nGenerics Demonstration:");

            GenericStorage<int> intData = new GenericStorage<int>();
            intData.Data = 100;
            intData.Display();

            GenericStorage<string> stringData = new GenericStorage<string>();
            stringData.Data = "Hello Generics";
            stringData.Display();

            GenericStorage<Employee> empData =
                new GenericStorage<Employee>();

            empData.Data = new Employee(103, "David", "Finance");
            empData.Display();

            // File I/O
            string filePath = "employees.txt";

            try
            {
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    foreach (var emp in manager.GetEmployees())
                    {
                        writer.WriteLine(
                            $"{emp.Id},{emp.Name},{emp.Department}");
                    }
                }

                Console.WriteLine("\nEmployee data saved successfully.");

                Console.WriteLine("\nReading Employee Data:");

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
                Console.WriteLine("File Error: " + ex.Message);
            }
        }
    }
}


