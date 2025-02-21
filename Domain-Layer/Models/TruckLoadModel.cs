using System;
using System.Collections.Generic;

namespace Domain_Layer.Models
{
    public class TruckLoadModel
    {
        public int Id { get; set; }
        public string ReferenceNumber { get; set; }
        public string RequestCode { get; set; }
        public string Description { get; set; }
        public string ProvinceCode { get; set; }
        public string ProvinceName { get; set; }
        public string DistrictCode { get; set; }
        public string DistrictName { get; set; }
        public string SateliteCode { get; set; }
        public string SateliteName { get; set; }
        public string LocationCode { get; set; }
        public string LocationName { get; set; }
        public string ChiefdomCode { get; set; }
        public string ChiefdomName { get; set; }
        public string FSCCode { get; set; }
        public string FSCName { get; set; }
        public string Transporter { get; set; }
        public float QtyBudget { get; set; }
        public float QtyPurchased { get; set; }
        public float QtyLoaded { get; set; }
        public float QtyBalance { get; set; }
        public float QtyPurchasedBalance { get; set; }
        public float QtyLoadedBalance { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ModifyBy { get; set; }
        public DateTime ModifyDate { get; set; }
        public string Status { get; set; }
    }
}
