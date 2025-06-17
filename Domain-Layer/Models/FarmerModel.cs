using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Xml.Schema;

namespace Domain_Layer.Models
{
    public class FarmerModel
    {
        public FarmerModel()
        {
            this.ModifiedBy = string.Empty;
            this.ModifiedOn = string.Empty;
            this.SerialNumber = string.Empty;
            this.VerifiedString = string.Empty;
        }

        public int Id { get; set; }
        public string Names { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UniqueId { get; set; }
        public string NRCNumber { get; set; }
        public string Province { get; set; }
        public string District { get; set; }
        public string Chiefdom { get; set; }
        public bool Verified { get; set; }
        public string VerifiedString { get; set; } = null;
        public string PhoneNumber { get; set; }
        public string Gender { get; set; }
        public string DOB { get; set; }
        public string SerialNumber { get; set; }
        public string CooperativeGroup { get; set; }
        public int CooperativeGroupId { get; set; } = 0;
        public string ProducerGroup { get; set; } = "Comaco";
        public string Village { get; set; }
        public string MembershipStatus { get; set; }
        public string MembershipFrom { get; set; }
        public string MembershipTo { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int Validated { get; set; }
        public string ValidatedBy { get; set; }
        public string ValidatedOn { get; set; } = DateTime.Now.ToString();
        public int Synced { get; set; } = 1;
        public int OrganicStatus { get; set; } = 0;
        public string FarmerType { get; set; }
        public List<OrganicCropInput> OrganicCrops { get; set; } = new List<OrganicCropInput>();
        public string FarmerCropTypeJson { get; set; }
        public List<FarmerCropType> FarmerCropTypeModel { get; set; } = new List<FarmerCropType>();
    }

    public class OrganicCropInput
    {
        public int CropId { get; set; }
        public double FixedWeight { get; set; }
    }

    public class FarmerCropType
    {
        public int Id { get; set; }
        public string FarmerUniqueId { get; set; }
        public int CropId { get; set; }
        public float FixedWeightValue { get; set; }
        public int FixedWeightStatus { get; set; }
    }

    public class FarmerDistribution
    {
        public string Gender { get; set; }
        public string AgeRange { get; set; }
        public int AgeRangeCount { get; set; }
        public string Province { get; set; }
        public string Group { get; set; }
        public int ProvinceCount { get; set; }
        public int Count { get; set; }
        public float TotalTransactionAmount { get; set; }
        public float AverageTransactionValue { get; set; }
        public int UniqueUserCount { get; set; }
        public float TransactionPercentage { get; set; }
    }

    public class FarmerIndicator
    {
        public string ReferenceNumber { get; set; }
        public string ChiefdomCode { get; set; }
        public string ChiefdomName { get; set; }
        public int NumberOfFarmersSelling { get; set; }
        public string CropCode { get; set; }
        public string CropName { get; set; }
        public float ActualTonnage { get; set; }
        public int NumberOfTransactions { get; set; }
        public float AvgPricePerKg { get; set; }
        public int PremiumReceiptCount { get; set; }
        public int ProcurementTimelines { get; set; }
        public int MaleFarmersSelling { get; set; }
        public int FemaleFarmersSelling { get; set; }
        public int ComacoFarmersSelling { get; set; }
        public int NonComacoFarmersSelling { get; set; }
    }

}
