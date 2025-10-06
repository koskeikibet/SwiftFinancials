using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using TestApis.Models;

namespace TestApis.Services

{
    public class AnnualTaxReportService
    {
        private readonly string _connectionString;

        public AnnualTaxReportService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["SwiftFin_Dev"].ConnectionString;
        }

        // GET with filters
        public List<AnnualTaxReport> GetAnnualTaxReports(int? employeeId, string employeeName, string krapin, int? taxYear)
        {
            var reports = new List<AnnualTaxReport>();

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                var query = @"
                    SELECT r.Id, r.EmployeeId, e.Name AS EmployeeName, e.KRAPIN, r.TaxYear,
                           r.TotalGross, r.TotalPAYE, r.TotalNSSF, r.TotalSHIF,
                           r.TotalHousingLevy, r.TotalOtherDeductions, r.TotalNet, r.GeneratedAt
                    FROM AnnualTaxReports r
                    JOIN EmployeeProfiles e ON r.EmployeeId = e.EmployeeNumber
                    WHERE (r.EmployeeId = @EmployeeId OR @EmployeeId IS NULL)
                      AND (e.Name LIKE '%' + @EmployeeName + '%' OR @EmployeeName IS NULL)
                      AND (e.KRAPIN = @KRAPIN OR @KRAPIN IS NULL)
                      AND (r.TaxYear = @TaxYear OR @TaxYear IS NULL)";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeId", employeeId.HasValue ? (object)employeeId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@EmployeeName", !string.IsNullOrWhiteSpace(employeeName) ? (object)employeeName : DBNull.Value);
                    cmd.Parameters.AddWithValue("@KRAPIN", !string.IsNullOrWhiteSpace(krapin) ? (object)krapin : DBNull.Value);
                    cmd.Parameters.AddWithValue("@TaxYear", taxYear.HasValue ? (object)taxYear.Value : DBNull.Value);


                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            reports.Add(new AnnualTaxReport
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
                            });
                        }
                    }
                }
            }

            return reports;
        }

        // CREATE
        public bool CreateAnnualTaxReport(AnnualTaxReport report)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var query = @"
                    INSERT INTO AnnualTaxReports 
                    (EmployeeId, TaxYear, TotalGross, TotalPAYE, TotalNSSF, TotalSHIF, 
                     TotalHousingLevy, TotalOtherDeductions, TotalNet, GeneratedAt)
                    VALUES (@EmployeeId, @TaxYear, @TotalGross, @TotalPAYE, @TotalNSSF, 
                            @TotalSHIF, @TotalHousingLevy, @TotalOtherDeductions, @TotalNet, GETDATE())";

                using (var cmd = new SqlCommand(query, conn))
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

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // UPDATE
        public bool UpdateAnnualTaxReport(AnnualTaxReport report)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var query = @"
                    UPDATE AnnualTaxReports
                    SET TotalGross = @TotalGross,
                        TotalPAYE = @TotalPAYE,
                        TotalNSSF = @TotalNSSF,
                        TotalSHIF = @TotalSHIF,
                        TotalHousingLevy = @TotalHousingLevy,
                        TotalOtherDeductions = @TotalOtherDeductions,
                        TotalNet = @TotalNet
                    WHERE Id = @Id";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", report.Id);
                    cmd.Parameters.AddWithValue("@TotalGross", report.TotalGross);
                    cmd.Parameters.AddWithValue("@TotalPAYE", report.TotalPAYE);
                    cmd.Parameters.AddWithValue("@TotalNSSF", report.TotalNSSF);
                    cmd.Parameters.AddWithValue("@TotalSHIF", report.TotalSHIF);
                    cmd.Parameters.AddWithValue("@TotalHousingLevy", report.TotalHousingLevy);
                    cmd.Parameters.AddWithValue("@TotalOtherDeductions", report.TotalOtherDeductions);
                    cmd.Parameters.AddWithValue("@TotalNet", report.TotalNet);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // DELETE
        public bool DeleteAnnualTaxReport(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var query = "DELETE FROM AnnualTaxReports WHERE Id = @Id";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
