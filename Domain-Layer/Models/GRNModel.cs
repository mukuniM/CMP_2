using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Models
{
    public class GRNModel
    {
        public int DocId { get; set; }
        public string DocNo { get; set; }
        public DateTime EntryDate { get; set; } = DateTime.Now;
        public string LONo { get; set; }
        public string PONo { get; set; }
        public string BudgetReq { get; set; }
        public string WarehouseCode { get; set; }
        public string WarehouseName { get; set; }
        public string FromLoc { get; set; }
        public string FromLocName { get; set; }
        public string ToLoc { get; set; }
        public string ToLocName { get; set; }
        public string ItemNo { get; set; }
        public string ItemDesc { get; set; }
        public string ItemUnit { get; set; }
        public int ItemUnitWeight { get; set; } = 1;
        public float QtyReceived { get; set; } = 0;
        public int BagsReceived { get; set; } = 0;
        public float UnitPrice { get; set; } = 0;
        public string TransporterCode { get; set; }
        public string TransporterName { get; set; }
        public string Driver { get; set; }
        public string Id { get; set; }
        public string Vehicle { get; set; }
        public string Notes { get; set; }
        public float TransporterCost { get; set; } = 0;
        public float DSACost1 { get; set; } = 0;
        public string DSACost1Description { get; set; }
        public float DSACost2 { get; set; } = 0;
        public string DSACost2Description { get; set; }
        public float DSACost3 { get; set; } = 0;
        public string DSACost3Description { get; set; }
        public float DSACost4 { get; set; } = 0;
        public string DSACost4Description { get; set; }
        public float DSACost5 { get; set; } = 0;
        public string DSACost5Description { get; set; }
        public float QtyVariance { get; set; }
        public int BagsVariance { get; set; }
        public string Complete { get; set; }
        //public string Posted { get; set; }
        public string Printed { get; set; }
        public string Integrate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
        public int Source { get; set; } = 1;
        public int Synced { get; set; } = 1;
        public string Status { get; set; } = "Pending";
        public string CropQualityStatus { get; set; }
        public string LORefNo { get; set; }
    }
}
