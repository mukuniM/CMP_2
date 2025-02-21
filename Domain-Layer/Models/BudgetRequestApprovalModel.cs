using Domain_Layer.Models.Base;

namespace Domain_Layer.Models
{
  public class BudgetRequestApprovalModel : BaseModel
  {
    public int UserId { get; set; }
    public int WorkFlowMasterId { get; set; }
    public string WorkFlowStatus { get; set; }
    public int WorkFlowItemId { get; set; }
    public int BudgetRequestId { get; set; }
    public int ApprovalGroupId { get; set; }
    public string ApproverName { get; set; }
    public string Reason { get; set; }
    public int NextStepSuccess { get; set; }
    public int NextStepFailure { get; set; }
    public int CurrentStep { get; set; }
  }
}