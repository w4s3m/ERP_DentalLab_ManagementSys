using DataTier;
using System.Data;
using System.Threading.Tasks;

namespace BusinessTier
{
    public class clsCasses
    {
        public CaseDTO dto
        {
            get {
                return new CaseDTO(this.CaseID, this.ClinicID, this.PatientID,  this.Notes, this.Price, this.CurrencyID,
                               this.StatusID, this.CreatedAt,  this.UserID, this.isPaid);
                }
        }


        public int CaseID { get; set; }
        public int ClinicID { get; set; }
        public int PatientID{ get; set; }
        public string Notes { get; set; }
        public decimal Price { get; set; }
        public int CurrencyID { get; set; }
        public int StatusID { get; set; }
        public DateTime CreatedAt { get; set; }
        public int UserID { get; set; }
        public bool isPaid { get; set; }

        public static async Task<bool> SaveCaseTeeth(int caseID, List<ToothSelectionDTO> selectedTeeth)
        {
            if (selectedTeeth == null || selectedTeeth.Count == 0)
                return false;

            bool allSaved = true;

            foreach (var tooth in selectedTeeth)
            {
                bool isSaved = await DentalCaseData.AddCaseTooth(caseID, tooth.ToothNumber, tooth.MaterialID);
                if (!isSaved)
                {
                    allSaved = false;
                }
            }

            return allSaved;
        }
        public static async Task<DataTable> GetTodayCasesAsync()
        {
            return await DentalCaseData.GetTodayCasesAsync();
        }
        public static async Task<DataTable> GetPatientReviewsAsync(int caseID)
        {
            return await DentalCaseData.GetPatientReviewsAsync(caseID);
        }
        public static async Task<DataTable> GetCaseDetailsAsync(int caseID)
        {
            return await DentalCaseData.GetCaseDetailsByCaseIDAsync(caseID);
        }
        public static async Task<DataTable> GetCaseTeethAsync(int caseID)
        {
            return await DentalCaseData.GetCaseTeethByCaseID(caseID);
        }
        public static async Task<bool> UpdateCaseStatus(int caseID, int statusID)
        {
            return await DentalCaseData.UpdateCaseStatusAsync(caseID, statusID);
        }   
        public static async Task<bool> DeleteCaseByID(int CaseID)
        {
            return await DentalCaseData.DeleteCaseByID(CaseID);
        }   
        public static async Task<int> GetOrCreatePatientID(string fullName, int ClinicID)
        {
            return await DentalCaseData.GetOrCreatePatientID(fullName, ClinicID);
        }
        public async Task<int> AddNewDentalCaseAsync()
        {
            return await DentalCaseData.AddNewDentalCaseAsync(this.dto);
        }
        public static async Task<DataTable> GetClinicCases(int clinicID)
        {
            return await DentalCaseData.GetCasesByClinicIDAsync(clinicID);
        }
        public static async Task<DataTable> GetClinicTotals(int clinicID, bool paid)
        {
            return await DentalCaseData.GetClinicTotalsAsync(clinicID, paid);
        }

        public static async Task<bool> UpdatePaymentStatus(int caseID, bool isPaid)
        {
            return await DentalCaseData.UpdatePaymentStatusAsync(caseID, isPaid);
        }

        public static async Task<DataTable> GetAllMaterials()
        {
            return await DentalCaseData.GetAllMaterials();
        }

        
        public static async Task<DataTable> GetAllCaseStatus()
        {
            return await DentalCaseData.GetAllCaseStatus();
        }
        public static async Task<int?> GetCaseIDByClinicAndPatientAsync(int clinicID, string patientName)
        {
            return await DentalCaseData.GetCaseIDByClinicAndPatientAsync(clinicID, patientName);
        }

        //public async Task <int> AddCaseReviwes()
        //{
        //    return await DentalCaseData.AddNewCaseReviewAsync(this.ReviewDTO);
        //}
        //public static async Task<DataTable> GetCaseReviews(int caseID)
        //{
        //    return await DentalCaseData.GetCaseReviewsByCaseIDAsync(caseID);
        //}
        //public CaseReviewDTO ReviewDTO
        //{
        //    get
        //    {
        //        return new CaseReviewDTO(this.CaseID, this.Notes, this.Price, this.CurrencyID, this.MaterialID, this.StatusID, DateTime.Now, this.UserID,this.isPaid);
        //    }
        //}

    }
}