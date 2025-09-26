using SwiftFinancials.Web.Areas.BoardPayroll.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace SwiftFinancials.Web.Areas.BoardPayroll.Services
{
    public class BoardPayslipService
    {
        private readonly string _connectionString;

        public BoardPayslipService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["SwiftFin_Dev"].ConnectionString;
        }

        public List<BoardPayslip> GetAll()
        {
            var list = new List<BoardPayslip>();
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"SELECT payslip_id, payroll_id, employee_no, employee_name, bank_name, bank_account_no,
                                     branch_code, gross_pay, total_deductions, net_pay, generated_date
                              FROM Board_Payslip_Report";

                using (var cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new BoardPayslip
                            {
                                PayslipId = Convert.ToInt32(reader["payslip_id"]),
                                PayrollId = Convert.ToInt32(reader["payroll_id"]),
                                EmployeeNo = reader["employee_no"].ToString(),
                                EmployeeName = reader["employee_name"].ToString(),
                                BankName = reader["bank_name"].ToString(),
                                BankAccountNo = reader["bank_account_no"].ToString(),
                                BranchCode = reader["branch_code"].ToString(),
                                GrossPay = (decimal)reader["gross_pay"],
                                TotalDeductions = (decimal)reader["total_deductions"],
                                NetPay = (decimal)reader["net_pay"],
                                GeneratedDate = (DateTime)reader["generated_date"]
                            });
                        }
                    }
                }
            }
            return list;
        }

        public BoardPayslip GetById(int id)
        {
            BoardPayslip item = null;
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"SELECT payslip_id, payroll_id, employee_no, employee_name, bank_name, bank_account_no,
                                     branch_code, gross_pay, total_deductions, net_pay, generated_date
                              FROM Board_Payslip_Report
                              WHERE payslip_id=@Id";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            item = new BoardPayslip
                            {
                                PayslipId = Convert.ToInt32(reader["payslip_id"]),
                                PayrollId = Convert.ToInt32(reader["payroll_id"]),
                                EmployeeNo = reader["employee_no"].ToString(),
                                EmployeeName = reader["employee_name"].ToString(),
                                BankName = reader["bank_name"].ToString(),
                                BankAccountNo = reader["bank_account_no"].ToString(),
                                BranchCode = reader["branch_code"].ToString(),
                                GrossPay = (decimal)reader["gross_pay"],
                                TotalDeductions = (decimal)reader["total_deductions"],
                                NetPay = (decimal)reader["net_pay"],
                                GeneratedDate = (DateTime)reader["generated_date"]
                            };
                        }
                    }
                }
            }
            return item;
        }

        public void Add(BoardPayslip payslip)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"INSERT INTO Board_Payslip_Report 
                              (payroll_id, employee_no, employee_name, bank_name, bank_account_no, branch_code, gross_pay, total_deductions, net_pay, generated_date)
                              VALUES (@PayrollId, @EmployeeNo, @EmployeeName, @BankName, @BankAccountNo, @BranchCode, @GrossPay, @TotalDeductions, @NetPay, @GeneratedDate)";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PayrollId", payslip.PayrollId);
                    cmd.Parameters.AddWithValue("@EmployeeNo", payslip.EmployeeNo);
                    cmd.Parameters.AddWithValue("@EmployeeName", payslip.EmployeeName);
                    cmd.Parameters.AddWithValue("@BankName", (object)payslip.BankName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@BankAccountNo", (object)payslip.BankAccountNo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@BranchCode", (object)payslip.BranchCode ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@GrossPay", payslip.GrossPay);
                    cmd.Parameters.AddWithValue("@TotalDeductions", payslip.TotalDeductions);
                    cmd.Parameters.AddWithValue("@NetPay", payslip.NetPay);
                    cmd.Parameters.AddWithValue("@GeneratedDate", payslip.GeneratedDate);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = "DELETE FROM Board_Payslip_Report WHERE payslip_id=@Id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
