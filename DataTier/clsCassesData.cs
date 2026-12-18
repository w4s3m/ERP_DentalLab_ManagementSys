using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Threading.Tasks;
using System.Web;
//using EnterEventLog;
namespace DataTier
{

    public class ToothSelectionDTO
    {
        public int ToothNumber { get; set; }
        public int MaterialID { get; set; }
    }
    public class CaseReviewDTO
    {
        public int ReviewID { get; set; }
        public bool isPaid { get; set; }

        public int CaseID { get; set; }
        public string? ReviewNotes { get; set; }
        public decimal ReviewPrice { get; set; }
        public int CurrencyID { get; set; }
        public int MaterialType { get; set; }
        public int ReviewStatusID { get; set; }
        public DateTime ReviewDate { get; set; }
        public int UserID { get; set; }

        //public CaseReviewDTO() { }

        //public CaseReviewDTO(int caseID, string? reviewNotes, decimal reviewPrice,
        //                     int currencyID, int materialType, int reviewStatusID, DateTime reviewDate, int userID,bool isPaid)
        //{
        //   // this.ReviewID = reviewID;
        //    this.CaseID = caseID;
        //    this.ReviewNotes = reviewNotes;
        //    this.ReviewPrice = reviewPrice;
        //    this.CurrencyID = currencyID;
        //    this.MaterialType = materialType;
        //    this.ReviewStatusID = reviewStatusID;
        //    this.ReviewDate = reviewDate;
        //    this.UserID = userID;
        //    this.isPaid = isPaid;
        //}
    }
    public class CaseDTO
    {
        public CaseDTO(int CaseID , int ClinicID , int PatientID, string Notes, decimal Price, int CurrencyID, int StatusID
            ,DateTime CreatedAt, int UserID, bool isPaid)
        {
            this.CaseID = CaseID;
            this.ClinicID = ClinicID;
            this.PatientID = PatientID;
            this.Notes = Notes;
            this.Price = Price; 
            this.CurrencyID = CurrencyID;   
            this.StatusID = StatusID;   
            this.CreatedAt = CreatedAt;
            this.UserID = UserID;
            this.isPaid  = isPaid;
        }

        public int CaseID { get; set; }
        public int ClinicID { get; set; }
        public int  PatientID{ get; set; }
        public string Notes { get; set; }
        public decimal Price { get; set; }
        public int CurrencyID { get; set; }
        public int StatusID { get; set; }
        public int MaterialID { get; set; }
        public DateTime CreatedAt { get; set; }
        public int UserID { get; set; }
        public bool isPaid { get; set; }
    }


    public class DentalCaseData
    {
        private static string connectionString = clsConnectionstring.Connection;

        public static async Task<DataTable> GetTodayCasesAsync()
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT DentalCases.CaseID,
                    Clinics.ClinicName, 
                    Patients.FullName, 
                    CaseStatus.StatusName, 
                    DentalCases.Price, 
                    Currencies.CurrencyName, 
                    DentalCases.isPaid
                FROM DentalCases 
                INNER JOIN Patients ON DentalCases.PatientID = Patients.PatientID
                INNER JOIN Currencies ON DentalCases.CurrencyID = Currencies.CurrencyID 
                INNER JOIN Clinics ON DentalCases.ClinicID = Clinics.ClinicID
                INNER JOIN CaseStatus ON DentalCases.CaseStatusID = CaseStatus.CaseStatusID
                WHERE DentalCases.CreatedAt >= CAST(GETDATE() AS DATE)
                  AND DentalCases.CreatedAt < DATEADD(day, 1, CAST(GETDATE() AS DATE));";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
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

                clsEventLog.LogError(ex, "GetTodayCasesAsync");

            }
            

            return dt;
        }
    

        public static async Task<DataTable> GetCaseDetailsByCaseIDAsync(int caseID)
        {
            DataTable dt = new DataTable();
            string query = @"
        SELECT 
            Patients.FullName, 
            DentalCases.Price, 
            Patients.CreatedAt, 
            DentalCases.isPaid, 
            DentalCases.Notes, 
            CaseStatus.StatusName, 
            Clinics.ClinicName,
            Currencies.CurrencyName
            FROM Patients 
        INNER JOIN DentalCases ON Patients.PatientID = DentalCases.PatientID 
        INNER JOIN Currencies ON Currencies.CurrencyID= DentalCases.CurrencyID
        INNER JOIN CaseStatus ON DentalCases.CaseStatusID = CaseStatus.CaseStatusID 
        INNER JOIN Clinics ON Patients.ClinicID = Clinics.ClinicID
        WHERE DentalCases.CaseID = @CaseID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CaseID", caseID);
                    try
                    {
                        await conn.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            dt.Load(reader);
                        }
                    }
                    catch (Exception ex)
                    {
                        clsEventLog.LogError(ex, "GetCaseDetailsByCaseIDAsync");
                    }

                }
            }
            return dt;
        }

        public static async Task<DataTable> GetPatientReviewsAsync(int PatientID)
        {
            DataTable dt = new DataTable();
            string query = @"
SELECT 
    Patients.FullName AS PatientName, 
    DentalCases.Notes, 
    DentalCases.Price, 
    DentalCases.CreatedAt, 
DentalCases.CaseID,
    CaseStatus.StatusName, 
    Currencies.CurrencyName, 
    Users.FullName AS UserName,      
    DentalCases.isPaid
FROM DentalCases  
INNER JOIN 
    Patients ON DentalCases.PatientID = Patients.PatientID 
LEFT JOIN 
    Users ON DentalCases.UserID = Users.UserID
INNER JOIN 
    Currencies ON DentalCases.CurrencyID = Currencies.CurrencyID 
INNER JOIN 
    CaseStatus ON DentalCases.CaseStatusID = CaseStatus.CaseStatusID 
WHERE 
    DentalCases.PatientID = @PatientID ";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PatientID", PatientID);

                    try
                    {
                        await conn.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            dt.Load(reader);
                        }
                    }
                    catch (Exception ex)
                    {
                        clsEventLog.LogError(ex, "GetPatientReviewsAsync");
                    }

                }
            }

            return dt;
        }





        public static async Task<bool> UpdatePaymentStatusAsync(int caseID, bool isPaid)
        {
            string query = "UPDATE DentalCases SET isPaid = @isPaid WHERE CaseID = @CaseID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@isPaid", isPaid);
                    command.Parameters.AddWithValue("@CaseID", caseID);

                    try
                    {
                        await connection.OpenAsync();
                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        clsEventLog.LogError(ex, "UpdatePaymentStatusAsync");

                        return false;
                    }
                }
            }
        }

        public static async Task<DataTable> GetCasesByClinicIDAsync(int ClinicID)
        {
            DataTable dt = new DataTable();

            string query = @"
SELECT 
    DentalCases.CaseID, 
    Patients.PatientID, 
    Patients.FullName, 
    DentalCases.Notes, 
    DentalCases.Price, 
	(SELECT COUNT(*) from DentalCases as dc WHERE dc.PatientID = DentalCases.PatientID) as ReviewCounts,
    Currencies.CurrencyName, 
    DentalCases.CreatedAt, 
    CaseStatus.StatusName, 
    Users.FullName as CreatedByUserName, 
    DentalCases.isPaid
FROM DentalCases 
LEFT JOIN Patients ON DentalCases.PatientID = Patients.PatientID 
LEFT JOIN Users ON DentalCases.UserID = Users.UserID 
LEFT JOIN CaseStatus ON DentalCases.CaseStatusID = CaseStatus.CaseStatusID 
LEFT JOIN Currencies ON DentalCases.CurrencyID = Currencies.CurrencyID
WHERE DentalCases.ClinicID = @ClinicID;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ClinicID", ClinicID);

                    try
                    {
                        await connection.OpenAsync();

                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            dt.Load(reader);
                        }
                    }
                    catch (Exception ex)
                    {
                        clsEventLog.LogError(ex, "GetCasesByClinicIDAsync");
                    }
                   
                }
            }

            return dt;
        }
        public static async Task<DataTable> GetClinicTotalsAsync(int clinicID, bool paid)
        {
            DataTable dt = new DataTable();

            string query = @"SELECT 
                                ISNULL(SUM(CASE WHEN CurrencyID = 1 THEN Price ELSE 0 END), 0) AS TotalUSD,
                                ISNULL(SUM(CASE WHEN CurrencyID = 2 THEN Price ELSE 0 END), 0) AS TotalEUR,
                                ISNULL(SUM(CASE WHEN CurrencyID = 3 THEN Price ELSE 0 END), 0) AS TotalTRY
                             FROM DentalCases
                             WHERE ClinicID = @ClinicID  AND isPaid = @Paid";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ClinicID", clinicID);
                    command.Parameters.AddWithValue("@Paid", paid);

                    try
                    {
                        await connection.OpenAsync();

                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            dt.Load(reader);
                        }
                    }
                    catch (Exception ex)
                    {
                        clsEventLog.LogError(ex, "GetClinicTotalsAsync");

                    }
                  
                }
            }

            return dt;
        }
        public static async Task<bool> UpdateCaseStatusAsync(int caseID, int statusID)
        {
            string query = "UPDATE DentalCases SET CaseStatusID = @CaseStatusID WHERE CaseID = @CaseID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CaseID", caseID);
                    cmd.Parameters.AddWithValue("@CaseStatusID", statusID);

                    try
                    {
                        await conn.OpenAsync();
                        int rowsAffected = await cmd.ExecuteNonQueryAsync();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        clsEventLog.LogError(ex, "UpdateCaseStatusAsync");
                        return false;
                    }
                   
                }
            }
        }

        public static async Task<DataTable> GetAllMaterials()
        {
            DataTable dt = new DataTable();

            string Query = "SELECT MaterialName FROM Materials";

            using (SqlConnection Connection = new SqlConnection(connectionString))
            {
                using (SqlCommand comm = new SqlCommand(Query, Connection))
                {

                    try
                    {

                        await Connection.OpenAsync();

                        using (SqlDataReader reader = await comm.ExecuteReaderAsync())
                        {
                            dt.Load(reader);
                        }
                    }
                    catch (Exception ex)
                    {
                        clsEventLog.LogError(ex, "GetAllMaterials");

                    }
                   
                }
            }
            return dt;
        }

        public static async Task<DataTable> GetAllCaseStatus()
        {
            DataTable dt = new DataTable();

            string Query = "SELECT StatusName FROM CaseStatus";
            using (SqlConnection Connection = new SqlConnection(connectionString))
            {
                using (SqlCommand comm = new SqlCommand(Query, Connection))
                {

                    try
                    {

                        await Connection.OpenAsync();

                        using (SqlDataReader reader = await comm.ExecuteReaderAsync())
                        {
                            dt.Load(reader);
                        }
                    }
                    catch (Exception ex)
                    {
                        clsEventLog.LogError(ex, "GetAllCaseStatus");

                    }
                   
                }
            }
            return dt;
        }
        public static async Task<int> AddNewDentalCaseAsync(CaseDTO newCase)
        {
            int newCaseID = -1;
            string query = @"INSERT INTO DentalCases 
                        (ClinicID,  Notes, Price, CurrencyID, CaseStatusID, CreatedAt, UserID, isPaid,PatientID)
                     VALUES 
                     (@ClinicID, @Notes, @Price, @CurrencyID, @CaseStatusID, GETDATE(),  @UserID, @isPaid, @PatientID);
                     SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new(connectionString))
            using (SqlCommand command = new(query, connection))
            {
                command.Parameters.AddWithValue("@ClinicID", newCase.ClinicID);
                command.Parameters.AddWithValue("@PatientID", newCase.PatientID);
                command.Parameters.AddWithValue("@Notes", (object?)newCase.Notes ?? DBNull.Value);
                command.Parameters.AddWithValue("@Price", newCase.Price);
                command.Parameters.AddWithValue("@CurrencyID", newCase.CurrencyID);
                command.Parameters.AddWithValue("@CaseStatusID", newCase.StatusID);
                //command.Parameters.AddWithValue("@CreatedAt", newCase.CreatedAt);
                command.Parameters.AddWithValue("@UserID", newCase.UserID);
                command.Parameters.AddWithValue("@isPaid", newCase.isPaid);

                try
                {
                    await connection.OpenAsync();
                    object? result = await command.ExecuteScalarAsync();

                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        newCaseID = insertedID;
                    }
                }
                catch (Exception ex)
                {
                    clsEventLog.LogError(ex, "AddNewDentalCaseAsync");
                }
                
            }

            return newCaseID;
        }
        public static async Task<int?> GetCaseIDByClinicAndPatientAsync(int clinicID, string patientName)
        {
            int? caseID = null;
            string query = @"SELECT CaseID FROM DentalCases 
                     WHERE ClinicID = @ClinicID AND PatientName = @PatientName";

            using (SqlConnection connection = new(connectionString))
            using (SqlCommand command = new(query, connection))
            {
                command.Parameters.AddWithValue("@ClinicID", clinicID);
                command.Parameters.AddWithValue("@PatientName", patientName.Trim());

                try
                {
                    await connection.OpenAsync();
                    object? result = await command.ExecuteScalarAsync();

                    if (result != null && int.TryParse(result.ToString(), out int id))
                    {
                        caseID = id;
                    }
                }
                catch (Exception ex)
                {
                    clsEventLog.LogError(ex, "GetCaseIDByClinicAndPatientAsync");
                }

            }

            return caseID;
        }
        public static async Task<bool> DeleteCaseByID(int CaseID)
        {

            string query = "DELETE FROM DentalCases WHERE CaseID = @CaseID";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CaseID", CaseID);
                try
                {
                    await connection.OpenAsync();
                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
                catch (Exception e)
                {
                    clsEventLog.LogError(e, "DeleteCaseByID");
                    return false;
                }
                
            }


        }

        public static async Task<int> GetOrCreatePatientID(string fullName, int ClinicID)
        {
            int patientID = -1;

            {
                string checkQuery = "SELECT PatientID FROM Patients WHERE FullName = @FullName AND ClinicID = @ClinicID";

                using (SqlConnection conn = new SqlConnection(connectionString))

                using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                {
                    try
                    {

                        cmd.Parameters.AddWithValue("@FullName", fullName.Trim());
                        cmd.Parameters.AddWithValue("@ClinicID", ClinicID);
                        await conn.OpenAsync();
                        object result = await cmd.ExecuteScalarAsync();

                        if (result != null && result != DBNull.Value)
                        {
                            patientID = Convert.ToInt32(result);
                            return patientID;
                        }

                        if (patientID == -1)
                        {
                            string insertQuery = @"INSERT INTO Patients (FullName, CreatedAt, ClinicID) OUTPUT INSERTED.PatientID 
                    VALUES (@FullName, GETDATE() ,@ClinicID)";

                            using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                            {
                                insertCmd.Parameters.AddWithValue("@FullName", fullName.Trim());
                                insertCmd.Parameters.AddWithValue("@ClinicID", ClinicID);
                                patientID = Convert.ToInt32(insertCmd.ExecuteScalar());
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        clsEventLog.LogError(ex, "GetOrCreatePatientID");
                    }

                }
            }
                    return patientID;
        }
        public static async Task<bool> AddCaseTooth(int caseID, int toothNumber, int materialID)
        {
            bool isInserted = false;
            string query = @"INSERT INTO CaseTeeth (CaseID, ToothNumber, MaterialID) 
                             VALUES (@CaseID, @ToothNumber, @MaterialID)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CaseID", caseID);
                    cmd.Parameters.AddWithValue("@ToothNumber", toothNumber);
                    cmd.Parameters.AddWithValue("@MaterialID", materialID);

                    try
                    {
                        await conn.OpenAsync();
                        int rowsAffected = await cmd.ExecuteNonQueryAsync();
                        isInserted = (rowsAffected > 0);
                    }
                    catch (Exception ex)
                    {
                        clsEventLog.LogError(ex, "AddCaseTooth");

                    }

                }
            }

            return isInserted;
        }
        public static async Task<DataTable> GetCaseTeethByCaseID(int caseID)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT CaseTeeth.ToothNumber ,Materials.MaterialName FROM CaseTeeth 
                    Inner JOIN Materials on Materials.MaterialID = CaseTeeth.MaterialID WHERE CaseID = @CaseID";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CaseID", caseID);
                    try
                    {
                        await conn.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            dt.Load(reader);
                        }
                    }
                    catch (Exception ex)
                    {
                        clsEventLog.LogError(ex, "GetCaseTeethByCaseID");
                    }

                }
            }
            return dt;
        }
    }



}




