using System;
using System.Collections.Generic;

namespace Software_Enginnering_Graphene_Trace_Project.Models
{
    public class Alert_Mechanisim
    { public string AlertID { get; set; }
      public Patient PatientID { get; set; }
      public string AlertType { get; set; }
      public DateTime AlertDate { get; set; }
      public string Description { get; set; }  
        public Heatmap HeatmapID { get; set; }  
    }
}
