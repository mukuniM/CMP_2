using Domain_Layer.Models.Base;

namespace Domain_Layer.Models
{
  public class ApprovalGroupItemModel : BaseModel
  {
    public string ApprovalGroupMasterCode { get; set; }
    public int UserId { get; set; }
    public int Priority { get; set; }
    public string Region { get; set; }
    public UsersModel UserDetails { get; set; }
  }
}
