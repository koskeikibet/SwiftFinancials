using System;

namespace SwiftFinancials.Web.Areas.BoardPayroll.Models
{
    public class BoardProjectSummary
    {
        public int SummaryId { get; set; }
        public string ProjectCode { get; set; }
        public int PayrollId { get; set; }
        public decimal TotalEarnings { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetPay { get; set; }
        public DateTime GeneratedDate { get; set; }
    }
}
