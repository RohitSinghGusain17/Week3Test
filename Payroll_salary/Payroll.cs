namespace Payroll
{
    /// <summary>
    /// PayrollProcessor class Created to call CalculateSalary and invoke notification
    /// </summary>
    public class PayrollProcessor
    {
        public SalaryProcessedHandler? SalaryProcessed; //variable with type of delegate
        /// <summary>
        /// Function ProcessPayroll to call CalculateSalary and invoke notification
        /// </summary>
        /// <param name="employees"></param>
        /// <returns>List of slips</returns>
        
        public List<Payslip> ProcessPayroll(List<Employee> employees)
        {
            List<Payslip> slips = new List<Payslip>();//List to store payslips

            foreach (Employee emp in employees)
            {
                Payslip slip = emp.CalculateSalary();
                slips.Add(slip);

                SalaryProcessed?.Invoke(emp, slip);
            }

            return slips;
        }
    }
}