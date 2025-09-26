using System;

namespace SwiftFinancials.Web.Areas.BoardPayroll.Models
{
    public class BoardP9
    {
        public int P9Id { get; set; }
        public string EmployeeNo { get; set; }
        public int PayrollId { get; set; }
        public string EmployeeName { get; set; }
        public string KRAPin { get; set; }
        public string PayPeriod { get; set; }
        public decimal TaxableIncome { get; set; }
        public decimal TaxCharged { get; set; }
        public decimal Relief { get; set; }
        public decimal NetTax { get; set; }
        public DateTime GeneratedDate { get; set; }
    }
}
