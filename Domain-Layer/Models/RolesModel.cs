using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain_Layer.Models
{
    public class RolesModel
    {
        public int Id { get; set; }
         
        public string Title { get; set; }
        public string PermissionsModelJson { get; set; }
        public List<PermissionsModel> PermissionsModel { get; set; }
        public string CreatedBy { get; set; }
    }
}
