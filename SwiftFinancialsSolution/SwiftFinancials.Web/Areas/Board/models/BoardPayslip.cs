using System;

namespace SwiftFinancials.Web.Areas.BoardPayroll.Models
{
    public class BoardPayslip
    {
        public int PayslipId { get; set; }
        public int PayrollId { get; set; }
        public string EmployeeNo { get; set; }
        public string EmployeeName { get; set; }
        public string BankName { get; set; }
        public string BankAccountNo { get; set; }
        public string BranchCode { get; set; }
        public decimal GrossPay { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetPay { get; set; }
        public DateTime GeneratedDate { get; set; }
    }
}
