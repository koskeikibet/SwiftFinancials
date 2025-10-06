using SwiftFinancials.Web.Areas.Payroll.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace SwiftFinancials.Web.Areas.Payroll.Services
{
    public class AnnualTaxReportService
    {
        private readonly string _connectionString;

        public AnnualTaxReportService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["SwiftFin_Dev"].ConnectionString;
        }

        // GET with flexible filter
        public IEnumerable<AnnualTaxReport> GetReports(int? employeeId = null, string employeeName = null, string kraPin = null, int? taxYear = null)
        {
            var list = new List<AnnualTaxReport>();
            using (var conn = new SqlConnection(_connectionString))
            {
                string sql = @"
SELECT r.Id, r.EmployeeId, e.Name AS EmployeeName, e.KRAPIN, r.TaxYear, 
       r.TotalGross, r.TotalPAYE, r.TotalNSSF, r.TotalSHIF, r.TotalHousingLevy, 
       r.TotalOtherDeductions, r.TotalNet, r.GeneratedAt
FROM AnnualTaxReports r
JOIN EmployeeProfiles e ON r.EmployeeId = e.EmployeeNumber
WHERE 1=1";

                var cmd = new SqlCommand();
                cmd.Connection = conn;

                if (employeeId.HasValue)
                {
                    sql += " AND r.EmployeeId = @EmployeeId";
                    cmd.Parameters.AddWithValue("@EmployeeId", employeeId.Value);
                }
                if (!string.IsNullOrWhiteSpace(employeeName))
                {
                    sql += " AND e.Name LIKE @EmployeeName";
                    cmd.Parameters.AddWithValue("@EmployeeName", "%" + employeeName + "%");
                }
                if (!string.IsNullOrWhiteSpace(kraPin))
                {
                    sql += " AND e.KRAPIN = @KRAPIN";
                    cmd.Parameters.AddWithValue("@KRAPIN", kraPin);
                }
                if (taxYear.HasValue)
                {
                    sql += " AND r.TaxYear = @TaxYear";
                    cmd.Parameters.AddWithValue("@TaxYear", taxYear.Value);
                }

                sql += " ORDER BY r.TaxYear DESC, r.EmployeeId";
                cmd.CommandText = sql;

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(Map(reader));
                }
            }
            return list;
        }

        // CREATE
        public void Add(AnnualTaxReport report)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                string sql = @"
INSERT INTO AnnualTaxReports
(EmployeeId, TaxYear, TotalGross, TotalPAYE, TotalNSSF, TotalSHIF, TotalHousingLevy, TotalOtherDeductions, TotalNet, GeneratedAt)
VALUES (@EmployeeId, @TaxYear, @TotalGross, @TotalPAYE, @TotalNSSF, @TotalSHIF, @TotalHousingLevy, @TotalOtherDeductions, @TotalNet, GETDATE())";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeId", report.EmployeeId);
                    cmd.Parameters.AddWithValue("@TaxYear", report.TaxYear);
                    cmd.Parameters.AddWithValue("@TotalGross", report.TotalGross);
                    cmd.Parameters.AddWithValue("@TotalPAYE", report.TotalPAYE);
                    cmd.Parameters.AddWithValue("@TotalNSSF", report.TotalNSSF);
                    cmd.Parameters.AddWithValue("@TotalSHIF", report.TotalSHIF);
                    cmd.Parameters.AddWithValue("@TotalHousingLevy", report.TotalHousingLevy);
                    cmd.Parameters.AddWithValue("@TotalOtherDeductions", report.TotalOtherDeductions);
                    cmd.Parameters.AddWithValue("@TotalNet", report.TotalNet);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // UPDATE
        public void Update(AnnualTaxReport report)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                string sql = @"
UPDATE AnnualTaxReports
SET EmployeeId=@EmployeeId, TaxYear=@TaxYear, TotalGross=@TotalGross, TotalPAYE=@TotalPAYE, 
    TotalNSSF=@TotalNSSF, TotalSHIF=@TotalSHIF, TotalHousingLevy=@TotalHousingLevy, 
    TotalOtherDeductions=@TotalOtherDeductions, TotalNet=@TotalNet
WHERE Id=@Id";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", report.Id);
                    cmd.Parameters.AddWithValue("@EmployeeId", report.EmployeeId);
                    cmd.Parameters.AddWithValue("@TaxYear", report.TaxYear);
                    cmd.Parameters.AddWithValue("@TotalGross", report.TotalGross);
                    cmd.Parameters.AddWithValue("@TotalPAYE", report.TotalPAYE);
                    cmd.Parameters.AddWithValue("@TotalNSSF", report.TotalNSSF);
                    cmd.Parameters.AddWithValue("@TotalSHIF", report.TotalSHIF);
                    cmd.Parameters.AddWithValue("@TotalHousingLevy", report.TotalHousingLevy);
                    cmd.Parameters.AddWithValue("@TotalOtherDeductions", report.TotalOtherDeductions);
                    cmd.Parameters.AddWithValue("@TotalNet", report.TotalNet);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // DELETE
        public void Delete(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                string sql = "DELETE FROM AnnualTaxReports WHERE Id=@Id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Map SQL reader to model
        private AnnualTaxReport Map(IDataReader reader)
        {
            return new AnnualTaxReport
            {
                Id = Convert.ToInt32(reader["Id"]),
                EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                EmployeeName = reader["EmployeeName"].ToString(),
                KRAPIN = reader["KRAPIN"].ToString(),
                TaxYear = Convert.ToInt32(reader["TaxYear"]),
                TotalGross = Convert.ToDecimal(reader["TotalGross"]),
                TotalPAYE = Convert.ToDecimal(reader["TotalPAYE"]),
                TotalNSSF = Convert.ToDecimal(reader["TotalNSSF"]),
                TotalSHIF = Convert.ToDecimal(reader["TotalSHIF"]),
                TotalHousingLevy = Convert.ToDecimal(reader["TotalHousingLevy"]),
                TotalOtherDeductions = Convert.ToDecimal(reader["TotalOtherDeductions"]),
                TotalNet = Convert.ToDecimal(reader["TotalNet"]),
                GeneratedAt = Convert.ToDateTime(reader["GeneratedAt"])
            };
        }
    }
}
