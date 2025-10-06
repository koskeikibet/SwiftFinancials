using SwiftFinancials.Web.Areas.Payroll.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace SwiftFinancials.Web.Areas.Payroll.Services
{
    public class EmployeePayslipService
    {
        private readonly string _connectionString;

        public EmployeePayslipService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["SwiftFin_Dev"].ConnectionString;
        }

        // ====================
        // GET: Flexible filter
        // ====================
        public IEnumerable<EmployeePayslip> GetFilteredPayslips(
            int? employeeId = null,
            string designation = null,
            string salaryCycleName = null,
            DateTime? createdFrom = null,
            DateTime? createdTo = null
        )
        {
            var list = new List<EmployeePayslip>();
            using (var conn = new SqlConnection(_connectionString))
            {
                string sql = "SELECT * FROM EmployeePayslips WHERE 1=1";
                var cmd = new SqlCommand();
                cmd.Connection = conn;

                if (employeeId.HasValue) { sql += " AND EmployeeId=@EmployeeId"; cmd.Parameters.AddWithValue("@EmployeeId", employeeId.Value); }
                if (!string.IsNullOrWhiteSpace(designation)) { sql += " AND Designation LIKE @Designation"; cmd.Parameters.AddWithValue("@Designation", "%" + designation + "%"); }
                if (!string.IsNullOrWhiteSpace(salaryCycleName)) { sql += " AND SalaryCycleName LIKE @SalaryCycleName"; cmd.Parameters.AddWithValue("@SalaryCycleName", "%" + salaryCycleName + "%"); }
                if (createdFrom.HasValue) { sql += " AND CreatedAt >= @CreatedFrom"; cmd.Parameters.AddWithValue("@CreatedFrom", createdFrom.Value); }
                if (createdTo.HasValue) { sql += " AND CreatedAt <= @CreatedTo"; cmd.Parameters.AddWithValue("@CreatedTo", createdTo.Value); }

                sql += " ORDER BY CreatedAt DESC";
                cmd.CommandText = sql;

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(MapReader(reader));
                }
            }
            return list;
        }

        // ====================
        // CREATE
        // ====================
        public void Add(EmployeePayslip p)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                string sql = @"
INSERT INTO EmployeePayslips
(EmployeeId, SalaryCycleId, EmployeeName, Designation, Branch, BankAccount, BankName,
 BasicSalary, HouseAllowance, TransportAllowance, OtherAllowances, GrossPay,
 PAYE, NHIF, NSSF, HousingLevy, OtherDeductions, TotalDeductions,
 NetPay, EmployerNSSF, EmployerHousingLevy, PayslipGenerated, CreatedAt, SalaryCycleName)
VALUES
(@EmployeeId, @SalaryCycleId, @EmployeeName, @Designation, @Branch, @BankAccount, @BankName,
 @BasicSalary, @HouseAllowance, @TransportAllowance, @OtherAllowances, @GrossPay,
 @PAYE, @NHIF, @NSSF, @HousingLevy, @OtherDeductions, @TotalDeductions,
 @NetPay, @EmployerNSSF, @EmployerHousingLevy, @PayslipGenerated, GETDATE(), @SalaryCycleName)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                AddParameters(cmd, p);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ====================
        // UPDATE
        // ====================
        public void Update(EmployeePayslip p)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                string sql = @"
UPDATE EmployeePayslips SET
    EmployeeId=@EmployeeId, SalaryCycleId=@SalaryCycleId, EmployeeName=@EmployeeName,
    Designation=@Designation, Branch=@Branch, BankAccount=@BankAccount, BankName=@BankName,
    BasicSalary=@BasicSalary, HouseAllowance=@HouseAllowance, TransportAllowance=@TransportAllowance, 
    OtherAllowances=@OtherAllowances, GrossPay=@GrossPay,
    PAYE=@PAYE, NHIF=@NHIF, NSSF=@NSSF, HousingLevy=@HousingLevy, OtherDeductions=@OtherDeductions,
    TotalDeductions=@TotalDeductions, NetPay=@NetPay,
    EmployerNSSF=@EmployerNSSF, EmployerHousingLevy=@EmployerHousingLevy,
    PayslipGenerated=@PayslipGenerated, UpdatedAt=GETDATE(),
    SalaryCycleName=@SalaryCycleName
WHERE PayslipId=@PayslipId";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@PayslipId", p.PayslipId);
                AddParameters(cmd, p);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ====================
        // DELETE
        // ====================
        public void Delete(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                string sql = "DELETE FROM EmployeePayslips WHERE PayslipId=@Id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ====================
        // Helper: Map reader to model
        // ====================
        private EmployeePayslip MapReader(SqlDataReader reader)
        {
            return new EmployeePayslip
            {
                PayslipId = Convert.ToInt32(reader["PayslipId"]),
                EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                SalaryCycleId = Convert.ToInt32(reader["SalaryCycleId"]),
                EmployeeName = reader["EmployeeName"].ToString(),
                Designation = reader["Designation"].ToString(),
                Branch = reader["Branch"] as string,
                BankAccount = reader["BankAccount"] as string,
                BankName = reader["BankName"] as string,
                BasicSalary = Convert.ToDecimal(reader["BasicSalary"]),
                HouseAllowance = reader["HouseAllowance"] as decimal?,
                TransportAllowance = reader["TransportAllowance"] as decimal?,
                OtherAllowances = reader["OtherAllowances"] as decimal?,
                GrossPay = Convert.ToDecimal(reader["GrossPay"]),
                PAYE = reader["PAYE"] as decimal?,
                NHIF = reader["NHIF"] as decimal?,
                NSSF = reader["NSSF"] as decimal?,
                HousingLevy = reader["HousingLevy"] as decimal?,
                OtherDeductions = reader["OtherDeductions"] as decimal?,
                TotalDeductions = Convert.ToDecimal(reader["TotalDeductions"]),
                NetPay = Convert.ToDecimal(reader["NetPay"]),
                EmployerNSSF = reader["EmployerNSSF"] as decimal?,
                EmployerHousingLevy = reader["EmployerHousingLevy"] as decimal?,
                PayslipGenerated = Convert.ToBoolean(reader["PayslipGenerated"]),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                UpdatedAt = reader["UpdatedAt"] as DateTime?,
                SalaryCycleName = reader["SalaryCycleName"] as string
            };
        }

        // ====================
        // Helper: Add parameters
        // ====================
        private void AddParameters(SqlCommand cmd, EmployeePayslip p)
        {
            cmd.Parameters.AddWithValue("@EmployeeId", p.EmployeeId);
            cmd.Parameters.AddWithValue("@SalaryCycleId", p.SalaryCycleId);
            cmd.Parameters.AddWithValue("@EmployeeName", p.EmployeeName);
            cmd.Parameters.AddWithValue("@Designation", p.Designation);
            cmd.Parameters.AddWithValue("@Branch", (object)p.Branch ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@BankAccount", (object)p.BankAccount ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@BankName", (object)p.BankName ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@BasicSalary", p.BasicSalary);
            cmd.Parameters.AddWithValue("@HouseAllowance", (object)p.HouseAllowance ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TransportAllowance", (object)p.TransportAllowance ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@OtherAllowances", (object)p.OtherAllowances ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@GrossPay", p.GrossPay);

            cmd.Parameters.AddWithValue("@PAYE", (object)p.PAYE ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@NHIF", (object)p.NHIF ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@NSSF", (object)p.NSSF ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@HousingLevy", (object)p.HousingLevy ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@OtherDeductions", (object)p.OtherDeductions ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TotalDeductions", p.TotalDeductions);

            cmd.Parameters.AddWithValue("@NetPay", p.NetPay);
            cmd.Parameters.AddWithValue("@EmployerNSSF", (object)p.EmployerNSSF ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@EmployerHousingLevy", (object)p.EmployerHousingLevy ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PayslipGenerated", p.PayslipGenerated);
            cmd.Parameters.AddWithValue("@SalaryCycleName", (object)p.SalaryCycleName ?? DBNull.Value);
        }
    }
}
