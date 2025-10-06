//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;

//namespace SwiftFinancials.Web.Areas.Payroll.models
//{
//    public class SalaryCycle
//    {
//        public int Id { get; set; }
//        public string Name { get; set; }
//        public DateTime StartDate { get; set; }
//        public DateTime EndDate { get; set; }
//        public bool IsProcessed { get; set; }
//    }
//}
using System;

namespace SwiftFinancials.Web.Areas.Payroll.models
{
    public class SalaryCycle
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsProcessed { get; set; }

        // Read-only property for display
        public string Status => IsProcessed ? "Processed" : "Pending";
    }
}
