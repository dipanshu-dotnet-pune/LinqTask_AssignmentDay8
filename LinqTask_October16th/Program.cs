using System;
using System.Collections.Generic;
using System.Linq;
using static Program;

class Program
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
        public int Age { get; set; }
    }

    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        List<Employee> employees = new List<Employee>()
                {
                        new Employee { Id = 1, Name = "Sharayu", Department = "HR", Salary = 45000, Age = 25 },
                        new Employee { Id = 2, Name = "Raj", Department = "IT", Salary = 70000, Age = 29 },
                        new Employee { Id = 3, Name = "Dev", Department = "Finance", Salary = 60000, Age = 32 },
                        new Employee { Id = 4, Name = "Yash", Department = "IT", Salary = 85000, Age = 41 },
                        new Employee { Id = 5, Name = "Maharth", Department = "HR", Salary = 50000, Age = 27 },
                        new Employee { Id = 6, Name = "Dipanshu", Department = "Finance", Salary = 75000, Age = 35 },
                        new Employee { Id = 7, Name = "Niti", Department = "IT", Salary = 95000, Age = 38 },
                        new Employee { Id = 8, Name = "Adi", Department = "HR", Salary = 40000, Age = 24 }

                };

        int totalEmployees = employees.Count;
        decimal totalSalary = employees.Sum(e => e.Salary);
        decimal avgSalary = employees.Average(e => e.Salary);
        int youngest = employees.Min(e => e.Age);
        int oldest = employees.Max(e => e.Age);
        Console.WriteLine("===== Company Aggregation Report =====");
        Console.WriteLine($"Total Employees: {totalEmployees}");
        Console.WriteLine($"Total Salary Payout: ₹{totalSalary:N2}");
        Console.WriteLine($"Average Salary: ₹{avgSalary:N2}");
        Console.WriteLine($"Youngest Employee Age: {youngest}");
        Console.WriteLine($"Oldest Employee Age: {oldest}");
        Console.WriteLine();
        Console.WriteLine("===== Department-wise Summary =====");

        var deptGroups = employees.GroupBy(e => e.Department).Select(g => new
        {
            Department = g.Key,
            Count = g.Count(),
            AvgSalary = g.Average(e => e.Salary),
            MinSalary = g.Min(e => e.Salary),
            MaxSalary = g.Max(e => e.Salary)
        });

        foreach (var dept in deptGroups)
        {
            Console.WriteLine($"Department: {dept.Department}");
            Console.WriteLine($"  Employees: {dept.Count}");
            Console.WriteLine($"  Average Salary: ₹{dept.AvgSalary:N2}");
            Console.WriteLine($"  Minimum Salary: ₹{dept.MinSalary:N2}");
            Console.WriteLine($"  Maximum Salary: ₹{dept.MaxSalary:N2}");
            Console.WriteLine();
        }
    }
}

