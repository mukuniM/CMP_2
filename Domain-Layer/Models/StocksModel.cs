using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Models
{
    public static class StocksModel
    {
        public class StockModel
        {
            public DateTime EntryDate { get; set; }
            public string DocNo { get; set; }
            public string Type { get; set; }
            public float Bags { get; set; }
            public float Quantity { get; set; }
            public string ItemDesc { get; set; }
            public string ItemNo { get; set; }
            public string WarehouseName { get; set; }
            public string StockUnit { get; set; }
            public string BudgetReq { get; set; }
        }

    }
}
