using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Models
{
    public class LogsModel
    {
        public int LogID { get; set; }               // Corresponds to [LogID]
        public DateTime LogDateTime { get; set; }     // Corresponds to [LogDateTime]
        public string Source { get; set; }            // Corresponds to [Source]
        public string Reference { get; set; }         // Corresponds to [Reference]
        public string Action { get; set; }            // Corresponds to [Action]
        public string Description { get; set; }       // Corresponds to [Description]
        public string CreatedBy { get; set; }         // Corresponds to [CreatedBy]
    }
}
