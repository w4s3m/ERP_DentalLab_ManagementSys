using DataTier; 
using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BusinessTier
{
    public class clsUser
    {

        public UserDTO usDTO
        {
            get
            {
                return new UserDTO(this.UserID, this.FullName, this.Username, this.PasswordHash, this.Role, this.IsActive);
            }
        }

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int UserID { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
      

        public clsUser()
        {
            this.UserID = -1;
            this.FullName = string.Empty;
            this.Username = string.Empty;
            this.PasswordHash = string.Empty;
            this.Role = "Technician";
            this.IsActive = true;
            Mode = enMode.AddNew;
        }

        private clsUser(int userID, string fullName, string username, string passwordHash,
                        string role, bool isActive)
        {
            this.UserID = userID;
            this.FullName = fullName;
            this.Username = username;
            this.PasswordHash = passwordHash;
            this.Role = role;
            this.IsActive = isActive;

            Mode = enMode.Update;
        }
        public static async Task<DataTable> GetAllUsersAsync()
        {
            return await clsUserData.GetAllUsersAsync();
        }
        public static string ComputeHash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));

                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }
        public static async Task<UserDTO> loginUser(string username, string passwordHash)
        {

            UserDTO user =  await clsUserData.GetUserInfoByUsernameAndPassword(username, passwordHash);
             
            if (user != null)
                return user;
            else
                return null;
        }

        public static async Task<clsUser> GetUserByID(int userID)
        {
            UserDTO userDTO = await clsUserData.GetUserInfoByID(userID);
            if (userDTO != null)
                return new clsUser(userDTO.UserID, userDTO.FullName, userDTO.Username, userDTO.PasswordHash,
                                   userDTO.Role, userDTO.IsActive);
            else
                return null;
        }

        public async Task<int> Save()
        {
            int newUserID = -1;
            if (this.Mode == enMode.AddNew)
            {
                
                newUserID = await clsUserData.AddNewUser(this.usDTO);
            }
            else if (this.Mode == enMode.Update)
            {
                
               newUserID = await clsUserData.UpdateUser(this.usDTO);
            }
            return newUserID;

          
        }
        
        
        public static async Task<bool> IsUsernameExists(string username)
        { 
            return await clsUserData.IsUsernameExists(username);
        }
    }
}