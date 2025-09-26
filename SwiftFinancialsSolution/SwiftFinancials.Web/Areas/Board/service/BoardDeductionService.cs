using SwiftFinancials.Web.Areas.BoardPayroll.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace SwiftFinancials.Web.Areas.BoardPayroll.Services
{
    public class BoardDeductionService
    {
        private readonly string _connectionString;

        public BoardDeductionService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["SwiftFin_Dev"].ConnectionString;
        }

        public List<BoardDeduction> GetAll()
        {
            var list = new List<BoardDeduction>();
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"
                    SELECT d.deduction_id, d.employee_no, emp.employee_name,
                           d.project_code, p.project_name,
                           d.category_code, c.description AS category_desc,
                           d.amount
                    FROM Board_Deductions d
                    INNER JOIN Board_Employees emp ON d.employee_no = emp.employee_no
                    INNER JOIN Board_Projects p ON d.project_code = p.project_code
                    INNER JOIN Board_Categories c ON d.category_code = c.category_code";

                using (var cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new BoardDeduction
                            {
                                DeductionId = Convert.ToInt32(reader["deduction_id"]),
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

        public BoardDeduction GetById(int id)
        {
            BoardDeduction item = null;
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"
                    SELECT d.deduction_id, d.employee_no, emp.employee_name,
                           d.project_code, p.project_name,
                           d.category_code, c.description AS category_desc,
                           d.amount
                    FROM Board_Deductions d
                    INNER JOIN Board_Employees emp ON d.employee_no = emp.employee_no
                    INNER JOIN Board_Projects p ON d.project_code = p.project_code
                    INNER JOIN Board_Categories c ON d.category_code = c.category_code
                    WHERE d.deduction_id = @Id";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            item = new BoardDeduction
                            {
                                DeductionId = Convert.ToInt32(reader["deduction_id"]),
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

        public void Add(BoardDeduction deduction)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"INSERT INTO Board_Deductions (employee_no, project_code, category_code, amount)
                              VALUES (@EmployeeNo, @ProjectCode, @CategoryCode, @Amount)";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeNo", deduction.EmployeeNo);
                    cmd.Parameters.AddWithValue("@ProjectCode", deduction.ProjectCode);
                    cmd.Parameters.AddWithValue("@CategoryCode", deduction.CategoryCode);
                    cmd.Parameters.AddWithValue("@Amount", deduction.Amount);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(BoardDeduction deduction)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"UPDATE Board_Deductions
                              SET employee_no=@EmployeeNo, project_code=@ProjectCode,
                                  category_code=@CategoryCode, amount=@Amount
                              WHERE deduction_id=@Id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", deduction.DeductionId);
                    cmd.Parameters.AddWithValue("@EmployeeNo", deduction.EmployeeNo);
                    cmd.Parameters.AddWithValue("@ProjectCode", deduction.ProjectCode);
                    cmd.Parameters.AddWithValue("@CategoryCode", deduction.CategoryCode);
                    cmd.Parameters.AddWithValue("@Amount", deduction.Amount);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = "DELETE FROM Board_Deductions WHERE deduction_id=@Id";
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
