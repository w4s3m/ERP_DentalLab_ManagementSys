using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Data.SqlClient;
using System.Security.Cryptography; 
using System.Threading;

namespace DataTier
{
    public class UserDTO
    {
        public int UserID { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }

        public UserDTO(int userID, string fullName, string username, string passwordHash, string role, bool isActive)
        {
            UserID = userID;
            FullName = fullName;
            Username = username;
            PasswordHash = passwordHash;
            Role = role;
            IsActive = isActive;

        }
    }

    public class clsUserData
    {


        private static string _Connection = clsConnectionstring.Connection;

        public static async Task<DataTable> GetAllUsersAsync()
        {
            DataTable dt = new DataTable();

            string query = @"SELECT UserID, FullName, Username, Role, IsActive 
                            FROM Users;";

            try
            {
                using (SqlConnection conn = new SqlConnection(_Connection))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        await conn.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                clsEventLog.LogError(ex, "GetAllUsersAsync");
                return null;
            }

            return dt;
        }
        public static async Task<UserDTO> GetUserInfoByUsernameAndPassword(string Username, string PasswordHash)
        {
            UserDTO user = null;


            string query = "SELECT UserID, FullName, PasswordHash, Role, IsActive FROM Users WHERE Username = @Username AND  PasswordHash = @PasswordHash";

            using (SqlConnection connection = new SqlConnection(_Connection))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@Username", Username);
                cmd.Parameters.AddWithValue("@PasswordHash", PasswordHash);


                try
                {
                    await connection.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                            user = new UserDTO((int)reader["UserID"], (string)reader["FullName"],
                                Username, PasswordHash, (string)reader["Role"], (bool)reader["IsActive"]);
                        else
                            user = null;
                    }
                }
                catch (Exception ex)
                {
                    clsEventLog.LogError(ex, "GetUserInfoByUsernameAndPassword");
                }

            }

            return user;

        }
        public static async Task<int> UpdateUser(UserDTO user)
        {
            int affectedRows = -1;

            string query = @"UPDATE Users
                           SET FullName = @FullName, 
                               Username = @Username, 
                               PasswordHash = @PasswordHash, 
                               Role = @Role, 
                               IsActive = @IsActive 
                            WHERE UserID = @UserID";

            using (SqlConnection connection = new SqlConnection(_Connection))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@UserID", user.UserID);
                cmd.Parameters.AddWithValue("@FullName", user.FullName);
                cmd.Parameters.AddWithValue("@Username", user.Username);
                cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                cmd.Parameters.AddWithValue("@Role", user.Role);
                cmd.Parameters.AddWithValue("@IsActive", user.IsActive);

                try
                {
                    await connection.OpenAsync();
                    return affectedRows = await cmd.ExecuteNonQueryAsync();
                }
                catch (Exception ex)
                {
                    clsEventLog.LogError(ex, "UpdateUser");
                }

            }

            return affectedRows ;
        }
        public static async Task<UserDTO> GetUserInfoByID(int userID)
        {
            UserDTO user = null;

            string query = "SELECT UserID, FullName, Username, PasswordHash, Role, IsActive FROM Users WHERE UserID = @UserID";

            using (SqlConnection connection = new SqlConnection(_Connection))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@UserID", userID);

                try
                {
                    await connection.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            user = new UserDTO(
                                (int)reader["UserID"],
                                (string)reader["FullName"],
                                (string)reader["Username"],
                                (string)reader["PasswordHash"],
                                (string)reader["Role"],
                                (bool)reader["IsActive"]
                            );
                        }
                        else
                        {
                            user = null;
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsEventLog.LogError(ex, "GetUserInfoByID");
                }

            }

            return user;
        }
        public static async Task<int> AddNewUser(UserDTO DTO)
        {
            int newUserID = -1;

            string query = "INSERT INTO Users (FullName, Username, PasswordHash, Role, IsActive) " +
                  "VALUES (@FullName, @Username, @PasswordHash, @Role, @IsActive); " +
                  "SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(_Connection))
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@FullName", DTO.FullName);
                    cmd.Parameters.AddWithValue("@Username", DTO.Username);
                    cmd.Parameters.AddWithValue("@PasswordHash", DTO.PasswordHash);
                    cmd.Parameters.AddWithValue("@Role", DTO.Role);
                    cmd.Parameters.AddWithValue("@IsActive", DTO.IsActive);
                    try
                    {
                        await connection.OpenAsync();
                        object result = await cmd.ExecuteScalarAsync();

                        if (result != null && int.TryParse(result.ToString(), out int insertedID))
                        {
                            newUserID = insertedID;
                        }
                    }
                    catch (Exception ex)
                    {
                        clsEventLog.LogError(ex, "AddNewUser");
                    }
                    
                }
            }

            return newUserID;
        }
        public static async Task<bool> IsUsernameExists(string username)
        {
            bool exists = false;
            string query = "SELECT 1 FROM Users WHERE Username = @Username";

            using (SqlConnection connection = new SqlConnection(_Connection))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@Username", username);

                try
                {
                    await connection.OpenAsync();
                    object result = await cmd.ExecuteScalarAsync();
                    if (result != null)
                    {
                        exists = true;
                    }
                }
                catch (Exception ex)
                {
                    clsEventLog.LogError(ex, "IsUsernameExists");
                }

            }

            return exists;
        }

    }
}

    

