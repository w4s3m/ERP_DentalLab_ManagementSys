using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace DataTier
{
    public class ClinicDTO
    {
        public int ClinicID { get; set; }
        public string ClinicName { get; set; }
        public string DoctorName { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ImagePath { get; set; }
        public int CurrencyID { get; set; }

        public ClinicDTO(int clinicID, string clinicName, string doctorName, string phoneNumber,
                         string address, bool isActive,
                         DateTime createdAt, string imagePath, int currencyID)
        {
            ClinicID = clinicID;
            ClinicName = clinicName;
            DoctorName = doctorName;
            PhoneNumber = phoneNumber;
            Address = address;
            IsActive = isActive;
            CreatedAt = createdAt;
            ImagePath = imagePath;
            CurrencyID = currencyID;
        }
    }

    public class clsClinicData
    {
        private static string _Connection = clsConnectionstring.Connection;

       
        public static async Task<ClinicDTO> GetClinicByIDAsync(int clinicID)
        {
            ClinicDTO clinic = null;
            string query = @"SELECT ClinicID, ClinicName, DoctorName, PhoneNumber, Address, 
                                    IsActive, CreatedAt, ImagePath, CurrencyID 
                             FROM Clinics WHERE ClinicID = @ClinicID";

            using (SqlConnection connection = new SqlConnection(_Connection))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@ClinicID", clinicID);

                try
                {
                    await connection.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            clinic = new ClinicDTO(
                                (int)reader["ClinicID"],
                                (string)reader["ClinicName"],
                                (string)reader["DoctorName"],
                                (string)reader["PhoneNumber"],
                                reader["Address"] == DBNull.Value ? null : (string)reader["Address"],
                                (bool)reader["IsActive"],
                                (DateTime)reader["CreatedAt"],
                                reader["ImagePath"] == DBNull.Value ? null : (string)reader["ImagePath"],
                                (int)reader["CurrencyID"]
                            );
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsEventLog.LogError(ex, "GetClinicByIDAsync");                }
              
            }

            return clinic;
        }

        public static async Task<DataTable> GetAllClinicsName()
        {
           DataTable dataTable = new DataTable();
            string query = @"SELECT ClinicName, ClinicID FROM Clinics WHERE IsActive = 1";

            using (SqlConnection connection = new SqlConnection(_Connection))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {

                try
                {
                    await connection.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                    
                          dataTable.Load(reader);
                    }
                }
                catch (Exception ex)
                {
                    clsEventLog.LogError(ex, "GetAllClinicsName");
                }
            }

            return dataTable;
        }
        
        public static async Task<DataTable> GetAllClinicsAsync()
        {
            DataTable dt = new DataTable();
            string query = @"SELECT ClinicID, ClinicName, DoctorName, PhoneNumber, 
                                    Address, IsActive, CreatedAt 
                             FROM Clinics
                             ORDER BY ClinicID ASC";

            using (SqlConnection connection = new SqlConnection(_Connection))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                try
                {
                    await connection.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        dt.Load(reader);
                    }
                }
                catch (Exception ex)
                {
                    clsEventLog.LogError(ex, "GetAllClinicsAsync");
                }

            }

            return dt;
        }

        public static async Task<int> AddNewClinicAsync(ClinicDTO clinicDTO)
        {
            int insertedID = -1;
            string query = @"INSERT INTO Clinics (ClinicName, DoctorName, PhoneNumber, Address,  IsActive, CreatedAt, ImagePath, CurrencyID)
                             VALUES (@ClinicName, @DoctorName, @PhoneNumber, @Address, @IsActive, @CreatedAt, @ImagePath, @CurrencyID);
                             SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(_Connection))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@ClinicName", clinicDTO.ClinicName);
                cmd.Parameters.AddWithValue("@DoctorName", clinicDTO.DoctorName);
                cmd.Parameters.AddWithValue("@PhoneNumber", clinicDTO.PhoneNumber);
                cmd.Parameters.AddWithValue("@Address", (object)clinicDTO.Address ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", clinicDTO.IsActive);
                cmd.Parameters.AddWithValue("@CreatedAt", clinicDTO.CreatedAt);
                cmd.Parameters.AddWithValue("@ImagePath", (object)clinicDTO.ImagePath ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CurrencyID", clinicDTO.CurrencyID);

                try
                {
                    await connection.OpenAsync();
                    object result = await cmd.ExecuteScalarAsync();
                    if (result != null && int.TryParse(result.ToString(), out int id))
                    {
                        insertedID = id;
                    }
                }
                catch (Exception ex)
                {
                    clsEventLog.LogError(ex, "AddNewClinicAsync");
                }
              
            }

            return insertedID;
        }

        public static async Task<bool> UpdateClinicAsync(ClinicDTO clinicDTO)
        {
            int rowsAffected = 0;
            string query = @"UPDATE Clinics 
                             SET ClinicName = @ClinicName,
                                 DoctorName = @DoctorName,
                                 PhoneNumber = @PhoneNumber,
                                 Address = @Address,
                                 IsActive = @IsActive,
                                 ImagePath = @ImagePath,
                                 CurrencyID = @CurrencyID
                             WHERE ClinicID = @ClinicID";

            using (SqlConnection connection = new SqlConnection(_Connection))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@ClinicID", clinicDTO.ClinicID);
                cmd.Parameters.AddWithValue("@ClinicName", clinicDTO.ClinicName);
                cmd.Parameters.AddWithValue("@DoctorName", clinicDTO.DoctorName);
                cmd.Parameters.AddWithValue("@PhoneNumber", clinicDTO.PhoneNumber);
                cmd.Parameters.AddWithValue("@Address", (object)clinicDTO.Address ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", clinicDTO.IsActive);
                cmd.Parameters.AddWithValue("@ImagePath", (object)clinicDTO.ImagePath ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CurrencyID", clinicDTO.CurrencyID);

                try
                {
                    await connection.OpenAsync();
                    rowsAffected = await cmd.ExecuteNonQueryAsync();
                }
                catch (Exception ex)
                {
                    clsEventLog.LogError(ex, "UpdateClinicAsync");

                    return false;
                }
               
            }

            return (rowsAffected > 0);
        }

        public static async Task<bool> DeleteClinicAsync(int clinicID)
        {
            int rowsAffected = 0;
            string query = "DELETE FROM Clinics WHERE ClinicID = @ClinicID";

            using (SqlConnection connection = new SqlConnection(_Connection))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@ClinicID", clinicID);

                try
                {
                    await connection.OpenAsync();
                    rowsAffected = await cmd.ExecuteNonQueryAsync();
                }
                catch (Exception ex)
                {
                    clsEventLog.LogError(ex, "DeleteClinicAsync");
                    return false;
                }
                
            }

            return (rowsAffected > 0);
        }


    }
}