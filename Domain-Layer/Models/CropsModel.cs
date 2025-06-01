using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain_Layer.Models
{
    public class CropsModel
    {

        public int Id { get; set; }
        public string FMTITEMNO { get; set; }
        public string ItemNo { get; set; }
        public string StockUnit { get; set; }
        public string Title { get; set; }
        public int Status { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int CropTypeClassificationId { get; set; }
        public int OrganicStatus { get; set; }
        public int FixedWeightStatus { get; set; }
        public float FixedWeightValue { get; set; }
    }

    public class MeasurementUnitsModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Status { get; set; }
    }

    public class CropClassificationTypeModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
