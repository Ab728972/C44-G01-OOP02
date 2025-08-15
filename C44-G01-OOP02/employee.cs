using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_OOP02
{
    internal class Employee
    {
        public enum SecurityLevel { Guest, Developer, Secretary, DBA, SecurityOfficer }

        public class HiringDate
        {
            public int Day { get; set; }
            public int Month { get; set; }
            public int Year { get; set; }

            public HiringDate(int day, int month, int year)
            {
                Day = day;
                Month = month;
                Year = year;
            }

            public override string ToString() => $"{Day}/{Month}/{Year}";
        }

        public class employee
        {
            private char _gender;
            private decimal _salary;

            public int ID { get; set; }
            public string Name { get; set; }
            public SecurityLevel SecurityLevel { get; set; }
            public HiringDate HireDate { get; set; }

            public char Gender
            {
                get => _gender;
                set => _gender = (value == 'M' || value == 'F') ? value : throw new ArgumentException("Gender must be M or F");
            }

            public decimal Salary
            {
                get => _salary;
                set => _salary = value >= 0 ? value : throw new ArgumentException("Salary cannot be negative");
            }

            public employee(int id, string name, SecurityLevel securityLevel, decimal salary, HiringDate hireDate, char gender)
            {
                ID = id;
                Name = name;
                SecurityLevel = securityLevel;
                Salary = salary;
                HireDate = hireDate;
                Gender = gender;
            }

            public override string ToString()
            {
                return $"ID: {ID}, Name: {Name}, Security: {SecurityLevel}, " +
                       $"Salary: {Salary:C}, Hire Date: {HireDate}, Gender: {Gender}";
            }
        }
    }
}
