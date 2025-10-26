using System;   
using System.Collections.Generic;   

namespace Software_Enginnering_Graphene_Trace_Project.Models
{
    public class Labroatory_Technician
    {
        public string LabTech_ID { get; set; }  
        public string FirstName { get; set; }   
        public string LastName { get; set; }    
        public Patient patientID { get; set; }  

        public Clinical Clinical_Id { get; set; }  
    }
}
