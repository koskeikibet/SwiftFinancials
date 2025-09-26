using SwiftFinancials.Web.Areas.BoardPayroll.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace SwiftFinancials.Web.Areas.BoardPayroll.Services
{
    public class BoardEmployeeService
    {
        private readonly string _connectionString;

        public BoardEmployeeService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["SwiftFin_Dev"].ConnectionString;
        }

        public List<BoardEmployee> GetAll()
        {
            var list = new List<BoardEmployee>();

            using (var conn = new SqlConnection(_connectionString))
            {
                var query = "SELECT employee_no, employee_name, id_number, kra_pin, address, bank_name, bank_account_no, branch_code FROM Board_Employees";
                using (var cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new BoardEmployee
                            {
                                EmployeeNo = reader["employee_no"].ToString(),
                                EmployeeName = reader["employee_name"].ToString(),
                                IdNumber = reader["id_number"].ToString(),
                                KraPin = reader["kra_pin"].ToString(),
                                Address = reader["address"].ToString(),
                                BankName = reader["bank_name"].ToString(),
                                BankAccountNo = reader["bank_account_no"].ToString(),
                                BranchCode = reader["branch_code"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public BoardEmployee GetById(string empNo)
        {
            BoardEmployee item = null;

            using (var conn = new SqlConnection(_connectionString))
            {
                var query = "SELECT employee_no, employee_name, id_number, kra_pin, address, bank_name, bank_account_no, branch_code FROM Board_Employees WHERE employee_no = @EmpNo";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmpNo", empNo);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            item = new BoardEmployee
                            {
                                EmployeeNo = reader["employee_no"].ToString(),
                                EmployeeName = reader["employee_name"].ToString(),
                                IdNumber = reader["id_number"].ToString(),
                                KraPin = reader["kra_pin"].ToString(),
                                Address = reader["address"].ToString(),
                                BankName = reader["bank_name"].ToString(),
                                BankAccountNo = reader["bank_account_no"].ToString(),
                                BranchCode = reader["branch_code"].ToString()
                            };
                        }
                    }
                }
            }
            return item;
        }

        public void Add(BoardEmployee emp)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"INSERT INTO Board_Employees 
                              (employee_no, employee_name, id_number, kra_pin, address, bank_name, bank_account_no, branch_code) 
                              VALUES (@EmployeeNo, @EmployeeName, @IdNumber, @KraPin, @Address, @BankName, @BankAccountNo, @BranchCode)";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeNo", emp.EmployeeNo);
                    cmd.Parameters.AddWithValue("@EmployeeName", emp.EmployeeName);
                    cmd.Parameters.AddWithValue("@IdNumber", emp.IdNumber);
                    cmd.Parameters.AddWithValue("@KraPin", emp.KraPin);
                    cmd.Parameters.AddWithValue("@Address", (object)emp.Address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@BankName", (object)emp.BankName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@BankAccountNo", (object)emp.BankAccountNo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@BranchCode", (object)emp.BranchCode ?? DBNull.Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(BoardEmployee emp)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"UPDATE Board_Employees 
                              SET employee_name=@EmployeeName, id_number=@IdNumber, kra_pin=@KraPin, 
                                  address=@Address, bank_name=@BankName, bank_account_no=@BankAccountNo, branch_code=@BranchCode
                              WHERE employee_no=@EmployeeNo";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeNo", emp.EmployeeNo);
                    cmd.Parameters.AddWithValue("@EmployeeName", emp.EmployeeName);
                    cmd.Parameters.AddWithValue("@IdNumber", emp.IdNumber);
                    cmd.Parameters.AddWithValue("@KraPin", emp.KraPin);
                    cmd.Parameters.AddWithValue("@Address", (object)emp.Address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@BankName", (object)emp.BankName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@BankAccountNo", (object)emp.BankAccountNo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@BranchCode", (object)emp.BranchCode ?? DBNull.Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(string empNo)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = "DELETE FROM Board_Employees WHERE employee_no=@EmpNo";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmpNo", empNo);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
