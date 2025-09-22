using System;
using System.Collections.Generic;
using System.Linq;

namespace Assignment_10._2._2
{
    class Employee
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public double Salary { get; set; }

        public override string ToString()
        {
            return $"Name: {Name}, Age: {Age}, Salary: {Salary}";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>
            {
                new Employee { Name = "A", Age = 25, Salary = 6000 },
                new Employee { Name = "B", Age = 35, Salary = 7000 },
                new Employee { Name = "C", Age = 28, Salary = 4500 },
                new Employee { Name = "D", Age = 29, Salary = 8000 },
                new Employee { Name = "E", Age = 32, Salary = 5500 }
            };

            var filtered = from e in employees
                           where e.Salary > 5000 && e.Age < 30
                           select e;

            Console.WriteLine("Employees with Salary > 5000 and Age < 30:");
            foreach (var emp in filtered)
            {
                Console.WriteLine(emp);
            }

            Console.ReadLine();
        }
    }
}
