using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain_Layer.Models
{
    public class DevicesModel
    {

        public int Id { get; set; }
        public string Title { get; set; }
        public string DeviceId { get; set; }
        public string Prefix { get; set; }
        public string LastPrcnNumber { get; set; }
        public int LastBrnNumber { get; set; }
        public int LastLoNumber { get; set; }
        public string Location { get; set; }
        public string Province { get; set; }
        public string District { get; set; }
        public string SerialNumber { get; set; }
        public int DeviceStatusId { get; set; }
        public int DeviceSupervisorId { get; set; }

        public int DeviceBearerId { get; set; }
        public DateTime LastSync { get; set; }
        public DateTime DateCreated { get; set; }
        public string SateliteId { get; set; }

        public UsersModel DeviceBearerData { get; set; }
        public UsersModel DeviceSuperevisorData { get; set; }
        public netPurLocationModel netPurLocationModel { get; set; }
        public DeviceStatusModel DeviceStatusData { get; set; }
    }

    public class DeviceSettingsModel
    {
        public int Id { get; set; }                // Corresponds to [Id]
        public string Title { get; set; }          // Corresponds to [Title]
        public int Active { get; set; }           // Corresponds to [Active]
        public string CreatedBy { get; set; }      // Corresponds to [CreatedBy]
        public DateTime CreatedOn { get; set; }    // Corresponds to [CreatedOn]
        public string ModifiedBy { get; set; }     // Corresponds to [ModifiedBy]
        public DateTime? ModifiedOn { get; set; }  // Corresponds to [ModifiedOn] (nullable)
        public int Status { get; set; }            // Corresponds to [Status]
    }
}
