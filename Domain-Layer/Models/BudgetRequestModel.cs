using System;
using System.Collections.Generic;

namespace Domain_Layer.Models
{
    public class BudgetRequestModel
    {
        public int Id { get; set; }
        public string ReferenceNumber { get; set; }
        public string BudgetReq { get; set; }
        public string RequestCode { get; set; }
        public string RequestDescription { get; set; }
        public string ProvinceCode { get; set; }
        public string ProvinceName { get; set; }
        public string DistrictCode { get; set; }
        public string DistrictName { get; set; }
        public string SateliteCode { get; set; }
        public string SateliteName { get; set; }
        public string LocationCode { get; set; }
        public string LocationName { get; set; }
        public string Chiefdom { get; set; }
        public string ChiefdomCode { get; set; }
        public string ChiefdomName { get; set; }
        public string FSCCode { get; set; }
        public string FSCName { get; set; }
        public string Transporter { get; set; }
        public float QtyMoved { get; set; }
        public float QtyAvailable { get; set; }
        public float ConsumptionRate { get; set; }
        public float Fuel { get; set; }
        public float Distance { get; set; }
        public float TransportCost { get; set; }
        public float TransportCostVariant { get; set; }
        public string TransportCostComment { get; set; }
        public string CropCode { get; set; }
        public string CropName { get; set; }
        public float Kilograms { get; set; }
        public string PriceType { get; set; }
        public float UnitPrice { get; set; }
        public float CropCost { get; set; }
        public float CropCostVariant { get; set; }
        public string CropCostComment { get; set; }
        public float DSACost1 { get; set; }
        public float DSACost1Variant { get; set; }
        public string DSACost1Comment { get; set; }
        public float DSACost2 { get; set; }
        public float DSACost2Variant { get; set; }
        public string DSACost2Comment { get; set; }
        public float DSACost3 { get; set; }
        public float DSACost3Variant { get; set; }
        public string DSACost3Comment { get; set; }
        public float DSACost4 { get; set; }
        public float DSACost4Variant { get; set; }
        public string DSACost4Comment { get; set; }
        public float DSACost5 { get; set; }
        public float DSACost5Variant { get; set; }
        public string DSACost5Comment { get; set; }
        public string DSACost1Description { get; set; }
        public string DSACost2Description { get; set; }
        public string DSACost3Description { get; set; }
        public string DSACost4Description { get; set; }
        public string DSACost5Description { get; set; }
        public float LineTotal { get; set; }
        public float LineVat { get; set; }
        public string Username { get; set; }
        public int WorkFlowMasterId { get; set; }
        public int UserId { get; set; }
        public string WorkFlowStatus { get; set; }
        public int CurrentApproverGroup { get; set; }
        public List<ApproverModel> Approvers { get; set; }
        public List<BRNModel> BRNs { get; set; }
        public List<BudgetRequestReconcileModel> BRNList { get; set; }
        public string CreatedBy { get; set; }
        public string ItemNo { get; set; }
        public string ItemDescription { get; set; }
        public float BudgetPrice { get; set; }
        public float ItemUnitCost { get; set; }
        public float QuantityBags { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public string ModifyBy { get; set; }
        public DateTime ModifyOn { get; set; }
        public string Status { get; set; }
        public float BudgetTonnage { get; set; }
        public float ActualTonnage { get; set; }
        public float BudgetCropAmount { get; set; }
        public float ActualCropAmount { get; set; }
        public float VarianceZMW { get; set; }
        public float VarianceKGs { get; set; }
        public float TotalTonnagePurchased { get; set; }
        public int NumberOfTransactions { get; set; }
        public float AvgPricePerKg { get; set; }
        public float ProcurementTimelines { get; set; }
        public int PremiumPricingTransactions { get; set; }
        public float PremiumPricingTransactionsPercentage { get; set; }
        public int Cashier { get; set; }
        public string CashierName { get; set; }
        public string WarehouseCode { get; set; }
        public string WarehouseName { get; set; }
        public float QtyPurchased { get; set; }
        public float QtyLoaded { get; set; }
        public float QtyPurchasedBalance { get; set; }
        public float QtyLoadedBalance { get; set; }
        public int CashierStatus { get; set; }
        public string BudgetRequestExpenseModelJson { get; set; }
        public string BudgetRequestProcurementModelJson { get; set; }
        public List<BudgetRequestExpenseModel> BudgetRequestExpenseModel { get; set; }
        public List<BudgetRequestProcurementModel> BudgetRequestProcurementModel { get; set; }
        public string BudgetRequestTypeName { get; set; }


    }

    public class BudgetRequestCostDescriptionModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class BudgetRequestProcurementModel
    {
        public int BudgetRequestId { get; set; }
        public float UnitPrice { get; set; }
        public float QuantityProcured { get; set; }
        public float QuantityBalance { get; set; }

    }

    public class BudgetRequestAdjustmentModel
    {
        public int Id { get; set; }
        public string ReferenceNumber { get; set; }
        public int BudgetRequestId { get; set; }
        public string BudgetRequestCode { get; set; }
        public string CropName { get; set; }
        public string CropCode { get; set; }
        public float CurrentUnitPrice { get; set; }
        public float NewUnitPrice { get; set; }
        public string ProvinceCode { get; set; }
        public string ProvinceName { get; set; }
        public string DistrictCode { get; set; }
        public string DistrictName { get; set; }
        public string ChiefdomCode { get; set; }
        public string ChiefdomName { get; set; }
        public string SateliteCode { get; set; }
        public string SateliteName { get; set; }
        public string PriceType { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string Status { get; set; }
        public string BudgetRequestAdjustmentItemJson { get; set; }
        public List<BudgetRequestAdjustmentItemModel> BudgetRequestAdjustmentItemModel { get; set; }
        public List<BudgetRequestProcurementModel> BudgetRequestProcurementModel { get; set; }
    }

    public class BudgetRequestAdjustmentItemModel
    {
        public int Id { get; set; }
        public int BudgetRequestAdjustmentId { get; set; }
        public float UnitPrice { get; set; }
        public float QuantityProcured { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string Status { get; set; }
    }


    public class BudgetRequestRetirementModel
    {
        public int Id { get; set; }
        public int BudgetRequestId { get; set; }
        public int WorkFlowMasterId { get; set; }
        public string RequestCode { get; set; }
        public string ReferenceNumber { get; set; }
        public string Comment { get; set; }
        public string ChiefdomName { get; set; }
        public float TransporterCost { get; set; }
        public float Farmers { get; set; }
        public string BulkingPoint { get; set; }
        public string CashierName { get; set; }
        public string GRNNo { get; set; }
        public float GRNQty { get; set; }
        public float UnitPrice { get; set; }
        public float BudgetTotal { get; set; }
        public float RetiredTotal { get; set; }
        public float VarianceTotal { get; set; }
        public float CropCost { get; set; }
        public float TransportCost { get; set; }
        public float Quantity { get; set; }
        public DateTime CreatedOn { get; set; }
        public List<BudgetRequestExpenseModel> BudgetRequestRetirementExpenseModel { get; set; }
        public string BudgetRequestRetirementExpenseModelJson { get; set; }
        public List<BudgetRequestExpenseModel> BudgetRequestExpenseModel { get; set; }
        public string BudgetRequestExpenseModelJson { get; set; }
        public List<GRNModel> GoodsReceivedNoteModel { get; set; }
        public string GoodsReceivedNoteModelJson { get; set; }
        public List<BudgetRequestRetirementAdjustmentModel> BudgetRequestAdjustmentModel { get; set; }
        public string BudgetRequestAdjustmentModelJson { get; set; }
        public List<BudgetRequestRetirementReconciliationModel> BudgetRequestReconciliationModel { get; set; }
        public string BudgetRequestReconciliationModelJson { get; set; }
        public string CreatedBy { get; set; }
        public int UserId { get; set; }
    }

    public class BudgetRequestRetirementAdjustmentModel
    {
        public string ReferenceNumber { get; set; }
        public float CurrentUnitPrice { get; set; }
        public float NewUnitPrice { get; set; }
        public float UnitPrice { get; set; }
        public float QuantityProcured { get; set; }
    }

    public class BudgetRequestRetirementReconciliationModel
    {
        public string RequestCode { get; set; }
        public float DSACost { get; set; }
        public string DSADescription { get; set; }
    }

    public class BudgetRequestReconcileModel
    {
        public string BRNNo { get; set; } // BRN Number
        public string LONo { get; set; } // LO Number
        public string GRNNo { get; set; } // GRN Number

        // Dates
        public DateTime BRNDate { get; set; } // BRN Date
        public DateTime LODate { get; set; } // LO Date
        public DateTime GRNDate { get; set; } // GRN Date

        // Driver and Vehicle IDs
        public string LODriver { get; set; } // IDT Driver
        public string GRNDriver { get; set; } // GRN Driver
        public string LOVehicle { get; set; } // IDT Vehicle
        public string GRNVehicle { get; set; } // GRN Vehicle

        // Quantities
        public float LOQty { get; set; } // IDT Quantity
        public float GRNQty { get; set; } // GRN Quantity

        // Costs
        public float QtyVariance { get; set; } // Variance
        public float BudgetCropCost { get; set; } // Crop Cost
        public float RetiredCropCost { get; set; } // Crop Cost
        public float VarianceCropCost { get; set; } // Crop Cost
        public float BudgetTransportCost { get; set; } // Transport Cost
        public float RetiredTransportCost { get; set; } // Transport Cost
        public float VarianceTransportCost { get; set; } // Transport Cost
        public float BudgetDsaCosts { get; set; } // DSA Costs
        public float RetiredDsaCosts { get; set; } // DSA Costs
        public float VarianceDsaCosts { get; set; } // DSA Costs
        public float BudgetTotal { get; set; } // Total
        public float RetiredTotal { get; set; } // Retired Total

        // Duplicate of Variance field (could be intentional or error in the table headers)
        public float VarianceTotal { get; set; } // Duplicate Variance
    }

    public class BudgetRequestReconciliationModel
    {
        public int Id { get; set; }
        public int ReferenceId { get; set; }
        public string ReferenceNumber { get; set; }
        public string RequestCode { get; set; }
        public float BulkingBags { get; set; }
        public float BulkingQuantity { get; set; }
        public float BulkingVarianceBags { get; set; }
        public float BulkingVarianceQuantity { get; set; }
        public float LoadingBags { get; set; }
        public float LoadingQuantity { get; set; }
        public float LoadingVarianceBags { get; set; }
        public float LoadingVarianceQuantity { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public DateTime? ModifiedOn { get; set; }
        public int Status { get; set; }
        public string ExpenseModelJson { get; set; }
        public List<ExpenseModel> ExpenseModel { get; set; }
    }
}
