using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Models.v2
{
    public class DashboardDataDto
    {
        public List<BulkingData> BulkingData { get; set; }
        public List<BulkingReceiptData> BulkingReceiptData { get; set; }
        public List<MonthlyTonnage> MonthlyReceived { get; set; }
        public List<MonthlyTonnage> MonthlyPurchased { get; set; }
        public List<VarianceAnalysis> VarianceAnalysis { get; set; }
        public List<DistrictSummary> DistrictSummary { get; set; }
        public KpiSummary Summary { get; set; }
        public List<MonthlyBudgetVsActual> MonthlyBudgetVsActual { get; set; }
        public List<CropDistribution> CropDistribution { get; set; }
        public List<LocationBreakdown> DistrictBreakdown { get; set; }
        public List<LocationBreakdown> ProvinceBreakdown { get; set; }
        public List<LocationBreakdown> ChiefdomBreakdown { get; set; }
        public List<QualityTrend> QualityTrends { get; set; }
        public List<AveragePricingTrend> AveragePricingTrends { get; set; }
        public List<RegionalCostData> RegionalCostData { get; set; }
        public List<RegionalSavingData> RegionalSavingData { get; set; }
        
        // Cooperative Performance Data
        public List<CooperativeCropPurchaseSummary> CooperativeCropPurchaseSummary { get; set; }
        public List<CashiersPerCooperative> CashiersPerCooperative { get; set; }
        public TotalCooperativesParticipating TotalCooperativesParticipating { get; set; }
        public List<CooperativePerformanceRanking> CooperativePerformanceRanking { get; set; }
        public List<CooperativeQualityAssessment> CooperativeQualityAssessment { get; set; }
        public List<CooperativeDashboard> CooperativeDashboard { get; set; }
        
        // Corrected Budget Summary
        public BudgetSummaryCorrected BudgetSummaryCorrected { get; set; }
    }

    public class DashboardSummaryModel
    {
        public KpiSummary KpiSummary { get; set; }
        public List<MonthlyBudgetVsActual> MonthlyBudgetVsActual { get; set; }
        public List<CropDistribution> CropDistribution { get; set; }
        public List<MonthlyTonnage> MonthlyReceivedTonnage { get; set; }
        public List<MonthlyTonnage> MonthlyPurchasedTonnage { get; set; }
        public List<LocationBreakdown> DistrictBreakdown { get; set; }
        public List<LocationBreakdown> ProvinceBreakdown { get; set; }
        public List<LocationBreakdown> ChiefdomBreakdown { get; set; }
        public List<QualityTrend> QualityTrends { get; set; }
        public List<WorkflowStatus> WorkflowStatuses { get; set; }
    }

    public class WorkflowStatus
    {
        public string Status { get; set; }
        public int Count { get; set; }
    }

    public class QualityTrend
    {
        public string Month { get; set; }
        public float OrganicPassRate { get; set; }
        public float NormalPassRate { get; set; }
        public float OrganicPercent { get; set; }
        public float NormalPercent { get; set; }
    }

    public class LocationBreakdown
    {
        public string Location { get; set; }
        public int Count { get; set; } // Districts / Provinces / Chiefdoms
        public float TonnageReceived { get; set; }
        public float TonnagePurchased { get; set; }
        public int Farmers { get; set; }
        public float Budget { get; set; }
        public float Efficiency { get; set; }
    }

    public class MonthlyTonnage
    {
        public string Month { get; set; }
        public Dictionary<string, float> CropTonnage { get; set; } = new Dictionary<string, float>();
    }

    public class CropDistribution
    {
        public string Crop { get; set; }
        public float TonnageReceived { get; set; }
        public float TonnageBudgeted { get; set; }
        public float TonnagePurchased { get; set; }
        public float PercentageReceived { get; set; }
        public float PercentagePurchased { get; set; }
    }

    public class MonthlyBudgetVsActual
    {
        public string Month { get; set; }
        public float Budget { get; set; }
        public float Actual { get; set; }
        public float Variance { get; set; }
        public float Efficiency { get; set; }
    }

    public class AveragePricingTrend
    {
        public string Month { get; set; }
        public float AvgActualReceivedPricePerKg { get; set; }
        public float AvgActualPurchasedPricePerKg { get; set; }
        public float AvgBudgetReceivedPricePerKg { get; set; }
        public float AvgBudgetPurchasedPricePerKg { get; set; }
    }

    public class RegionalCostData
    {
        public string Region { get; set; }
        public float TotalSpent { get; set; }
        public float TransportCost { get; set; }
        public float CropCost { get; set; }
        public float ExpenseCost { get; set; }
        public float TransportPercentage { get; set; }
        public float CropPercentage { get; set; }
        public float ExpensePercentage { get; set; }
        public float Efficiency { get; set; }
    }


    public class KpiSummary
    {
        public int TotalBudgetRequests { get; set; }
        public int TotalFarmers { get; set; }
        public float QualityPassRate { get; set; }
        public float TotalVariance { get; set; }
        public float TotalTonnage { get; set; }
        public float TotalTonnageReceived { get; set; }
        public float TotalTonnageLoaded { get; set; }
        public float TotalTonnagePurchased { get; set; }
        public float TotalBudgetAmount { get; set; }
        public float ActualSpent { get; set; }
        public float AvgActualReceivedPricePerKg { get; set; }
        public float AvgActualPurchasedPricePerKg { get; set; }
        public float AvgBudgetReceivedPricePerKg { get; set; }
        public float AvgBudgetPurchasedPricePerKg { get; set; }
        public int PendingRetirement { get; set; }
        public int CompletedTransactions { get; set; }
    }

    public class BulkingData
    {
        public string BudgetReq { get; set; }
        public string District { get; set; }
        public string BulkingPoint { get; set; }
        public string ItemNo { get; set; }
        public string ItemDescription { get; set; }
        public float TotalBulkingWeight { get; set; }
        public int TotalBulkingBags { get; set; }
        public float TotalQtyLoaded { get; set; }
        public float TotalQtyBudget { get; set; }
        public int TotalBagsLoaded { get; set; }
        public float TotalQtyReceived { get; set; }
        public int TotalBagsReceived { get; set; }
        public float WeightVariance { get; set; }
        public int BagVariance { get; set; }
        public float WeightReceivedVariance { get; set; }
        public int BagReceivedVariance { get; set; }
    }


    public class BulkingReceiptData
    {
        public string District { get; set; }
        public string RequestCode { get; set; }
        public string ItemNo { get; set; }
        public string ItemDescription { get; set; }
        public float ItemUnitCost { get; set; }
        public float Weight { get; set; }
        public int Bags { get; set; }
        public float Total { get; set; }
        public string Cashier { get; set; }
        public string Status { get; set; }
    }

    public class VarianceAnalysis
    {
        public string Category { get; set; }
        public float BulkingWeight { get; set; }
        public float LoadedWeight { get; set; }
        public float BudgetWeight { get; set; }
        public float ReceivedWeight { get; set; }
        public float LoadingVariance { get; set; }
        public float ReceivingVariance { get; set; }
    }

    public class DistrictSummary
    {
        public string District { get; set; }
        public float TotalWeight { get; set; }
        public int TotalBags { get; set; }
        public float TotalValue { get; set; }
        public float AverageUnitCost { get; set; }
        public int ItemCount { get; set; }
    }

    public class RegionalSavingData
    {
        public string Region { get; set; }

        public float BudgetedTotal { get; set; }
        public float ActualTotal { get; set; }
        public float TotalSavings { get; set; }

        public float TransportBudget { get; set; }
        public float TransportActual { get; set; }
        public float TransportSavings { get; set; }

        public float CropBudget { get; set; }
        public float CropActual { get; set; }
        public float CropSavings { get; set; }

        public float ExpenseBudget { get; set; }
        public float ExpenseActual { get; set; }
        public float ExpenseSavings { get; set; }

        public float SavingsPercentage { get; set; }
        public float Efficiency { get; set; }

        public string PerformanceRating { get; set; }
        public string Trend { get; set; }
    }

    // Farmer Insights Models
    public class FarmerPerformance
    {
        public string UniqueId { get; set; }
        public string Names { get; set; }
        public string Gender { get; set; }
        public string District { get; set; }
        public string Province { get; set; }
        public string CooperativeGroup { get; set; }
        public int TransactionCount { get; set; }
        public float TotalTonnageSold { get; set; }
        public float TotalValueSold { get; set; }
        public float AvgTonnagePerTransaction { get; set; }
        public float AvgValuePerTransaction { get; set; }
        public int CropsSold { get; set; }
        public DateTime LastTransactionDate { get; set; }
        public DateTime FirstTransactionDate { get; set; }
        public int ActiveDays { get; set; }
        public float TonnagePerDay { get; set; }
        public float ValuePerDay { get; set; }
    }

    public class FarmerEngagement
    {
        public string UniqueId { get; set; }
        public string Names { get; set; }
        public string District { get; set; }
        public string Province { get; set; }
        public string CooperativeGroup { get; set; }
        public int ActiveMonths { get; set; }
        public float AvgMonthlyTransactions { get; set; }
        public float AvgMonthlyTonnage { get; set; }
        public float AvgMonthlyValue { get; set; }
        public float TransactionConsistency { get; set; }
        public float TonnageConsistency { get; set; }
        public float ValueConsistency { get; set; }
        public string ConsistencyRating { get; set; }
    }

    public class FarmerQuality
    {
        public string UniqueId { get; set; }
        public string Names { get; set; }
        public string District { get; set; }
        public string Province { get; set; }
        public string CooperativeGroup { get; set; }
        public int TotalTransactions { get; set; }
        public int QualityPassCount { get; set; }
        public int QualityFailCount { get; set; }
        public float QualityPassRate { get; set; }
        public float TotalTonnageReceived { get; set; }
        public float TotalTonnageSold { get; set; }
        public float DeliveryEfficiency { get; set; }
        public string QualityRating { get; set; }
    }

    public class LocationProductivity
    {
        public string District { get; set; }
        public string Province { get; set; }
        public int TotalFarmers { get; set; }
        public int TotalTransactions { get; set; }
        public float TotalTonnage { get; set; }
        public float TotalValue { get; set; }
        public float AvgTonnagePerTransaction { get; set; }
        public float AvgValuePerTransaction { get; set; }
        public int UniqueCrops { get; set; }
        public int CooperativeGroups { get; set; }
        public float TonnagePerFarmer { get; set; }
        public float ValuePerFarmer { get; set; }
        public float TransactionsPerFarmer { get; set; }
    }

    public class FarmerCropSpecialization
    {
        public string UniqueId { get; set; }
        public string Names { get; set; }
        public string District { get; set; }
        public string Province { get; set; }
        public string CropName { get; set; }
        public int CropTransactionCount { get; set; }
        public float CropTonnage { get; set; }
        public float CropValue { get; set; }
        public float AvgTonnagePerTransaction { get; set; }
        public float AvgValuePerTransaction { get; set; }
        public int CropRank { get; set; }
        public int CropDiversity { get; set; }
        public float TotalTonnage { get; set; }
        public float TotalValue { get; set; }
        public float SpecializationRatio { get; set; }
        public string FarmerType { get; set; }
    }

    public class CooperativePerformance
    {
        public string FarmerType { get; set; }
        public string GroupName { get; set; }
        public string District { get; set; }
        public string Province { get; set; }
        public int MemberCount { get; set; }
        public int TotalTransactions { get; set; }
        public float TotalTonnage { get; set; }
        public float TotalValue { get; set; }
        public float AvgTonnagePerTransaction { get; set; }
        public float AvgValuePerTransaction { get; set; }
        public int UniqueCrops { get; set; }
        public float AvgQualityPassRate { get; set; }
        public float TonnagePerMember { get; set; }
        public float ValuePerMember { get; set; }
    }

    public class FarmerRiskAssessment
    {
        public string UniqueId { get; set; }
        public string Names { get; set; }
        public string District { get; set; }
        public string Province { get; set; }
        public string CooperativeGroup { get; set; }
        public int TotalTransactions { get; set; }
        public float TotalTonnage { get; set; }
        public float TotalValue { get; set; }
        public float AvgTransactionValue { get; set; }
        public float MaxTransactionValue { get; set; }
        public float MinTransactionValue { get; set; }
        public float TransactionValueVariability { get; set; }
        public int ActiveMonths { get; set; }
        public int ActiveDays { get; set; }
        public string ActivityStatus { get; set; }
        public float QualityPassRate { get; set; }
        public string ValueStability { get; set; }
        public string RiskLevel { get; set; }
    }

    public class FarmerGrowthTrends
    {
        public string Month { get; set; }
        public string District { get; set; }
        public string Province { get; set; }
        public int TotalFarmers { get; set; }
        public int NewFarmers { get; set; }
        public int ReturningFarmers { get; set; }
        public float TotalTonnage { get; set; }
        public float TotalValue { get; set; }
        public float NewFarmerPercentage { get; set; }
        public float ReturningFarmerPercentage { get; set; }
        public int ActiveLast3Months { get; set; }
        public int ActiveLast6Months { get; set; }
        public int ActiveLast12Months { get; set; }
        public float RetentionRate3Months { get; set; }
        public float RetentionRate6Months { get; set; }
        public float RetentionRate12Months { get; set; }
    }

    public class FarmerValueChain
    {
        public string UniqueId { get; set; }
        public string Names { get; set; }
        public string District { get; set; }
        public string Province { get; set; }
        public string CooperativeGroup { get; set; }
        public int TotalTransactions { get; set; }
        public float TotalPurchasedTonnage { get; set; }
        public float TotalPurchasedValue { get; set; }
        public float TotalLoadedTonnage { get; set; }
        public float TotalReceivedTonnage { get; set; }
        public float AvgDeliveryEfficiency { get; set; }
        public float QualityPassRate { get; set; }
        public float AvgDaysInChain { get; set; }
        public int CropsInvolved { get; set; }
        public float QualityPassedTonnage { get; set; }
        public float QualityFailedTonnage { get; set; }
    }

    public class BudgetSummaryCorrected
    {
        public string TotalLabel { get; set; }
        public float BudgetedWeight { get; set; }
        public float PurchasedWeight { get; set; }
        public float BudgetVarianceWeight { get; set; }
        public float ReceivedWeight { get; set; }
        public float GRNVarianceWeight { get; set; }
        public float BudgetedCropAmount { get; set; }
        public float CropCost { get; set; }
        public float BudgetedTotal { get; set; }
        public float Total { get; set; }
        public float TotalSpent { get; set; }
        public float TotalSavings { get; set; }
        public float BudgetVarianceTotal { get; set; }
        public float BudgetedBags { get; set; }
        public float PurchasedBags { get; set; }
        public float BudgetVarianceBags { get; set; }
        public float ReceivedBags { get; set; }
        public float GRNVarianceBags { get; set; }
        public float BudgetedTransport { get; set; }
        public float TransportCost { get; set; }
        public float TransportPercentage { get; set; }
        public float CropPercentage { get; set; }
        public float ExpensePercentage { get; set; }
        public float Efficiency { get; set; }
        public float TransportSavings { get; set; }
        public float BudgetedExpenses { get; set; }
        public float ExpenseCost { get; set; }
        public float ExpenseSavings { get; set; }
    }

    // Cooperative Performance Models
    
    public class CooperativeCropPurchaseSummary
    {
        public string CooperativeName { get; set; }
        public string ProvinceName { get; set; }
        public string DistrictName { get; set; }
        public string FscName { get; set; }
        public string FarmerUniqueId { get; set; }
        public string FarmerName { get; set; }
        public int Transactions { get; set; }
        public float TotalFarmerTonnage { get; set; }
        public float TotalFarmerValue { get; set; }
        public float AvgTonnagePerTransaction { get; set; }
        public float AvgValuePerTransaction { get; set; }
        public int GoodQuality { get; set; }
        public int BadQuality { get; set; }
        public int NeutralQuality { get; set; }
    }

    public class CashiersPerCooperative
    {
        public string CooperativeName { get; set; }
        public string ProvinceName { get; set; }
        public string DistrictName { get; set; }
        public string FscName { get; set; }
        public int TotalCashiers { get; set; }
        public int TotalFarmers { get; set; }
        public int FarmersPerCashier { get; set; }
        public float TotalTonnage { get; set; }
        public float TonnagePerCashier { get; set; }
    }

    public class TotalCooperativesParticipating
    {
        public int TotalCooperatives { get; set; }
        public int ProvincesCovered { get; set; }
        public int DistrictsCovered { get; set; }
        public int FSCsCovered { get; set; }
        public int TotalFarmersParticipating { get; set; }
        public float TotalTonnagePurchased { get; set; }
        public float TotalValuePaid { get; set; }
    }

    public class CooperativePerformanceRanking
    {
        public string CooperativeName { get; set; }
        public string ProvinceName { get; set; }
        public string DistrictName { get; set; }
        public string FscName { get; set; }
        public int TotalFarmers { get; set; }
        public float TotalTonnage { get; set; }
        public float TotalValue { get; set; }
        public int TotalTransactions { get; set; }
        public string UniqueId { get; set; }
        public string Names { get; set; }
        public int TransactionCount { get; set; }
        public float FarmerTonnage { get; set; }
        public float FarmerValue { get; set; }
        public float AvgTonnagePerFarmer { get; set; }
    }

    public class CooperativeQualityAssessment
    {
        public string CooperativeName { get; set; }
        public string ProvinceName { get; set; }
        public string DistrictName { get; set; }
        public string FscName { get; set; }
        public int TotalTransactions { get; set; }
        public int QualityPassed { get; set; }
        public int QualityFailed { get; set; }
        public float QualityPassRate { get; set; }
        public float QualityPassedTonnage { get; set; }
        public float QualityFailedTonnage { get; set; }
        public float AvgQualityPassedTonnage { get; set; }
        public float AvgQualityFailedTonnage { get; set; }
        public int QualityCheckers { get; set; }
        public int UniqueCrops { get; set; }
    }

    public class CooperativeDashboard
    {
        public string CooperativeName { get; set; }
        public string ProvinceName { get; set; }
        public string DistrictName { get; set; }
        public string FscName { get; set; }
        public int TotalFarmers { get; set; }
        public float TotalTonnage { get; set; }
        public float TotalValue { get; set; }
        public int TotalTransactions { get; set; }
        public int TotalCashiers { get; set; }
        public int UniqueCrops { get; set; }
        public int QualityPassed { get; set; }
        public int QualityChecked { get; set; }
        public float QualityPassRate { get; set; }
        public float AverageTonnagePerFarmer { get; set; }
        public float AverageTonnagePerCashier { get; set; }
        public float AverageValuePerFarmer { get; set; }
        public float AverageValuePerTonnage { get; set; }
        public string OverallRating { get; set; }
    }

}
