using System;

namespace TestApis.Models
{
    public class EmployeeP9Form
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public int TaxYear { get; set; }
        public int MonthNo { get; set; } // 1-12

        public decimal BasicSalary { get; set; }
        public decimal BenefitsNonCash { get; set; }
        public decimal ValueOfQuarters { get; set; }
        public decimal TotalGrossPay { get; set; }

        public decimal AffordableHousingLevy { get; set; }
        public decimal SocialHealthInsuranceFund { get; set; }
        public decimal PostRetirementMedicalFund { get; set; }
        public decimal OwnerOccupiedInterest { get; set; }

        public decimal ChargeablePay { get; set; }
        public decimal TaxCharged { get; set; }
        public decimal PersonalRelief { get; set; }
        public decimal InsuranceRelief { get; set; }
        public decimal PAYETax { get; set; }

        public DateTime CreatedAt { get; set; }
        public string GeneratedBy { get; set; }

        // For filtering (join with EmployeeProfiles)
        public string KRAPin { get; set; }
        public string Name { get; set; }
    }
}
