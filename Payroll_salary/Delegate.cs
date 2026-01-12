namespace Payroll
{
    /// <summary>
    /// Delegate SalaryProcessedHandler
    /// </summary>
    /// <param name="emp">Employee</param>
    /// <param name="slip">Payslip</param>
    public delegate void SalaryProcessedHandler(Employee emp, Payslip slip);
}