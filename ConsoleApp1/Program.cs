using System;
using System.Collections.Generic;
using System.IO;

namespace EmployeeRecordManagementSystem
{
    // Employee Class
    class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }

        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Department: {Department}";
        }
    }

    // Task 1: Delegate

    delegate void EmployeeAddedHandler(string message);

    // Employee Manager

    class EmployeeManager
    {
        public event EmployeeAddedHandler EmployeeAdded;

        private List<Employee> employees = new List<Employee>();

        public List<Employee> Employees
        {
            get { return employees; }
        }

        public void AddEmployee(Employee emp)
        {
            employees.Add(emp);

            if (EmployeeAdded != null)
            {
                EmployeeAdded("Employee added successfully!");
            }
        }

        public void DisplayEmployees()
        {
            Console.WriteLine("\nEmployee Records:");

            foreach (Employee emp in employees)
            {
                Console.WriteLine(emp);
            }
        }

        public void UpdateEmployee(int id, string newDepartment)
        {
            Employee emp = employees.Find(e => e.Id == id);

            if (emp != null)
            {
                emp.Department = newDepartment;
                Console.WriteLine("Employee Updated Successfully.");
            }
            else
            {
                Console.WriteLine("Employee Not Found.");
            }
        }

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

        public void SearchEmployee(string keyword)
        {
            Console.WriteLine("\nSearch Result:");

            foreach (Employee emp in employees)
            {
                if (emp.Name.Equals(keyword, StringComparison.OrdinalIgnoreCase)
                    || emp.Id.ToString() == keyword)
                {
                    Console.WriteLine(emp);
                }
            }
        }
    }

    // Task 3: Generic Class

    class GenericBox<T>
    {
        public void Display(T value)
        {
            Console.WriteLine("Generic Value: " + value);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("EMPLOYEE RECORD MANAGEMENT SYSTEM");
            Console.WriteLine("=========================================");

            EmployeeManager manager = new EmployeeManager();

            // Task 1: Delegate & Event

            manager.EmployeeAdded += ShowNotification;

            manager.AddEmployee(new Employee
            {
                Id = 101,
                Name = "Binit",
                Department = "IT"
            });

            manager.AddEmployee(new Employee
            {
                Id = 102,
                Name = "Alkesh",
                Department = "Finance"
            });

            manager.AddEmployee(new Employee
            {
                Id = 103,
                Name = "Prine",
                Department = "HR"
            });

            // Task 2: Collections

            Console.WriteLine("\n===== Employee List =====");
            manager.DisplayEmployees();

            Console.WriteLine("\nUpdating Employee...");
            manager.UpdateEmployee(102, "Accounts");

            Console.WriteLine("\nSearching Employee...");
            manager.SearchEmployee("102");

            Console.WriteLine("\nRemoving Employee...");
            manager.RemoveEmployee(103);

            Console.WriteLine("\nUpdated Employee List:");
            manager.DisplayEmployees();

            // Task 3: Generics

            Console.WriteLine("\n===== Generics =====");

            GenericBox<int> number = new GenericBox<int>();
            number.Display(100);

            GenericBox<string> text = new GenericBox<string>();
            text.Display("Hello C#");

            GenericBox<Employee> employee = new GenericBox<Employee>();
            employee.Display(new Employee
            {
                Id = 104,
                Name = "Aayush",
                Department = "Marketing"
            });

            Console.WriteLine("\nGenerics improve code reusability by allowing the same class or method to work with different data types.");

            // Task 4: File I/O

            Console.WriteLine("\n===== File Handling =====");

            string path = "employees.txt";

            try
            {
                using (StreamWriter writer = new StreamWriter(path))
                {
                    foreach (Employee emp in manager.Employees)
                    {
                        writer.WriteLine(emp);
                    }
                }

                Console.WriteLine("Employee data written successfully.");

                Console.WriteLine("\nReading Data From File:\n");

                string[] lines = File.ReadAllLines(path);

                foreach (string line in lines)
                {
                    Console.WriteLine(line);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("File Error: " + ex.Message);
            }

            Console.WriteLine("\n=========================================");
            Console.WriteLine("Program Completed Successfully.");
            Console.WriteLine("=========================================");

            Console.ReadKey();
        }

        static void ShowNotification(string message)
        {
            Console.WriteLine("Notification: " + message);
        }
    }
}