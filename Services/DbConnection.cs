
using Microsoft.Data.SqlClient;

namespace WebLogin.Services
{
    public class DbConnection
    {
        private readonly string _connectionString;

        public   DbConnection(string connectionString)
        {
            _connectionString = connectionString;  

        }
        public void checkTableExists()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();


            var sql = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
                CREATE TABLE Users (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    FullName NVARCHAR(100),
                    Username NVARCHAR(50) NOT NULL,
                    Email NVARCHAR(100) NOT NULL,
                    Password NVARCHAR(100) NOT NULL,
                    AccountType NVARCHAR(50),
                    CompanyName NVARCHAR(100),
                    Country NVARCHAR(50),
                    Phone NVARCHAR(20), 
                    DateCreated DATETIME DEFAULT GETDATE() NOT NULL,
                        CreatedBy NVARCHAR(100) NULL,
                        Status BIT DEFAULT 1 NOT NULL,  
                        LastLogin DATETIME NULL , 
                     Role NVARCHAR(20) DEFAULT 'User' NOT NULL

                )";

            using var cmd = new SqlCommand(sql, conn);
            cmd.ExecuteNonQuery();



        }

 


    }
}
