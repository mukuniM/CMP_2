using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Models
{
    public class TransporterModel
    {
        public int Id { get; set; }
        public int Region { get; set; }
        public string TransporterType { get; set; }
        public string TransporterID { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Transporter { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string StateOrProvince { get; set; }
        public string Country { get; set; }
        public string PhoneNumber { get; set; }
        public string Notes { get; set; }
        public string Email { get; set; }
        public string FromLoc { get; set; }
        public string ToLoc { get; set; }
        public string FromLocName { get; set; }
        public string ToLocName { get; set; }
        public string Consumption { get; set; }
        public float Distance { get; set; }
        public float Rate { get; set; }
        public float Tonnage { get; set; }
        public float TaxValue { get; set; }
        public string VehicleNumber { get; set; }
        public string CreatedBy { get; set; }
        public string Status { get; set; } = "Pending";
        public string ModifyBy { get; set; }
        public string ModifyDate { get; set; }
        public string ProvinceCode { get; set; }
        public string ProvinceName { get; set; }
        public string DistrictCode { get; set; }
        public string DistrictName { get; set; }
    }
}
