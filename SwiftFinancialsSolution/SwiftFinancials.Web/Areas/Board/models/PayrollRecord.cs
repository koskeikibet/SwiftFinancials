using System;

namespace SwiftFinancials.Web.Areas.BoardPayroll.Models
{
    public class PayrollRecord
    {
        public int PayrollId { get; set; }
        public string EmployeeNo { get; set; }
        public string ProjectCode { get; set; }
        public decimal GrossPay { get; set; } = 0.00m;
        public decimal TotalDeductions { get; set; } = 0.00m;
        public decimal NetPay { get; set; } = 0.00m;
        public DateTime ProcessedDate { get; set; } = DateTime.Now;
    }
}
