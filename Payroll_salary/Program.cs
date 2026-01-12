using System.Security.Cryptography.X509Certificates;

namespace Payroll
{
    public class Program
    {
        //static List to store all the employees
        public static List<Employee> employees = new List<Employee>();
        /// <summary>
        /// Function to add Employee
        /// </summary>
        /// <param name="employee">Employee</param>
        public static void AddEmployee(Employee employee)
        {
            employees.Add(employee);
        }

        static void Main(string[] args)
        {
            AddEmployee(new FullTime{ID = 1,Name = "Rohit",Type="FullTime",BaseSalary = 50000});
            AddEmployee(new FullTime{ID = 2,Name = "Amit", Type="FullTime", BaseSalary = 300000});
            AddEmployee(new Contract{ID = 3,Name = "Sumit", Type="Contract", BaseSalary = 200000});

            PayrollProcessor process = new PayrollProcessor(); //object  of PayrollProcessor
            process.SalaryProcessed += Notifications.HRNotification;
            process.SalaryProcessed += Notifications.FinanceNotification;

            List<Payslip> slips = process.ProcessPayroll(employees);//Payslip list 

            Console.WriteLine("\n--------------- PAYROLL REPORT -------------");
            int FullTimeTotal=0;
            int ContractTotal=0;
            foreach (var slip in slips)
            {
                int a = (slip.Type=="FullTime") ? FullTimeTotal++ : ContractTotal++;//count
                Console.WriteLine(
                    $"ID:{slip.EmpId} Name:{slip.Name} Type:{slip.Type} " +
                    $"Gross:{slip.Gross} Deduction:{slip.Deductions}");
            }

            //Count Employees
            Console.WriteLine("\n---------------");
            Console.WriteLine("Total Employees: "+slips.Count);
            Console.WriteLine("Total FullTime Employeess: "+FullTimeTotal);
            Console.WriteLine("Total Contract Employees : "+ContractTotal);
        }
    }
}
