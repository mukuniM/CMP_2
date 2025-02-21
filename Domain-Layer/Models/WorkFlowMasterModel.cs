using Domain_Layer.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain_Layer.Models
{
  public class WorkFlowMasterModel : BaseModel
  {
    public string Code { get; set; }
    public string Description { get; set; }
    public List<WorkFlowItemModel> WorkFlowItems { get; set; }
  }
}
