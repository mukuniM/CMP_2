using System;

namespace Domain_Layer.Models
{
    public class BudgetRequestTypeModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public string Status { get; set; }
    }
}
