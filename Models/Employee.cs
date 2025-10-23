using System;
using System.Collections.Generic;

namespace Admin_KHP.Models
{
    public class Employee
    {
        public string FullName { get; set; } = string.Empty;
        public string HrID { get; set; } = string.Empty;
        public string WorkdayID { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string BaseLocation { get; set; } = string.Empty;
        public string OfficeName { get; set; } = string.Empty;
        public string NoCluster { get; set; } = string.Empty;
        public DateTime JoiningDate { get; set; }
        public DateTime GratuityEntitleDate { get; set; }
        public string Religion { get; set; } = string.Empty;
        public string DateOfRegignation { get; set; } = string.Empty;
        public DateTime? LastWorkingDate { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string ReasonForSepration { get; set; } = string.Empty;
        public string ServiceYear { get; set; } = string.Empty;
        public int NoticePayDeduct { get; set; }
        public int AnnualLeaveBalance { get; set; }
        public decimal GrossSalary { get; set; }
        public decimal BasicSalary { get; set; }
        public List<SalaryDetail> SalaryDetails { get; set; } = new List<SalaryDetail>();
        public List<GratuityCalculation> GratuityCalculation { get; set; } = new List<GratuityCalculation>();
    }

    public class SalaryDetail
    {
        public string? GfEndYear { get; set; }
        public decimal Balance { get; set; }
    }

    public class GratuityCalculation
    {
        public string LetterIndex { get; set; } = string.Empty;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal Balance { get; set; }
        public decimal YearGfDuration { get; set; }
        public decimal Amount { get; set; }
    }
}