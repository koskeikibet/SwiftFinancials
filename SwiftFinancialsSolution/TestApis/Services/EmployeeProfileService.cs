using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using TestApis.Models;

namespace TestApis.Services
{
    public class EmployeeProfileService
    {
        private readonly string _connectionString;

        public EmployeeProfileService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["SwiftFin_Dev"].ConnectionString;
        }

        public IEnumerable<EmployeeProfile> GetAll()
        {
            var profiles = new List<EmployeeProfile>();
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("SELECT * FROM EmployeeProfiles", conn);
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    profiles.Add(new EmployeeProfile
                    {
                        EmployeeNumber = (int)reader["EmployeeNumber"],
                        Name = reader["Name"].ToString(),
                        Branch = reader["Branch"].ToString(),
                        Designation = reader["Designation"].ToString(),
                        StartDate = (DateTime)reader["StartDate"],
                        EndDate = reader["EndDate"] as DateTime?,
                        JobGroup = reader["JobGroup"] as string,
                        Disabled = (bool)reader["Disabled"]
                    });
                }
            }
            return profiles;
        }

        public EmployeeProfile GetById(int employeeNumber)
        {
            EmployeeProfile profile = null;
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("SELECT * FROM EmployeeProfiles WHERE EmployeeNumber=@EmployeeNumber", conn);
                cmd.Parameters.AddWithValue("@EmployeeNumber", employeeNumber);
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    profile = new EmployeeProfile
                    {
                        EmployeeNumber = (int)reader["EmployeeNumber"],
                        Name = reader["Name"].ToString(),
                        Branch = reader["Branch"].ToString(),
                        Designation = reader["Designation"].ToString(),
                        StartDate = (DateTime)reader["StartDate"],
                        EndDate = reader["EndDate"] as DateTime?,
                        JobGroup = reader["JobGroup"] as string,
                        Disabled = (bool)reader["Disabled"]
                    };
                }
            }
            return profile;
        }

        internal void Create(EmployeeProfile profile)
        {
            throw new NotImplementedException();
        }

        public void Add(EmployeeProfile profile)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand(@"INSERT INTO EmployeeProfiles 
                    (EmployeeNumber, Name, Branch, Designation, StartDate, EndDate, JobGroup, Disabled) 
                    VALUES (@EmployeeNumber, @Name, @Branch, @Designation, @StartDate, @EndDate, @JobGroup, @Disabled)", conn);

                cmd.Parameters.AddWithValue("@EmployeeNumber", profile.EmployeeNumber);
                cmd.Parameters.AddWithValue("@Name", profile.Name);
                cmd.Parameters.AddWithValue("@Branch", profile.Branch);
                cmd.Parameters.AddWithValue("@Designation", profile.Designation);
                cmd.Parameters.AddWithValue("@StartDate", profile.StartDate);
                cmd.Parameters.AddWithValue("@EndDate", (object)profile.EndDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@JobGroup", (object)profile.JobGroup ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Disabled", profile.Disabled);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(EmployeeProfile profile)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand(@"UPDATE EmployeeProfiles SET 
                    Name=@Name, Branch=@Branch, Designation=@Designation, 
                    StartDate=@StartDate, EndDate=@EndDate, JobGroup=@JobGroup, Disabled=@Disabled 
                    WHERE EmployeeNumber=@EmployeeNumber", conn);

                cmd.Parameters.AddWithValue("@EmployeeNumber", profile.EmployeeNumber);
                cmd.Parameters.AddWithValue("@Name", profile.Name);
                cmd.Parameters.AddWithValue("@Branch", profile.Branch);
                cmd.Parameters.AddWithValue("@Designation", profile.Designation);
                cmd.Parameters.AddWithValue("@StartDate", profile.StartDate);
                cmd.Parameters.AddWithValue("@EndDate", (object)profile.EndDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@JobGroup", (object)profile.JobGroup ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Disabled", profile.Disabled);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int employeeNumber)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("DELETE FROM EmployeeProfiles WHERE EmployeeNumber=@EmployeeNumber", conn);
                cmd.Parameters.AddWithValue("@EmployeeNumber", employeeNumber);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
