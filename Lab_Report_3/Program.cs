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
            Console.WriteLine(value);
        }
    }

    class EmployeeManager
    {
        // Event
        public event EmployeeNotification EmployeeAdded;

        private List<Employee> employees = new List<Employee>();

        public void AddEmployee(Employee emp)
        {
            employees.Add(emp);
            EmployeeAdded?.Invoke($"Employee '{emp.Name}' added successfully.");
        }

        public void DisplayEmployees()
        {
            Console.WriteLine("\nEmployee Records:");

            foreach (Employee emp in employees)
            {
                Console.WriteLine(emp);
            }
        }

        public void SearchEmployeeById(int id)
        {
            Employee emp = employees.Find(e => e.Id == id);

            if (emp != null)
                Console.WriteLine("\nFound: " + emp);
            else
                Console.WriteLine("\nEmployee not found.");
        }

        public void UpdateEmployee(int id, string newDept)
        {
            Employee emp = employees.Find(e => e.Id == id);

            if (emp != null)
            {
                emp.Department = newDept;
                Console.WriteLine("\nEmployee Updated.");
            }
        }

        public void RemoveEmployee(int id)
        {
            Employee emp = employees.Find(e => e.Id == id);

            if (emp != null)
            {
                employees.Remove(emp);
                Console.WriteLine("\nEmployee Removed.");
            }
        }

        public void SaveToFile(string path)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(path))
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
                Console.WriteLine(ex.Message);
            }
        }

        public void ReadFromFile(string path)
        {
            try
            {
                Console.WriteLine("\nEmployee Records from File:\n");

                string[] lines = File.ReadAllLines(path);

                foreach (string line in lines)
                {
                    Console.WriteLine(line);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    class Program
    {
        static void DisplayMessage(string message)
        {
            Console.WriteLine("\nNotification: " + message);
        }

        static void Main(string[] args)
        {
            EmployeeManager manager = new EmployeeManager();

            // Subscribe Event
            manager.EmployeeAdded += DisplayMessage;

            // Add Employees
            manager.AddEmployee(new Employee
            {
                Id = 80010943,
                Name = "Rusha Pokharel",
                Department = "CSIT"
            });

            manager.AddEmployee(new Employee
            {
                Id = 80010950,
                Name = "Trisha Acharya",
                Department = "Manager"
            });

            manager.AddEmployee(new Employee
            {
                Id = 80010934,
                Name = "Babita Thami",
                Department = "BIM"
            });

            manager.DisplayEmployees();

            manager.SearchEmployeeById(80010943);
            manager.SearchEmployeeById(80010934);

            manager.UpdateEmployee(80010950, "Finance");

            manager.DisplayEmployees();

            manager.RemoveEmployee(80010950);

            manager.DisplayEmployees();

            // Generic Class Demonstration
            Console.WriteLine("\nGeneric Class Demonstration:");

            GenericPrinter<int> intPrinter = new GenericPrinter<int>();
            intPrinter.Print(100);

            GenericPrinter<string> stringPrinter = new GenericPrinter<string>();
            stringPrinter.Print("This is message-80010943");

            GenericPrinter<Employee> employeePrinter = new GenericPrinter<Employee>();
            employeePrinter.Print(new Employee
            {
                Id = 200,
                Name = "Tim",
                Department = "Sales"
            });

            // File I/O
            string file = "RushaPokharelEmployeeRecord.txt";

            manager.SaveToFile(file);

            manager.ReadFromFile(file);

            Console.ReadKey();
        }
    }
}