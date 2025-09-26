using SwiftFinancials.Web.Areas.BoardPayroll.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace SwiftFinancials.Web.Areas.BoardPayroll.Services
{
    public class BoardPayrollService
    {
        private readonly string _connectionString;

        public BoardPayrollService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["SwiftFin_Dev"].ConnectionString;
        }

        public List<PayrollRecord> GetAll()
        {
            var list = new List<PayrollRecord>();
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"SELECT payroll_id, employee_no, project_code, gross_pay, total_deductions, net_pay, processed_date 
                              FROM Board_Payroll";
                using (var cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new PayrollRecord
                            {
                                PayrollId = (int)reader["payroll_id"],
                                EmployeeNo = reader["employee_no"].ToString(),
                                ProjectCode = reader["project_code"].ToString(),
                                GrossPay = (decimal)reader["gross_pay"],
                                TotalDeductions = (decimal)reader["total_deductions"],
                                NetPay = (decimal)reader["net_pay"],
                                ProcessedDate = (DateTime)reader["processed_date"]
                            });
                        }
                    }
                }
            }
            return list;
        }

        public PayrollRecord GetById(int id)
        {
            PayrollRecord item = null;
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"SELECT payroll_id, employee_no, project_code, gross_pay, total_deductions, net_pay, processed_date 
                              FROM Board_Payroll WHERE payroll_id=@Id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            item = new PayrollRecord
                            {
                                PayrollId = (int)reader["payroll_id"],
                                EmployeeNo = reader["employee_no"].ToString(),
                                ProjectCode = reader["project_code"].ToString(),
                                GrossPay = (decimal)reader["gross_pay"],
                                TotalDeductions = (decimal)reader["total_deductions"],
                                NetPay = (decimal)reader["net_pay"],
                                ProcessedDate = (DateTime)reader["processed_date"]
                            };
                        }
                    }
                }
            }
            return item;
        }

        public void Add(PayrollRecord payroll)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"INSERT INTO Board_Payroll (employee_no, project_code, gross_pay, total_deductions, net_pay, processed_date)
                              VALUES (@EmployeeNo, @ProjectCode, @GrossPay, @TotalDeductions, @NetPay, @ProcessedDate)";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeNo", payroll.EmployeeNo);
                    cmd.Parameters.AddWithValue("@ProjectCode", payroll.ProjectCode);
                    cmd.Parameters.AddWithValue("@GrossPay", payroll.GrossPay);
                    cmd.Parameters.AddWithValue("@TotalDeductions", payroll.TotalDeductions);
                    cmd.Parameters.AddWithValue("@NetPay", payroll.NetPay);
                    cmd.Parameters.AddWithValue("@ProcessedDate", payroll.ProcessedDate);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(PayrollRecord payroll)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"UPDATE Board_Payroll 
                              SET employee_no=@EmployeeNo, project_code=@ProjectCode, gross_pay=@GrossPay, 
                                  total_deductions=@TotalDeductions, net_pay=@NetPay, processed_date=@ProcessedDate
                              WHERE payroll_id=@Id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", payroll.PayrollId);
                    cmd.Parameters.AddWithValue("@EmployeeNo", payroll.EmployeeNo);
                    cmd.Parameters.AddWithValue("@ProjectCode", payroll.ProjectCode);
                    cmd.Parameters.AddWithValue("@GrossPay", payroll.GrossPay);
                    cmd.Parameters.AddWithValue("@TotalDeductions", payroll.TotalDeductions);
                    cmd.Parameters.AddWithValue("@NetPay", payroll.NetPay);
                    cmd.Parameters.AddWithValue("@ProcessedDate", payroll.ProcessedDate);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = "DELETE FROM Board_Payroll WHERE payroll_id=@Id";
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
