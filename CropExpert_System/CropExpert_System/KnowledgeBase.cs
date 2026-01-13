using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CropExpert_System
{
    public class DiseaseInfo
    {
        public string DiseaseName { get; set; }
        public List<string> Symptoms { get; set; }
        public string Causes { get; set; }
        public string Recommendation { get; set; }
        public string Precautions { get; set; }
        public string ImagePath { get; set; }
    }
    internal class KnowledgeBase
    {
        public static Dictionary<string, List<DiseaseInfo>> CropDiseases = new Dictionary<string, List<DiseaseInfo>>()
        {
            { "Maize", new List<DiseaseInfo>()
                {
                    new DiseaseInfo()
                    {
                        DiseaseName = "Maize Leaf Blight",
                        Symptoms = new List<string>() { "Brown spots on leaves", "Yellowing of leaf edges", "Leaf curling" },
                        Causes = "Caused by fungus Exserohilum turcicum.",
                        Recommendation = "Use resistant maize varieties; apply fungicides if necessary.",
                        Precautions = "Rotate crops; avoid excessive nitrogen fertilizer; remove infected debris.",
                        ImagePath = "Images/MaizeLeafBlight.jpg"
                    },
                    // Add other maize diseases here
                }
            },
            { "Groundnut", new List<DiseaseInfo>() { /* diseases */ } },
            { "Millet", new List<DiseaseInfo>() { /* diseases */ } },
            { "Sorghum", new List<DiseaseInfo>() { /* diseases */ } },
            { "Cowpea", new List<DiseaseInfo>() { /* diseases */ } }
        };
    
    }
}
