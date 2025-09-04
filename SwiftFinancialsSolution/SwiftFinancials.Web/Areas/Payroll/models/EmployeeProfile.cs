using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SwiftFinancials.Web.Areas.Payroll.models
{
    public class EmployeeProfile
    {
        public int EmployeeNumber { get; set; }
        public string Name { get; set; }
        public string Branch { get; set; }
        public string Designation { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string JobGroup { get; set; }
        public bool Disabled { get; set; }
    }
}