using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Models
{
    public class BRNModel
    {
        public int Id { get; set; }
        public string DocNo { get; set; }
        public string BudgetReq { get; set; }
        public DateTime EntryDate { get; set; } = DateTime.Now;
        public string FarmerId { get; set; }
        public string FarmerName { get; set; }
        public string FarmerPhone { get; set; }
        public string Province { get; set; }
        public string District { get; set; }
        public string Chiefdom { get; set; }
        public string ProvinceCode { get; set; }
        public string DistrictCode { get; set; }
        public string ChiefdomCode { get; set; }
        public string Satelite { get; set; }
        public string Coordinates { get; set; }
        public string BulkingPoint { get; set; }
        public string ItemNo { get; set; }
        public string ItemDescription { get; set; }
        public string ItemUnit { get; set; }
        public float QuantityBags { get; set; }
        public float QuantityWeight { get; set; }
        public float ItemUnitCost { get; set; }
        public float DSACost1 { get; set; }
        public string DSACost1Description { get; set; }
        public float DSACost2 { get; set; }
        public string DSACost2Description { get; set; }
        public float DSACost3 { get; set; }
        public string DSACost3Description { get; set; }
        public float DSACost4 { get; set; }
        public string DSACost4Description { get; set; }
        public float DSACost5 { get; set; }
        public string DSACost5Description { get; set; }
        public float Total { get; set; }
        public int Posted { get; set; } = 0;
        public int Synced { get; set; } = 1;
        public int Validated { get; set; } = 0;
        public string ValidatedBy { get; set; }
        public string ValidatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public DateTime DeletedOn { get; set; }
        public string Status { get; set; } = "Pending";
        public LOModel LoadingOrder { get; set; }
        public List<BRNExpenseModel> ExpenseModel { get; set; }
        public string ExpenseModelJson { get; set; }
    }

    public class BRNExpenseModel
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

    public class ProcurementIndicator
    {
        public string BudgetReq { get; set; }
        public string ChiefdomCode { get; set; }
        public string Chiefdom { get; set; }
        public string CreatedBy { get; set; }
        public string ItemNo { get; set; }
        public string ItemDescription { get; set; }
        public int NumberOfTransactions { get; set; }
        public float BudgetTonnage { get; set; }
        public float ActualTonnage { get; set; }
        public float BudgetCropAmount { get; set; }
        public float ActualCropAmount { get; set; }
        public float AvgPricePerKg { get; set; }
        public int ProcurementTimelines { get; set; }
        public int PremiumReceiptCount { get; set; }
    }

}
