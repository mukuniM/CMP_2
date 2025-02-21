using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain_Layer.Models
{
    public class MembershipModel
    {
        public int Id { get; set; }
        public string RefNo { get; set; } // Reference Number
        public DateTime EntryDate { get; set; } // Entry Date
        public string Description { get; set; } // Description
        public string ProvinceCode { get; set; } // Province Code
        public string ProvinceName { get; set; } // Province Name
        public string DistrictCode { get; set; } // District Code
        public string DistrictName { get; set; } // District Name
        public string FscCode { get; set; } // Farmer Service Centre Code
        public string FscName { get; set; } // Farmer Service Centre Name
        public string ChiefdomCode { get; set; } // Chiefdom Code
        public string ChiefdomName { get; set; } // Chiefdom Name
        public string FarmerName { get; set; } // Farmer Name
        public string FarmerId { get; set; } // Farmer ID
        public string FarmerPhone { get; set; } // Farmer Phone Number
        public string CooperativeName { get; set; } // Cooperative Name
        public float Amount { get; set; } // Amount
        public float Debit { get; set; } // Debit Amount
        public float Credit { get; set; } // Credit Amount
        public string CreatedBy { get; set; } // Created By
        public DateTime CreatedOn { get; set; } // Created On
        public string ModifiedBy { get; set; } // Modified By
        public DateTime ModifiedOn { get; set; } // Modified On
        public string Status { get; set; } // Status
        public string Complete { get; set; } // Completion Status
    }
}
