using SwiftFinancials.Web.Areas.BoardPayroll.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace SwiftFinancials.Web.Areas.BoardPayroll.Services
{
    public class BoardPAYESetupService
    {
        private readonly string _connectionString;

        public BoardPAYESetupService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["SwiftFin_Dev"].ConnectionString;
        }

        public List<BoardPAYESetup> GetAll()
        {
            var list = new List<BoardPAYESetup>();

            using (var conn = new SqlConnection(_connectionString))
            {
                var query = "SELECT paye_id, percentage, effective_date FROM Board_PAYE_Setup";
                using (var cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new BoardPAYESetup
                            {
                                PayeId = (int)reader["paye_id"],
                                Percentage = (int)reader["percentage"],
                                EffectiveDate = (DateTime)reader["effective_date"]
                            });
                        }
                    }
                }
            }
            return list;
        }

        public BoardPAYESetup GetById(int id)
        {
            BoardPAYESetup item = null;

            using (var conn = new SqlConnection(_connectionString))
            {
                var query = "SELECT paye_id, percentage, effective_date FROM Board_PAYE_Setup WHERE paye_id=@id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            item = new BoardPAYESetup
                            {
                                PayeId = (int)reader["paye_id"],
                                Percentage = (int)reader["percentage"],
                                EffectiveDate = (DateTime)reader["effective_date"]
                            };
                        }
                    }
                }
            }
            return item;
        }

        public void Add(BoardPAYESetup setup)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"INSERT INTO Board_PAYE_Setup (percentage, effective_date) 
                              VALUES (@percentage, @effective_date)";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@percentage", setup.Percentage);
                    cmd.Parameters.AddWithValue("@effective_date", setup.EffectiveDate);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(BoardPAYESetup setup)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = @"UPDATE Board_PAYE_Setup 
                              SET percentage=@percentage, effective_date=@effective_date
                              WHERE paye_id=@id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", setup.PayeId);
                    cmd.Parameters.AddWithValue("@percentage", setup.Percentage);
                    cmd.Parameters.AddWithValue("@effective_date", setup.EffectiveDate);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var query = "DELETE FROM Board_PAYE_Setup WHERE paye_id=@id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
