using Domain_Layer.Models.Base;

namespace Domain_Layer.Models
{
  public class WorkFlowItemModel : BaseModel
  {
    public string Code { get; set; }
    public string Description { get; set; }
    public string ApprovalText { get; set; } 
    public string RejectedText { get; set; }
    public string WorkFlowMasterCode { get; set; }
    public string ApprovalGroupMasterCode { get; set; }
    public ApprovalGroupMasterModel ApprovalGroupMaster { get; set; }
    public int NextStepSuccess { get; set; }
    public int NextStepFailure { get; set; }
    public int CurrentStep { get; set; }
  }
}
