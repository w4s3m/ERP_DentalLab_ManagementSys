using System;
using System.Data;
using System.Threading.Tasks;
using DataTier;

namespace BusinessTier
{
    public class clsClinic
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public ClinicDTO DTO { get; set; }

        public int ClinicID => DTO.ClinicID;
        public string ClinicName { get => DTO.ClinicName; set => DTO.ClinicName = value; }
        public string DoctorName { get => DTO.DoctorName; set => DTO.DoctorName = value; }
        public string PhoneNumber { get => DTO.PhoneNumber; set => DTO.PhoneNumber = value; }
        public string Address { get => DTO.Address; set => DTO.Address = value; }
        public bool IsActive { get => DTO.IsActive; set => DTO.IsActive = value; }
        public DateTime CreatedAt => DTO.CreatedAt;
        public string ImagePath { get => DTO.ImagePath; set => DTO.ImagePath = value; }
        public int CurrencyID { get => DTO.CurrencyID; set => DTO.CurrencyID = value; }

        public clsClinic()
        {
            DTO = new ClinicDTO(-1, "", "", "", null, true, DateTime.Now, null, 1);
            Mode = enMode.AddNew;
        }

        private clsClinic(ClinicDTO dto)
        {
            DTO = dto;
            Mode = enMode.Update;
        }

        public static async Task<DataTable> GetAllClinicsNameAsync()
        {
            return await clsClinicData.GetAllClinicsName ();
        }

        public static async Task<clsClinic> FindAsync(int clinicID)
        {
            ClinicDTO dto = await clsClinicData.GetClinicByIDAsync(clinicID);

            if (dto == null)
                return null;
            else
                return new clsClinic(dto);
        }

        public static async Task<DataTable> GetAllClinicsAsync()
        {
            return await clsClinicData.GetAllClinicsAsync();
        }

        private async Task<bool> _AddNewClinicAsync()
        {
            DTO.ClinicID = await clsClinicData.AddNewClinicAsync(this.DTO);
            return (DTO.ClinicID != -1);
        }

        private async Task<bool> _UpdateClinicAsync()
        {
            return await clsClinicData.UpdateClinicAsync(this.DTO);
        }

        public async Task<bool> SaveAsync()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (await _AddNewClinicAsync())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return await _UpdateClinicAsync();
            }

            return false;
        }

        public static async Task<bool> DeleteClinicAsync(int clinicID)
        {
            return await clsClinicData.DeleteClinicAsync(clinicID);
        }
    }
}