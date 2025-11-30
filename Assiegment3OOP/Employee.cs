using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Assiegment3OOP
{
    enum Gender
    {
        Male = 1, Female = 2
    }
    enum SecurityLevel
    {
        Guest,
        Developer,
        DBA,
        Secertary
    }
    internal class Employee
    {
        int id;
        string name;
        double salary;
        HiringDate hiringDate;
        Gender gender;
        SecurityLevel securityLevel;

        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public double Salary { get => salary; set => salary = value; }
        public HiringDate HiringDate { get => hiringDate; set => hiringDate = value; }
        public Gender Gender { get => gender; set => gender = value; }
        public SecurityLevel SecurityLevel { get => securityLevel; set => securityLevel = value; }
        public Employee()
        {
            HiringDate = new HiringDate();
        }
        public override string ToString()
        {
            return $"ID::{Id}\n Name::{Name}\n Salary::{string.Format("{0:C}", salary)}\n HiringDate{HiringDate}\nGender::{Gender}\n SecurityLevel{SecurityLevel}";

        }
        public static Employee[] createEmployee(int size)
        {
            if (size > 0)
            {
                Employee[] employees = new Employee[size];
                for (int i = 0; i < size; i++)
                {
                    employees[i] = new Employee();
                }
                return employees;
            }
            return null;
        }
        public static void InsertEmployee(Employee[] employees)
        {
            for (int i = 0; i < employees.Length; i++)
            {
                Console.WriteLine($"Enter Data for Employee number{i + 1} ");
                string name = Console.ReadLine();
                employees[i].Name = name;
                Console.WriteLine("Enter ID");
                employees[i].id = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter Salary");
                employees[i].salary = double.Parse(Console.ReadLine());
                Console.WriteLine("Enter Gender 1 for male 2 for female");
                int vaild = int.Parse(Console.ReadLine());
                if (Enum.IsDefined(typeof(Gender), vaild))
                {
                    employees[i].Gender = (Gender)vaild;
                }
                Console.WriteLine("Enter Hire Date");
                int day = int.Parse(Console.ReadLine() ?? "");
                employees[i].hiringDate.Day = day;
                int MONTH = int.Parse(Console.ReadLine() ?? "");
                employees[i].hiringDate.Month = MONTH;
                int year = int.Parse(Console.ReadLine() ?? "");
                employees[i].hiringDate.Year = year;


            }
        }

        public static void PrintEmployees(Employee[] employes)
        {
            if (employes != null && employes.Length > 0)
            {
                foreach (var item in employes)
                {
                    Console.WriteLine(item.ToString());
                    Console.WriteLine("===========================");
                }
            }
            else
                Console.WriteLine("No EMployee Found");


        }
        public static void SortArray(Employee[] employees)
        {
            for (int i = 0; i < employees.Length; i++)
            {
                {
                    for (int j = i + 1; j < employees.Length; j++)
                    {
                        if (employees[i].hiringDate.Year > employees[j].hiringDate.Year)
                        {
                            int temp = employees[j].hiringDate.Year;
                            employees[j].hiringDate.Year = employees[i].hiringDate.Year;
                            employees[i].hiringDate.Year = temp;
                        }
                    }
                }
            }
        }

    }
}
