using System;

namespace Lab1
{
    public class Worker
    {
        public string Surname { get; set; }
        public decimal Salary { get; set; }
        public int HireYear { get; set; }

        public Worker()
        {
            Surname = string.Empty;
            Salary = 0m;
            HireYear = DateTime.Now.Year;
        }

        public Worker(string surname, decimal salary, int hireYear)
        {
            Surname = surname;
            Salary = salary;
            HireYear = hireYear;
        }

        public int CalculateExperience()
        {
            return DateTime.Now.Year - HireYear;
        }

        public int DaysSinceHire()
        {
            DateTime hireDate = new DateTime(HireYear, 1, 1);
            return (DateTime.Today - hireDate).Days;
        }

        public override string ToString()
        {
            return string.Format("Работник: {0}, оклад {1:N2} руб., год поступления {2}",
                                 Surname, Salary, HireYear);
        }
    }
}
