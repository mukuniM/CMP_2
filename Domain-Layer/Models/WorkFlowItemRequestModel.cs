using Domain_Layer.Models.Base;

namespace Domain_Layer.Models
{
  public class WorkFlowItemRequestModel : BaseModel
  {
    public WorkFlowItemModel WorkFlowItem { get; set; }
    public string WorkFlowMasterCode { get; set; }
  }
}
