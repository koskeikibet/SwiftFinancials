using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using TestApis.Models;

namespace TestApis.Services
{
    public class EmployeeP9FormService
    {
        private readonly string _connectionString;

        public EmployeeP9FormService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["SwiftFin_Dev"].ConnectionString;
        }

        // CREATE
        public void Add(EmployeeP9Form p)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"
INSERT INTO EmployeeP9Forms
(EmployeeId, TaxYear, MonthNo, BasicSalary, BenefitsNonCash, ValueOfQuarters, 
 AffordableHousingLevy, SocialHealthInsuranceFund, PostRetirementMedicalFund, OwnerOccupiedInterest,
 ChargeablePay, TaxCharged, PersonalRelief, InsuranceRelief, PAYETax, GeneratedBy)
VALUES (@EmployeeId, @TaxYear, @MonthNo, @BasicSalary, @BenefitsNonCash, @ValueOfQuarters,
        @AffordableHousingLevy, @SocialHealthInsuranceFund, @PostRetirementMedicalFund, @OwnerOccupiedInterest,
        @ChargeablePay, @TaxCharged, @PersonalRelief, @InsuranceRelief, @PAYETax, @GeneratedBy)";

                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmployeeId", p.EmployeeId);
                cmd.Parameters.AddWithValue("@TaxYear", p.TaxYear);
                cmd.Parameters.AddWithValue("@MonthNo", p.MonthNo);
                cmd.Parameters.AddWithValue("@BasicSalary", p.BasicSalary);
                cmd.Parameters.AddWithValue("@BenefitsNonCash", p.BenefitsNonCash);
                cmd.Parameters.AddWithValue("@ValueOfQuarters", p.ValueOfQuarters);
                cmd.Parameters.AddWithValue("@AffordableHousingLevy", p.AffordableHousingLevy);
                cmd.Parameters.AddWithValue("@SocialHealthInsuranceFund", p.SocialHealthInsuranceFund);
                cmd.Parameters.AddWithValue("@PostRetirementMedicalFund", p.PostRetirementMedicalFund);
                cmd.Parameters.AddWithValue("@OwnerOccupiedInterest", p.OwnerOccupiedInterest);
                cmd.Parameters.AddWithValue("@ChargeablePay", p.ChargeablePay);
                cmd.Parameters.AddWithValue("@TaxCharged", p.TaxCharged);
                cmd.Parameters.AddWithValue("@PersonalRelief", p.PersonalRelief);
                cmd.Parameters.AddWithValue("@InsuranceRelief", p.InsuranceRelief);
                cmd.Parameters.AddWithValue("@PAYETax", p.PAYETax);
                cmd.Parameters.AddWithValue("@GeneratedBy", p.GeneratedBy);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // READ with filters
        public List<EmployeeP9Form> Get(int? EmployeeId = null, int? TaxYear = null, string KRAPin = null, string Name = null)
        {
            var list = new List<EmployeeP9Form>();
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"
SELECT p.*, e.KRAPin, e.Name
FROM EmployeeP9Forms p
JOIN EmployeeProfiles e ON p.EmployeeId = e.EmployeeNumber
WHERE 1=1";

                if (EmployeeId.HasValue) query += " AND p.EmployeeId = @EmployeeId";
                if (TaxYear.HasValue) query += " AND p.TaxYear = @TaxYear";
                if (!string.IsNullOrEmpty(KRAPin)) query += " AND e.KRAPin = @KRAPin";
                if (!string.IsNullOrEmpty(Name)) query += " AND e.Name LIKE '%' + @Name + '%'";

                var cmd = new SqlCommand(query, conn);
                if (EmployeeId.HasValue) cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId.Value);
                if (TaxYear.HasValue) cmd.Parameters.AddWithValue("@TaxYear", TaxYear.Value);
                if (!string.IsNullOrEmpty(KRAPin)) cmd.Parameters.AddWithValue("@KRAPin", KRAPin);
                if (!string.IsNullOrEmpty(Name)) cmd.Parameters.AddWithValue("@Name", Name);

                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new EmployeeP9Form
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                        TaxYear = Convert.ToInt32(reader["TaxYear"]),
                        MonthNo = Convert.ToInt32(reader["MonthNo"]),
                        BasicSalary = Convert.ToDecimal(reader["BasicSalary"]),
                        BenefitsNonCash = Convert.ToDecimal(reader["BenefitsNonCash"]),
                        ValueOfQuarters = Convert.ToDecimal(reader["ValueOfQuarters"]),
                        TotalGrossPay = Convert.ToDecimal(reader["TotalGrossPay"]),
                        AffordableHousingLevy = Convert.ToDecimal(reader["AffordableHousingLevy"]),
                        SocialHealthInsuranceFund = Convert.ToDecimal(reader["SocialHealthInsuranceFund"]),
                        PostRetirementMedicalFund = Convert.ToDecimal(reader["PostRetirementMedicalFund"]),
                        OwnerOccupiedInterest = Convert.ToDecimal(reader["OwnerOccupiedInterest"]),
                        ChargeablePay = Convert.ToDecimal(reader["ChargeablePay"]),
                        TaxCharged = Convert.ToDecimal(reader["TaxCharged"]),
                        PersonalRelief = Convert.ToDecimal(reader["PersonalRelief"]),
                        InsuranceRelief = Convert.ToDecimal(reader["InsuranceRelief"]),
                        PAYETax = Convert.ToDecimal(reader["PAYETax"]),
                        GeneratedBy = reader["GeneratedBy"].ToString(),
                        KRAPin = reader["KRAPin"].ToString(),
                        Name = reader["Name"].ToString(),
                        CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                    });
                }
            }
            return list;
        }

        // UPDATE
        public void Update(EmployeeP9Form p)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"
UPDATE EmployeeP9Forms
SET TaxYear=@TaxYear, MonthNo=@MonthNo, BasicSalary=@BasicSalary, BenefitsNonCash=@BenefitsNonCash,
    ValueOfQuarters=@ValueOfQuarters, AffordableHousingLevy=@AffordableHousingLevy,
    SocialHealthInsuranceFund=@SocialHealthInsuranceFund, PostRetirementMedicalFund=@PostRetirementMedicalFund,
    OwnerOccupiedInterest=@OwnerOccupiedInterest, ChargeablePay=@ChargeablePay, TaxCharged=@TaxCharged,
    PersonalRelief=@PersonalRelief, InsuranceRelief=@InsuranceRelief, PAYETax=@PAYETax,
    GeneratedBy=@GeneratedBy
WHERE Id=@Id";

                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", p.Id);
                cmd.Parameters.AddWithValue("@TaxYear", p.TaxYear);
                cmd.Parameters.AddWithValue("@MonthNo", p.MonthNo);
                cmd.Parameters.AddWithValue("@BasicSalary", p.BasicSalary);
                cmd.Parameters.AddWithValue("@BenefitsNonCash", p.BenefitsNonCash);
                cmd.Parameters.AddWithValue("@ValueOfQuarters", p.ValueOfQuarters);
                cmd.Parameters.AddWithValue("@AffordableHousingLevy", p.AffordableHousingLevy);
                cmd.Parameters.AddWithValue("@SocialHealthInsuranceFund", p.SocialHealthInsuranceFund);
                cmd.Parameters.AddWithValue("@PostRetirementMedicalFund", p.PostRetirementMedicalFund);
                cmd.Parameters.AddWithValue("@OwnerOccupiedInterest", p.OwnerOccupiedInterest);
                cmd.Parameters.AddWithValue("@ChargeablePay", p.ChargeablePay);
                cmd.Parameters.AddWithValue("@TaxCharged", p.TaxCharged);
                cmd.Parameters.AddWithValue("@PersonalRelief", p.PersonalRelief);
                cmd.Parameters.AddWithValue("@InsuranceRelief", p.InsuranceRelief);
                cmd.Parameters.AddWithValue("@PAYETax", p.PAYETax);
                cmd.Parameters.AddWithValue("@GeneratedBy", p.GeneratedBy);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // DELETE
        public void Delete(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = "DELETE FROM EmployeeP9Forms WHERE Id=@Id";
                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // AUTO-GENERATE P9
        public void GenerateP9(int taxYear, int monthNo, string generatedBy)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                var selectPayroll = @"
SELECT pe.EmployeeId, pe.GrossSalary, pe.PAYE, pe.NSSF, pe.SHIF, pe.HousingLevy, pe.OtherDeductions
FROM PayrollEntries pe
JOIN SalaryCycle sc ON pe.SalaryCycleId = sc.Id
WHERE YEAR(sc.StartDate) = @TaxYear AND MONTH(sc.StartDate) = @MonthNo AND pe.PayslipGenerated = 0";

                var cmd = new SqlCommand(selectPayroll, conn);
                cmd.Parameters.AddWithValue("@TaxYear", taxYear);
                cmd.Parameters.AddWithValue("@MonthNo", monthNo);
                var reader = cmd.ExecuteReader();
                var payrollList = new List<EmployeeP9Form>();
                while (reader.Read())
                {
                    payrollList.Add(new EmployeeP9Form
                    {
                        EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                        TaxYear = taxYear,
                        MonthNo = monthNo,
                        BasicSalary = Convert.ToDecimal(reader["GrossSalary"]),
                        BenefitsNonCash = 0,
                        ValueOfQuarters = 0,
                        AffordableHousingLevy = Convert.ToDecimal(reader["HousingLevy"]),
                        SocialHealthInsuranceFund = Convert.ToDecimal(reader["SHIF"]),
                        PostRetirementMedicalFund = 0,
                        OwnerOccupiedInterest = 0,
                        ChargeablePay = Convert.ToDecimal(reader["GrossSalary"]) - Convert.ToDecimal(reader["HousingLevy"]) - Convert.ToDecimal(reader["SHIF"]),
                        TaxCharged = Convert.ToDecimal(reader["PAYE"]),
                        PersonalRelief = 0,
                        InsuranceRelief = 0,
                        PAYETax = Convert.ToDecimal(reader["PAYE"]),
                        GeneratedBy = generatedBy,
                        CreatedAt = DateTime.Now
                    });
                }
                reader.Close();

                foreach (var p9 in payrollList)
                {
                    Add(p9);
                    var updatePayroll = "UPDATE PayrollEntries SET PayslipGenerated = 1 WHERE EmployeeId=@EmployeeId AND PayslipGenerated=0";
                    var cmdUpdate = new SqlCommand(updatePayroll, conn);
                    cmdUpdate.Parameters.AddWithValue("@EmployeeId", p9.EmployeeId);
                    cmdUpdate.ExecuteNonQuery();
                }
            }
        }
    }
}
