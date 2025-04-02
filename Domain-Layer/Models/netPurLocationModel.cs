using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Models
{
    public class netPurLocationModel
    {
        public int Id { get; set; }
        public string LOCATION { get; set; }
        public string NAME { get; set; }
        public string TYPE { get; set; }
        public string PROVINCE { get; set; }
        public string DISTRICT { get; set; }
        public string SATELITE { get; set; }
        public string FSC { get; set; }
        public string CHIEFDOM { get; set; }
        public string BULKINGPOINT { get; set; }
        public string COORDINATES { get; set; }
        public string DISTANCE { get; set; }
        public string BANKCODE { get; set; }
        // public string LSTBCLNO { get; set; }
        // public string LSTTRNSRQNO { get; set; }
        // public string LSTLONUMBER { get; set; }
        //  public string LSTTRNNO { get; set; }
        //  public string LSTGRNNO { get; set; }
        public string GITLOC { get; set; }
        //  public string LSTTRPRECNO { get; set; }
        public int LOCATIONGROUP { get; set; }
        public string LOCATIONGROUPNAME { get; set; }
        public string PRICINGNAME { get; set; }
    }

    public class RegionModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
    }
}
