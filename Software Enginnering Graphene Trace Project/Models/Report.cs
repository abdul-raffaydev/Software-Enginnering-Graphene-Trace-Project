

namespace Software_Enginnering_Graphene_Trace_Project.Models
{
    public class Report
    {public string ReportID { get; set; }
      public Patient PatientID { get; set; }
      public Clinical ClinicalID { get; set; }
      public DateTime ReportDate { get; set; }
      public string Findings { get; set; }
      public string Recommendations { get; set; }
    }
}
