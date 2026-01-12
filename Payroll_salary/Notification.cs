namespace Payroll
{
    /// <summary>
    /// Class notifications to print the notification
    /// </summary>
    static class Notifications
    {
        /// <summary>
        /// Function to print the HR notification
        /// </summary>
        /// <param name="emp">Employees</param>
        /// <param name="slip">Payslip</param>
        public static void HRNotification(Employee emp, Payslip slip)
        {
            Console.WriteLine($"[HR] Salary processed for {emp.Name} ({emp.Type})");
        }
        /// <summary>
        /// Function to print the Finance Notification
        /// </summary>
        /// <param name="emp">Employees</param>
        /// <param name="slip">Payslip</param>
        public static void FinanceNotification(Employee emp, Payslip slip)
        {
            Console.WriteLine($"[Finance] Gross salary ₹{slip.Gross} credited to ID {emp.ID}");
        }
    }
}