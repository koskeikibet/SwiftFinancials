using System;

namespace SwiftFinancials.Web.Areas.BoardPayroll.Models
{
    public class BoardPAYESetup
    {
        public int PayeId { get; set; }
        public int Percentage { get; set; }
        public DateTime EffectiveDate { get; set; }
    }
}
