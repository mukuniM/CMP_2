using Domain_Layer.Models.Base;
using System.Collections.Generic;

namespace Domain_Layer.Models
{
  public class ApprovalGroupMasterModel : BaseModel
  {
    public string Code { get; set; }
    public string Description { get; set; }
    public List<ApprovalGroupItemModel> ApprovalGroupItems { get; set; }

  }
}