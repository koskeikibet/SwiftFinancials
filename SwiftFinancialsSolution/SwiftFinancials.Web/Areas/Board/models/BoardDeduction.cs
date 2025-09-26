namespace SwiftFinancials.Web.Areas.BoardPayroll.Models
{
    public class BoardDeduction
    {
        public int DeductionId { get; set; }
        public string EmployeeNo { get; set; }
        public string ProjectCode { get; set; }
        public string CategoryCode { get; set; }
        public decimal Amount { get; set; }

        // Optional: joined values
        public string EmployeeName { get; set; }
        public string ProjectName { get; set; }
        public string CategoryDescription { get; set; }
    }
}
