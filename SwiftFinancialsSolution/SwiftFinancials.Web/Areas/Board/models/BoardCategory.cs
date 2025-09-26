namespace SwiftFinancials.Web.Areas.BoardPayroll.Models
{
    public class BoardCategory
    {
        public string CategoryCode { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }   // "Earning" or "Deduction"
        public string GlAccount { get; set; }
        public bool IsTaxable { get; set; }
    }
}
