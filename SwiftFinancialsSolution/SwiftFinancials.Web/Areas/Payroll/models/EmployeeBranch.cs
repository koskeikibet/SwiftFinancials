using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SwiftFinancials.Web.Areas.Payroll.models
{
    public class EmployeeBranch
    {
        public int Code { get; set; }
        public string BranchName { get; set; }
        public string BranchNumber { get; set; }
        public int BankCode { get; set; }
    }
}