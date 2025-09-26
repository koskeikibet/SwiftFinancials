using SwiftFinancials.Web.Areas.BoardPayroll.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace SwiftFinancials.Web.Areas.BoardPayroll.Services
{
    public class BoardCategoryService
    {
        private readonly string _connectionString;

        public BoardCategoryService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["SwiftFin_Dev"].ConnectionString;
        }

        public List<BoardCategory> GetAll()
        {
            var list = new List<BoardCategory>();

            using (var conn = new SqlConnection(_connectionString))
            {
                var query = "SELECT category_code, description, type, gl_account, is_taxable FROM Board_Categories";
                using (var cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new BoardCategory
                            {
                                CategoryCode = reader["category_code"].ToString(),
                                Description = reader["description"].ToString(),
                                Type = reader["type"].ToString(),
                                GlAccount = reader["gl_account"].ToString(),
                                IsTaxable = (bool)reader["is_taxable"]
                            });
                        }
                    }
                }
            }
            return list;
        }

        public BoardCategory GetById(string code)
        {
            BoardCategory item = null;

            using (var conn = new SqlConnection(_connectionString))
            {
                var query = "SELECT category_code, description, type, gl_account, is_taxable FROM Board_Categories WHERE category_code = @Code";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Code", code);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            item = new BoardCategory
                            {
                                CategoryCode = reader["category_code"].ToString(),
                                Description = reader["description"].ToString(),
                                Type = reader["type"].ToString(),
                                GlAccount = reader["gl_account"].ToString(),
                                IsTaxable = (bool)reader["is_taxable"]
                            };
                        }
                    }
                }
            }
            return item;
        }

        public void Add(BoardCategory category)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"INSERT INTO Board_Categories (category_code, description, type, gl_account, is_taxable) 
                              VALUES (@CategoryCode, @Description, @Type, @GlAccount, @IsTaxable)";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CategoryCode", category.CategoryCode);
                    cmd.Parameters.AddWithValue("@Description", category.Description);
                    cmd.Parameters.AddWithValue("@Type", category.Type);
                    cmd.Parameters.AddWithValue("@GlAccount", category.GlAccount);
                    cmd.Parameters.AddWithValue("@IsTaxable", category.IsTaxable);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(BoardCategory category)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"UPDATE Board_Categories 
                              SET description=@Description, type=@Type, gl_account=@GlAccount, is_taxable=@IsTaxable
                              WHERE category_code=@CategoryCode";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CategoryCode", category.CategoryCode);
                    cmd.Parameters.AddWithValue("@Description", category.Description);
                    cmd.Parameters.AddWithValue("@Type", category.Type);
                    cmd.Parameters.AddWithValue("@GlAccount", category.GlAccount);
                    cmd.Parameters.AddWithValue("@IsTaxable", category.IsTaxable);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(string code)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = "DELETE FROM Board_Categories WHERE category_code=@Code";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Code", code);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
