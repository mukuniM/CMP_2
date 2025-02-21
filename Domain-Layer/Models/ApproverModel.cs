using System;

namespace Domain_Layer.Models
{
  public class ApproverModel
  {
    public string ApproverName { get; set; }
    public string EmailAddress { get; set; }
    public DateTime ApproverDate { get; set; }
    public string Comment { get; set; }
    public string Status { get; set; }
    public int RoleId { get; set; }
  }
}
