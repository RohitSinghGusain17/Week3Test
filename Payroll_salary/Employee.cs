namespace Payroll{
    /// <summary>
    /// Abstract class Employee created
    /// </summary>
    public abstract class Employee
    {
        public int ID{get; set;} //Employee ID
        public string? Name{get; set;} //Employee NAme
        public string? Type{get; set;} //Employee Type (Full time or Contract)
        public double BaseSalary{get; set;} //BaseSalary of employee
        /// <summary>
        /// Abstract function to calculate salary
        /// </summary>
        /// <returns>Payslip</returns>
        public abstract Payslip CalculateSalary();
    }

    /// <summary>
    /// Class FullTime inherited from Employee
    /// </summary>
    class FullTime : Employee
    {
        /// <summary>
        /// overriding function calculate salary
        /// </summary>
        /// <returns>Payslip</returns>
        public override Payslip CalculateSalary()
        {
            double Deduction = BaseSalary * 0.10; // calculate deduction
            return new Payslip
            {
                EmpId=ID,
                Name=Name!,
                Type=Type!,
                Gross=BaseSalary-Deduction,
                Deductions=Deduction,
            };
        }
    }
    /// <summary>
    /// Class Contract inherited from Employee
    /// </summary>
    class Contract : Employee
    {
        /// <summary>
        /// overriding function calculate salary
        /// </summary>
        /// <returns>Payslip</returns>
        public override Payslip CalculateSalary()
        {
            double Deduction = BaseSalary * 0.10;//calculate deducations
            return new Payslip
            {
                EmpId=ID,
                Name=Name!,
                Type=Type!,
                Gross=BaseSalary-Deduction,
                Deductions=Deduction,
            };
        }
    }
}