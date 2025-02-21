using System;

namespace Domain_Layer.Models.Base
{
  public class BaseModel
  {
    public int Id { get; set; }
    public bool Status { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string ModifiedBy { get; set; }
    public DateTime ModifiedOn { get; set; }
  }
}
