using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;
using WebLogin.Controllers;
using WebLogin.Models;

namespace WebLogin.Services
{
    public class QueryDB
    {

        private readonly string _connectionString;
        private readonly DbConnection DbConnect;
        private readonly ILogger<QueryDB> _logger;

        public QueryDB(string connectionString, ILogger<QueryDB> logger)
        {
            _connectionString = connectionString;
            DbConnect = new DbConnection(connectionString);
            DbConnect.checkTableExists();
            _logger = logger;

        }

        public void saveNewUSer(UserModel user)
        {
            try {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                string sql = @"
                INSERT INTO Users (FullName, Username, Email, Password, AccountType, CompanyName, Country, Phone ,DateCreated , CreatedBy , Status , LastLogin ,Role , ProfileImage)
                VALUES (@FullName, @Username, @Email, @Password, @AccountType, @CompanyName, @Country, @Phone , GETDATE() , @CreatedBy  , 1 , NULL , @Role ,NULL)";

                using var cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@FullName", user.FullName);
                cmd.Parameters.AddWithValue("@Username", user.Username);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@Password", user.Password); //  hash passwords later
                cmd.Parameters.AddWithValue("@AccountType", user.AccountType);
                cmd.Parameters.AddWithValue("@CompanyName", user.CompanyName ?? "");
                cmd.Parameters.AddWithValue("@Country", user.Country);
                cmd.Parameters.AddWithValue("@Phone", user.Phone);
                cmd.Parameters.AddWithValue("@CreatedBy", user.FullName ?? "user");  //UpdateUserLogin later wit admin
                cmd.Parameters.AddWithValue("@Role", "User");  // update later 

                cmd.ExecuteNonQuery();
               }
            catch(SqlException se)
            {
                Console.WriteLine(se);
            }

     }
        public UserModel GetUser(string usernameorEmail, string password)
        {
            try
            {

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sqlQuery = "SELECT * FROM Users WHERE (Username = @user OR Email = @user) AND Password = @pass";

                    using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", usernameorEmail);
                        cmd.Parameters.AddWithValue("@pass", password);

                        using var reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            return new UserModel
                            {
                                FullName = reader["FullName"].ToString(),
                                Username = reader["Username"].ToString(),
                                Email = reader["Email"].ToString(),
                                Password = reader["Password"].ToString(),
                                AccountType = reader["AccountType"].ToString(),
                                CompanyName = reader["CompanyName"].ToString(),
                                Country = reader["Country"].ToString(),
                                Phone = reader["Phone"].ToString() ,
                                ProfilePic = reader["ProfileImage"] as byte[] ,
                                Role = reader["Role"].ToString(),
                                Status = Convert.ToInt32(reader["Status"]),
                                LastLogin = reader["LastLogin"].ToString(),
                                CreatedBy = reader["CreatedBy"].ToString(),
                                DateCreated = reader["DateCreated"].ToString() ,

                            };
                        }
                        return null;

                    }

                }
            }
            catch (SqlException se)
            {
                Console.WriteLine(se);
                return null;

            }
        }

        public  void UpdateUserLogin(string username )
        {
    
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sqlQuery = @" UPDATE Users  
                                   SET LastLogin = @login
                                  Where Username = @username
                                  ";

                using(SqlCommand cmd = new SqlCommand(sqlQuery , conn))
                {
                    cmd.Parameters.AddWithValue("@login", DateTime.UtcNow);
                    cmd.Parameters.AddWithValue("@username", username);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected == 0)
                    {
                        throw new Exception($"No rows updated. Username = {username}");
                    }


                }
            }
        }

        public UserModel GetLoggedUser(string usernameorEmail)
        {
            try
            {

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sqlQuery = "SELECT * FROM Users WHERE (Username = @user OR Email = @user)";

                    using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", usernameorEmail);
                    

                        using var reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            return new UserModel
                            {
                                FullName = reader["FullName"].ToString(),
                                Username = reader["Username"].ToString(),
                                Email = reader["Email"].ToString(),
                                Password = reader["Password"].ToString(),
                                AccountType = reader["AccountType"].ToString(),
                                CompanyName = reader["CompanyName"].ToString(),
                                Country = reader["Country"].ToString(),
                                Phone = reader["Phone"].ToString(),
                                ProfilePic = reader["ProfileImage"] as byte[],
                                Role = reader["Role"].ToString(),
                                Status = Convert.ToInt32(reader["Status"]),
                                LastLogin = reader["LastLogin"].ToString(),
                                CreatedBy = reader["CreatedBy"].ToString(),
                                DateCreated = reader["DateCreated"].ToString(),

                            };
                        }
                        return null;

                    }

                }
            }
            catch (SqlException se)
            {
                Console.WriteLine(se);
                return null;

            }
        }

        public void UpdateUserInformation(UserModel user )
        {
            try
            {
                using(SqlConnection conn =new SqlConnection(_connectionString))
                {
                    conn.Open();

                    string sqlquery = @" UPDATE Users SET 
                                         FullName = @FullName,
                                         Email = @Email,
                                         Password = @Password,
                                         AccountType = @AccountType,
                                          CompanyName = @CompanyName,
                                        Country = @Country,
                                        Phone = @Phone,
                                        Status = @Status,
                                        LastLogin = @LastLogin,
                                        Role = @Role,
                                        ProfileImage = @ProfilePic
                                        WHERE Username = @Username";
                    using (SqlCommand cmd = new SqlCommand(sqlquery, conn))
                    {
                        cmd.Parameters.AddWithValue("@FullName", user.FullName ?? "");
                        cmd.Parameters.AddWithValue("@Email", user.Email ?? "");
                        cmd.Parameters.AddWithValue("@Password", user.Password ?? "");
                        cmd.Parameters.AddWithValue("@AccountType", user.AccountType ?? "");
                        cmd.Parameters.AddWithValue("@CompanyName", user.CompanyName ?? "");
                        cmd.Parameters.AddWithValue("@Country", user.Country ?? "");
                        cmd.Parameters.AddWithValue("@Phone", user.Phone ?? "");
                        cmd.Parameters.AddWithValue("@Status", user.Status);
                        cmd.Parameters.AddWithValue("@LastLogin", (object)user.LastLogin ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Role", user.Role ?? "User");
                        cmd.Parameters.AddWithValue("@ProfilePic", (object)user.ProfilePic ?? DBNull.Value);

                        cmd.Parameters.AddWithValue("@Username", user.Username);
                        

                        int rowsAffected = cmd.ExecuteNonQuery();
                        _logger.LogInformation("Rows affected when updating user: {rowsAffected}", rowsAffected);
                    }

                }
            }
            catch(SqlException esq)
            {
                Console.WriteLine("Error Updating , " ,  esq);
                Console.WriteLine(esq.StackTrace);

                _logger.LogError(esq, "SQL error updating user {Username}", user.Username);
                throw;
            }
        }

        public List<UserModel> GetAllUsers()
        {
            var users = new List<UserModel>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sqlQuery = "SELECT * FROM Users ";
                    using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new UserModel
                            {
                                FullName = reader["FullName"].ToString(),
                                Username = reader["Username"].ToString(),
                                Email = reader["Email"].ToString(),
                                UserID = Convert.ToInt32( reader["Id"]),
                                //Password = reader["Password"].ToString(),
                                AccountType = reader["AccountType"].ToString(),
                                CompanyName = reader["CompanyName"].ToString(),
                                Country = reader["Country"].ToString(),
                                Phone = reader["Phone"].ToString(),
                                ProfilePic = reader["ProfileImage"] as byte[],
                                Role = reader["Role"].ToString(),
                                Status = Convert.ToInt32(reader["Status"]),
                                LastLogin = reader["LastLogin"].ToString(),
                                CreatedBy = reader["CreatedBy"].ToString(),
                                DateCreated = reader["DateCreated"].ToString(),
                            });
                        }
                    }
                }
                   
            }
            catch (SqlException se)
            {
                _logger.LogInformation("SQL Exception in GetAllUsers: {message}", se.Message);
                return new List<UserModel>();
            }

            return users;
        }

        public UserModel GetUserById(int userID)
        {
            try
            {

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sqlQuery = "SELECT * FROM Users WHERE Id = @UserID";

                    using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userID);


                        using var reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            return new UserModel
                            {
                                FullName = reader["FullName"].ToString(),
                                Username = reader["Username"].ToString(),
                                Email = reader["Email"].ToString(),
                                Password = reader["Password"].ToString(),
                                AccountType = reader["AccountType"].ToString(),
                                CompanyName = reader["CompanyName"].ToString(),
                                Country = reader["Country"].ToString(),
                                Phone = reader["Phone"].ToString(),
                                ProfilePic = reader["ProfileImage"] as byte[],
                                Role = reader["Role"].ToString(),
                                Status = Convert.ToInt32(reader["Status"]),
                                LastLogin = reader["LastLogin"].ToString(),
                                CreatedBy = reader["CreatedBy"].ToString(),
                                DateCreated = reader["DateCreated"].ToString(),

                            };
                        }
                        return null;

                    }

                }
            }
            catch (SqlException se)
            {
                Console.WriteLine(se);
                return null;

            }
        }

        public void DeleteUser(int userID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sqlQuery = "DELETE FROM Users WHERE Id = @UserID";
                    using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userID);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            _logger.LogWarning("No user found to delete with UserID: {userID}", userID);
                        }
                        else
                        {
                            _logger.LogInformation("User deleted with UserID: {userID}", userID);
                        }
                    }
                }
            }
            catch (SqlException se)
            {
                _logger.LogError(se, "SQL error deleting user with UserID: {userID}", userID);
                throw;
            }
        }

    }
}
