namespace Payroll
{
    /// <summary>
    /// Class Payslip 
    /// </summary>
    public class Payslip
    {
        public int EmpId { get; set; } //Employee ID
        public string? Name { get; set; }//Employee Name
        public string? Type { get; set; }//Employee Type(FullTime or Contract)
        public double Gross { get; set; }//Gross Salary
        public double Deductions { get; set; }//Deductions
    }
}