using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Models
{
    public class DashboardStatsModel
    {
        public int TransactionsCount { get; set; }
        public int FarmerCount { get; set; }
        public float TotalBags { get; set; }
        public float TotalCost { get; set; }
        public float Revenue { get; set; }
        public int CooperativeCount { get; set; }
        public int ChiefdomCount { get; set; }
        public int SubscribedCount { get; set; }
        public float MembershipFees { get; set; }
    }

    public class DashboardWeeklyStatsModel
    {
        public DateTime Date { get; set; }
        public string Crop { get; set; }
        public float TotalCost { get; set; }
    }

    public class DashboardStatsTonnageModel
    {
        public DateTime Date { get; set; }
        public string Crop { get; set; }
        public float ValuePlanned { get; set; }
        public float ValuePurchased { get; set; }
    }

    public class DashboardStatsVarianceModel
    {
        public string Item { get; set; }
        public float VarianceZMW { get; set; }
        public float VarianceKG { get; set; }
        public float BudgetZMW { get; set; }
        public float BudgetKG { get; set; }
        public float ActualZMW { get; set; }
        public float ActualKG { get; set; }
    }

    public class DashboardFarmerSalesCropModel
    {
        public string Crop { get; set; }
        public int Total { get; set; }
    }
}
