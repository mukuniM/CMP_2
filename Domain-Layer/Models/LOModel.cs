using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Models
{
    public class LOModel
    {
        public int DocId { get; set; }
        public string DocNo { get; set; }
        public string EntryDate { get; set; }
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
        public float QtyLoaded { get; set; } = 0;
        public int BagsLoaded { get; set; } = 0;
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
        public string Created { get; set; } = "N";
        public string GRNCreated { get; set; } = "N";
        public string GRNNo { get; set; }
        public string Complete { get; set; } = "N";
        public string Draft { get; set; } = "N";
        public string Printed { get; set; }
        public string Integrate { get; set; } = "N";
        public int Synced { get; set; } = 1;
        public int Source { get; set; } = 1;
        public string PaidBy { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public DateTime DeletedOn { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
        public string Status { get; set; } = "Pending";
        public string GRNRefNo { get; set; }
        public string LORefNo { get; set; }
        public GRNModel GRN { get; set; }
        public List<LOExpenseModel> ExpenseModel { get; set; }
        public string ExpenseModelJson { get; set; }
    }

    public class LOExpenseModel
    {
        public int Id { get; set; }
        public int ReferenceId { get; set; }
        public string DSADescription { get; set; }
        public float DSACost { get; set; }
        public int Status { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }
    }
}
