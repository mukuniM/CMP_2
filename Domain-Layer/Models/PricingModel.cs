using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Models
{
    public class PricingModel
    {
        public int Id { get; set; } = 0;
        public string ReferenceNo { get; set; }
        public DateTime EntryDate { get; set; } = DateTime.Now;
        public string Province { get; set; }
        public string ProvinceCode { get; set; }
        public int ProvinceId { get; set; }
        public string District { get; set; }
        public string DistrictCode { get; set; }
        public int DistrictId { get; set; }
        public string Fsc { get; set; }
        public string FscCode { get; set; }
        public int FscId { get; set; }
        public string Chiefdom { get; set; }
        public string ChiefdomCode { get; set; }
        public int ChiefdomId { get; set; }
        public string Coordinates { get; set; }
        public string BulkingPoint { get; set; }
        public string BulkingPointCode { get; set; }
        public int BulkingPointId { get; set; }
        public string ItemNo { get; set; }
        public string ItemDesc { get; set; }
        public int ItemId { get; set; }
        public float ItemCurrentPrice { get; set; }
        public float ItemNewPrice { get; set; }
        public int Synced { get; set; } = 1;
        public int ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public int DeletedBy { get; set; }
        public DateTime? DeletedOn { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int Status { get; set; } = 0;
    }

}
