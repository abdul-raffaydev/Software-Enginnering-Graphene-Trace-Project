using System;
using System.Collections.Generic;

namespace Software_Enginnering_Graphene_Trace_Project.Models
{
    public class Heatmap
    { public string HeatmapID { get; set; }
      public Patient PatientID { get; set; }
      public DateTime RecordDate { get; set; }
      public string Data { get; set; }
    }
}
