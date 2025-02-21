using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain_Layer.Models
{
    public class CooperativeModel
    {
        public int Id { get; set; }
        public string RefNo { get; set; }
        public string Description { get; set; }
        public string ProvinceCode { get; set; }
        public string ProvinceName { get; set; }
        public string DistrictCode { get; set; }
        public string DistrictName { get; set; }
        public string FscCode { get; set; }
        public string FscName { get; set; }
        public string ChiefdomCode { get; set; }
        public string ChiefdomName { get; set; }
        public float Distance { get; set; }
        public float MembershipFee { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedDate { get; set; }
        public string ModifyBy { get; set; }
        public string ModifyDate { get; set; }
        public int Status { get; set; }
    }
}
