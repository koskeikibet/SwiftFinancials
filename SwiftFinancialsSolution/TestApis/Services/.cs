using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace TestApis.Services
{
    public class EmployeePayslipService
    {
        private readonly string _connectionString;

        public EmployeePayslipService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["SwiftFin_Dev"].ConnectionString;
        }

        public IEnumerable<Payroll.Models.EmployeePayslip> GetAll()
        {
            var list = new List<Payroll.Models.EmployeePayslip>();
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("SELECT * FROM EmployeePayslips", conn);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(Map(reader));
                    }
                }
            }
            return list;
        }

        public Payroll.Models.EmployeePayslip GetById(int id)
        {
            Payroll.Models.EmployeePayslip payslip = null;
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("SELECT * FROM EmployeePayslips WHERE PayslipId = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        payslip = Map(reader);
                }
            }
            return payslip;
        }

        public void Add(Payroll.Models.EmployeePayslip payslip)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand(@"
                    INSERT INTO EmployeePayslips 
                    (EmployeeId, SalaryCycleId, GrossSalary, PAYE, NSSF, SHIF, HousingLevy, OtherDeductions, NetSalary, PayslipDate, GeneratedBy, Approved, Remarks)
                    VALUES 
                    (@EmployeeId, @SalaryCycleId, @GrossSalary, @PAYE, @NSSF, @SHIF, @HousingLevy, @OtherDeductions, @NetSalary, @PayslipDate, @GeneratedBy, @Approved, @Remarks)", conn);

                cmd.Parameters.AddWithValue("@EmployeeId", payslip.EmployeeId);
                cmd.Parameters.AddWithValue("@SalaryCycleId", payslip.SalaryCycleId);
                cmd.Parameters.AddWithValue("@GrossSalary", payslip.GrossSalary);
                cmd.Parameters.AddWithValue("@PAYE", payslip.PAYE);
                cmd.Parameters.AddWithValue("@NSSF", payslip.NSSF);
                cmd.Parameters.AddWithValue("@SHIF", payslip.SHIF);
                cmd.Parameters.AddWithValue("@HousingLevy", payslip.HousingLevy);
                cmd.Parameters.AddWithValue("@OtherDeductions", payslip.OtherDeductions);
                cmd.Parameters.AddWithValue("@NetSalary", payslip.NetSalary);
                cmd.Parameters.AddWithValue("@PayslipDate", payslip.PayslipDate);
                cmd.Parameters.AddWithValue("@GeneratedBy", payslip.GeneratedBy);
                cmd.Parameters.AddWithValue("@Approved", payslip.Approved);
                cmd.Parameters.AddWithValue("@Remarks", (object)payslip.Remarks ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Payroll.Models.EmployeePayslip payslip)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand(@"
                    UPDATE EmployeePayslips SET 
                        EmployeeId=@EmployeeId, SalaryCycleId=@SalaryCycleId, GrossSalary=@GrossSalary, PAYE=@PAYE,
                        NSSF=@NSSF, SHIF=@SHIF, HousingLevy=@HousingLevy, OtherDeductions=@OtherDeductions,
                        NetSalary=@NetSalary, PayslipDate=@PayslipDate, GeneratedBy=@GeneratedBy,
                        Approved=@Approved, Remarks=@Remarks
                    WHERE PayslipId=@PayslipId", conn);

                cmd.Parameters.AddWithValue("@PayslipId", payslip.PayslipId);
                cmd.Parameters.AddWithValue("@EmployeeId", payslip.EmployeeId);
                cmd.Parameters.AddWithValue("@SalaryCycleId", payslip.SalaryCycleId);
                cmd.Parameters.AddWithValue("@GrossSalary", payslip.GrossSalary);
                cmd.Parameters.AddWithValue("@PAYE", payslip.PAYE);
                cmd.Parameters.AddWithValue("@NSSF", payslip.NSSF);
                cmd.Parameters.AddWithValue("@SHIF", payslip.SHIF);
                cmd.Parameters.AddWithValue("@HousingLevy", payslip.HousingLevy);
                cmd.Parameters.AddWithValue("@OtherDeductions", payslip.OtherDeductions);
                cmd.Parameters.AddWithValue("@NetSalary", payslip.NetSalary);
                cmd.Parameters.AddWithValue("@PayslipDate", payslip.PayslipDate);
                cmd.Parameters.AddWithValue("@GeneratedBy", payslip.GeneratedBy);
                cmd.Parameters.AddWithValue("@Approved", payslip.Approved);
                cmd.Parameters.AddWithValue("@Remarks", (object)payslip.Remarks ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("DELETE FROM EmployeePayslips WHERE PayslipId=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private Payroll.Models.EmployeePayslip Map(SqlDataReader reader)
        {
            return new Payroll.Models.EmployeePayslip
            {
                PayslipId = Convert.ToInt32(reader["PayslipId"]),
                EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                SalaryCycleId = Convert.ToInt32(reader["SalaryCycleId"]),
                GrossSalary = Convert.ToDecimal(reader["GrossSalary"]),
                PAYE = Convert.ToDecimal(reader["PAYE"]),
                NSSF = Convert.ToDecimal(reader["NSSF"]),
                SHIF = Convert.ToDecimal(reader["SHIF"]),
                HousingLevy = Convert.ToDecimal(reader["HousingLevy"]),
                OtherDeductions = Convert.ToDecimal(reader["OtherDeductions"]),
                NetSalary = Convert.ToDecimal(reader["NetSalary"]),
                PayslipDate = Convert.ToDateTime(reader["PayslipDate"]),
                GeneratedBy = reader["GeneratedBy"].ToString(),
                Approved = Convert.ToBoolean(reader["Approved"]),
                Remarks = reader["Remarks"]?.ToString()
            };
        }
    }
}
