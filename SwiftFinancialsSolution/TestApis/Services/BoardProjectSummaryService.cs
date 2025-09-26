using SwiftFinancials.Web.Areas.BoardPayroll.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace SwiftFinancials.Web.Areas.BoardPayroll.Services
{
    public class BoardProjectSummaryService
    {
        private readonly string _connectionString;

        public BoardProjectSummaryService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["SwiftFin_Dev"].ConnectionString;
        }

        public List<BoardProjectSummary> GetAll()
        {
            var list = new List<BoardProjectSummary>();
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"SELECT summary_id, project_code, payroll_id, total_earnings, total_deductions, net_pay, generated_date
                              FROM Board_Project_Summary_Report";

                using (var cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new BoardProjectSummary
                            {
                                SummaryId = Convert.ToInt32(reader["summary_id"]),
                                ProjectCode = reader["project_code"].ToString(),
                                PayrollId = Convert.ToInt32(reader["payroll_id"]),
                                TotalEarnings = (decimal)reader["total_earnings"],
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

        public BoardProjectSummary GetById(int id)
        {
            BoardProjectSummary item = null;
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"SELECT summary_id, project_code, payroll_id, total_earnings, total_deductions, net_pay, generated_date
                              FROM Board_Project_Summary_Report
                              WHERE summary_id=@Id";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            item = new BoardProjectSummary
                            {
                                SummaryId = Convert.ToInt32(reader["summary_id"]),
                                ProjectCode = reader["project_code"].ToString(),
                                PayrollId = Convert.ToInt32(reader["payroll_id"]),
                                TotalEarnings = (decimal)reader["total_earnings"],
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

        public void Add(BoardProjectSummary summary)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"INSERT INTO Board_Project_Summary_Report
                              (project_code, payroll_id, total_earnings, total_deductions, net_pay, generated_date)
                              VALUES (@ProjectCode, @PayrollId, @TotalEarnings, @TotalDeductions, @NetPay, @GeneratedDate)";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProjectCode", summary.ProjectCode);
                    cmd.Parameters.AddWithValue("@PayrollId", summary.PayrollId);
                    cmd.Parameters.AddWithValue("@TotalEarnings", summary.TotalEarnings);
                    cmd.Parameters.AddWithValue("@TotalDeductions", summary.TotalDeductions);
                    cmd.Parameters.AddWithValue("@NetPay", summary.NetPay);
                    cmd.Parameters.AddWithValue("@GeneratedDate", summary.GeneratedDate);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = "DELETE FROM Board_Project_Summary_Report WHERE summary_id=@Id";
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
