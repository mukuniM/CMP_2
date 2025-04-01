using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Models
{
    public class ExpenseModel
    {
        public int Id { get; set; }
        public int ReferenceId { get; set; }
        public float DSACost { get; set; }
        public string DSADescription { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public string Status { get; set; }
    }

    public class BudgetRequestExpenseModel
    {
        public int Id { get; set; }
        public int BudgetRequestId { get; set; }
        public float DSACost { get; set; }
        public string DSADescription { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public string Status { get; set; }
    }
}
