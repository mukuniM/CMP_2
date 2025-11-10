using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Models
{
    public class TransactionStatsModel
    {
        public int TransactionsCount { get; set; }
        public int ApprovedTransactions { get; set; }
        public int PendingTransactions { get; set; }
        public float Revenue { get; set; }
        public int BagsCount { get; set; }
        public float WeightCount { get; set; }
        public float ReceivedValue { get; set; }
        public float LoadedValue { get; set; }
        public float VarianceValue { get; set; }
        public float ValueCount { get; set; }
        public int PendingCount { get; set; }
        public int CompletedCount { get; set; }
        public int FarmersSelling { get; set; }
        public int MembershipStatus { get; set; }
        public int ActiveMembershipStatus { get; set; }
        public float AvgCropQuantity { get; set; }

    }
}
