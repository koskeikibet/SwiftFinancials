using System;

namespace SwiftFinancials.Web.Areas.Payroll.Models
{
    public class EmployeePayslip
    {
        public int PayslipId { get; set; }

        // Linkages
        public int EmployeeId { get; set; }
        public int SalaryCycleId { get; set; }

        // Employee & Employer Details
        public string EmployeeName { get; set; }
        public string Designation { get; set; }
        public string Branch { get; set; }
        public string BankAccount { get; set; }
        public string BankName { get; set; }

        // Earnings
        public decimal BasicSalary { get; set; }
        public decimal? HouseAllowance { get; set; }
        public decimal? TransportAllowance { get; set; }
        public decimal? OtherAllowances { get; set; }
        public decimal GrossPay { get; set; }

        // Deductions
        public decimal? PAYE { get; set; }
        public decimal? NHIF { get; set; }
        public decimal? NSSF { get; set; }
        public decimal? HousingLevy { get; set; }
        public decimal? OtherDeductions { get; set; }
        public decimal TotalDeductions { get; set; }

        // Net Pay
        public decimal NetPay { get; set; }

        // Employer Contributions
        public decimal? EmployerNSSF { get; set; }
        public decimal? EmployerHousingLevy { get; set; }

        // Metadata
        public bool PayslipGenerated { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // **New Column**
        public string SalaryCycleName { get; set; }
    }
}
