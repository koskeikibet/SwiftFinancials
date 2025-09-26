using SwiftFinancials.Web.Areas.BoardPayroll.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace SwiftFinancials.Web.Areas.BoardPayroll.Services
{
    public class BoardProjectService
    {
        private readonly string _connectionString;

        public BoardProjectService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["SwiftFin_Dev"].ConnectionString;
        }

        public List<BoardProject> GetAll()
        {
            var list = new List<BoardProject>();

            using (var conn = new SqlConnection(_connectionString))
            {
                var query = "SELECT project_code, project_name, project_date, description FROM Board_Projects";
                using (var cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new BoardProject
                            {
                                ProjectCode = reader["project_code"].ToString(),
                                ProjectName = reader["project_name"].ToString(),
                                ProjectDate = (DateTime)reader["project_date"],
                                Description = reader["description"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public BoardProject GetById(string code)
        {
            BoardProject item = null;

            using (var conn = new SqlConnection(_connectionString))
            {
                var query = "SELECT project_code, project_name, project_date, description FROM Board_Projects WHERE project_code = @Code";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Code", code);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            item = new BoardProject
                            {
                                ProjectCode = reader["project_code"].ToString(),
                                ProjectName = reader["project_name"].ToString(),
                                ProjectDate = (DateTime)reader["project_date"],
                                Description = reader["description"].ToString()
                            };
                        }
                    }
                }
            }
            return item;
        }

        public void Add(BoardProject project)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"INSERT INTO Board_Projects (project_code, project_name, project_date, description) 
                              VALUES (@ProjectCode, @ProjectName, @ProjectDate, @Description)";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProjectCode", project.ProjectCode);
                    cmd.Parameters.AddWithValue("@ProjectName", project.ProjectName);
                    cmd.Parameters.AddWithValue("@ProjectDate", project.ProjectDate);
                    cmd.Parameters.AddWithValue("@Description", (object)project.Description ?? DBNull.Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(BoardProject project)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"UPDATE Board_Projects 
                              SET project_name=@ProjectName, project_date=@ProjectDate, description=@Description
                              WHERE project_code=@ProjectCode";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProjectCode", project.ProjectCode);
                    cmd.Parameters.AddWithValue("@ProjectName", project.ProjectName);
                    cmd.Parameters.AddWithValue("@ProjectDate", project.ProjectDate);
                    cmd.Parameters.AddWithValue("@Description", (object)project.Description ?? DBNull.Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(string code)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = "DELETE FROM Board_Projects WHERE project_code=@Code";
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
