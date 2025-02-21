using System;
using System.Collections.Generic;

namespace Domain_Layer.Models
{
  public class ApprovalBudgetRequestModel
  {
    public BudgetRequestModel budgetRequest { get; set; }
    public ApproverModel approver { get; set; }
  }
}
