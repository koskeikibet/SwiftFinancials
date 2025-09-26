using SwiftFinancials.Web.Areas.BoardPayroll.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace SwiftFinancials.Web.Areas.BoardPayroll.Services
{
    public class BoardP9Service
    {
        private readonly string _connectionString;

        public BoardP9Service()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["SwiftFin_Dev"].ConnectionString;
        }

        public List<BoardP9> GetAll()
        {
            var list = new List<BoardP9>();
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"SELECT p9_id, employee_no, payroll_id, employee_name, kra_pin, pay_period, 
                                     taxable_income, tax_charged, relief, net_tax, generated_date
                              FROM Board_P9_Report";

                using (var cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new BoardP9
                            {
                                P9Id = Convert.ToInt32(reader["p9_id"]),
                                EmployeeNo = reader["employee_no"].ToString(),
                                PayrollId = Convert.ToInt32(reader["payroll_id"]),
                                EmployeeName = reader["employee_name"].ToString(),
                                KRAPin = reader["kra_pin"].ToString(),
                                PayPeriod = reader["pay_period"].ToString(),
                                TaxableIncome = (decimal)reader["taxable_income"],
                                TaxCharged = (decimal)reader["tax_charged"],
                                Relief = (decimal)reader["relief"],
                                NetTax = (decimal)reader["net_tax"],
                                GeneratedDate = (DateTime)reader["generated_date"]
                            });
                        }
                    }
                }
            }
            return list;
        }

        public BoardP9 GetById(int id)
        {
            BoardP9 item = null;
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"SELECT p9_id, employee_no, payroll_id, employee_name, kra_pin, pay_period, 
                                     taxable_income, tax_charged, relief, net_tax, generated_date
                              FROM Board_P9_Report
                              WHERE p9_id=@Id";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            item = new BoardP9
                            {
                                P9Id = Convert.ToInt32(reader["p9_id"]),
                                EmployeeNo = reader["employee_no"].ToString(),
                                PayrollId = Convert.ToInt32(reader["payroll_id"]),
                                EmployeeName = reader["employee_name"].ToString(),
                                KRAPin = reader["kra_pin"].ToString(),
                                PayPeriod = reader["pay_period"].ToString(),
                                TaxableIncome = (decimal)reader["taxable_income"],
                                TaxCharged = (decimal)reader["tax_charged"],
                                Relief = (decimal)reader["relief"],
                                NetTax = (decimal)reader["net_tax"],
                                GeneratedDate = (DateTime)reader["generated_date"]
                            };
                        }
                    }
                }
            }
            return item;
        }

        public void Add(BoardP9 p9)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"INSERT INTO Board_P9_Report
                              (employee_no, payroll_id, employee_name, kra_pin, pay_period, taxable_income, tax_charged, relief, net_tax, generated_date)
                              VALUES
                              (@EmployeeNo, @PayrollId, @EmployeeName, @KRAPin, @PayPeriod, @TaxableIncome, @TaxCharged, @Relief, @NetTax, @GeneratedDate)";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeNo", p9.EmployeeNo);
                    cmd.Parameters.AddWithValue("@PayrollId", p9.PayrollId);
                    cmd.Parameters.AddWithValue("@EmployeeName", p9.EmployeeName);
                    cmd.Parameters.AddWithValue("@KRAPin", p9.KRAPin);
                    cmd.Parameters.AddWithValue("@PayPeriod", p9.PayPeriod);
                    cmd.Parameters.AddWithValue("@TaxableIncome", p9.TaxableIncome);
                    cmd.Parameters.AddWithValue("@TaxCharged", p9.TaxCharged);
                    cmd.Parameters.AddWithValue("@Relief", p9.Relief);
                    cmd.Parameters.AddWithValue("@NetTax", p9.NetTax);
                    cmd.Parameters.AddWithValue("@GeneratedDate", p9.GeneratedDate);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = "DELETE FROM Board_P9_Report WHERE p9_id=@Id";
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
