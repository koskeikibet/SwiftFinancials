using SwiftFinancials.Web.Areas.BoardPayroll.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace SwiftFinancials.Web.Areas.BoardPayroll.Services
{
    public class BoardEarningService
    {
        private readonly string _connectionString;

        public BoardEarningService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["SwiftFin_Dev"].ConnectionString;
        }

        public List<BoardEarning> GetAll()
        {
            var list = new List<BoardEarning>();
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"
                    SELECT e.earning_id, e.employee_no, emp.employee_name,
                           e.project_code, p.project_name,
                           e.category_code, c.description AS category_desc,
                           e.amount
                    FROM Board_Earnings e
                    INNER JOIN Board_Employees emp ON e.employee_no = emp.employee_no
                    INNER JOIN Board_Projects p ON e.project_code = p.project_code
                    INNER JOIN Board_Categories c ON e.category_code = c.category_code";

                using (var cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new BoardEarning
                            {
                                EarningId = Convert.ToInt32(reader["earning_id"]),
                                EmployeeNo = reader["employee_no"].ToString(),
                                EmployeeName = reader["employee_name"].ToString(),
                                ProjectCode = reader["project_code"].ToString(),
                                ProjectName = reader["project_name"].ToString(),
                                CategoryCode = reader["category_code"].ToString(),
                                CategoryDescription = reader["category_desc"].ToString(),
                                Amount = (decimal)reader["amount"]
                            });
                        }
                    }
                }
            }
            return list;
        }

        public BoardEarning GetById(int id)
        {
            BoardEarning item = null;
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"
                    SELECT e.earning_id, e.employee_no, emp.employee_name,
                           e.project_code, p.project_name,
                           e.category_code, c.description AS category_desc,
                           e.amount
                    FROM Board_Earnings e
                    INNER JOIN Board_Employees emp ON e.employee_no = emp.employee_no
                    INNER JOIN Board_Projects p ON e.project_code = p.project_code
                    INNER JOIN Board_Categories c ON e.category_code = c.category_code
                    WHERE e.earning_id = @Id";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            item = new BoardEarning
                            {
                                EarningId = Convert.ToInt32(reader["earning_id"]),
                                EmployeeNo = reader["employee_no"].ToString(),
                                EmployeeName = reader["employee_name"].ToString(),
                                ProjectCode = reader["project_code"].ToString(),
                                ProjectName = reader["project_name"].ToString(),
                                CategoryCode = reader["category_code"].ToString(),
                                CategoryDescription = reader["category_desc"].ToString(),
                                Amount = (decimal)reader["amount"]
                            };
                        }
                    }
                }
            }
            return item;
        }

        public void Add(BoardEarning earning)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"INSERT INTO Board_Earnings (employee_no, project_code, category_code, amount)
                              VALUES (@EmployeeNo, @ProjectCode, @CategoryCode, @Amount)";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeNo", earning.EmployeeNo);
                    cmd.Parameters.AddWithValue("@ProjectCode", earning.ProjectCode);
                    cmd.Parameters.AddWithValue("@CategoryCode", earning.CategoryCode);
                    cmd.Parameters.AddWithValue("@Amount", earning.Amount);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(BoardEarning earning)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"UPDATE Board_Earnings
                              SET employee_no=@EmployeeNo, project_code=@ProjectCode,
                                  category_code=@CategoryCode, amount=@Amount
                              WHERE earning_id=@Id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", earning.EarningId);
                    cmd.Parameters.AddWithValue("@EmployeeNo", earning.EmployeeNo);
                    cmd.Parameters.AddWithValue("@ProjectCode", earning.ProjectCode);
                    cmd.Parameters.AddWithValue("@CategoryCode", earning.CategoryCode);
                    cmd.Parameters.AddWithValue("@Amount", earning.Amount);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = "DELETE FROM Board_Earnings WHERE earning_id=@Id";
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
