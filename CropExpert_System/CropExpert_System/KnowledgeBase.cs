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
        public static Dictionary<string, List<DiseaseInfo>> CropDiseases = new Dictionary<string, List<DiseaseInfo>>(StringComparer.OrdinalIgnoreCase)
        {
            { "Maize", new List<DiseaseInfo>()
                {
                    new DiseaseInfo()
                    {
                        DiseaseName = "Maize Leaf Blight",
                        Symptoms = new List<string>() { "Brown spots on leaves", "Yellowing of leaf edges", "Leaf curling" },
                        Causes = "Caused by fungus Exserohilum turcicum.",
                        Recommendation = "Use resistant varieties; apply recommended fungicides.",
                        Precautions = "Rotate crops; remove infected debris; avoid dense planting.",
                        ImagePath = "MaizeLeafBlight.jpg"
                    },
                    new DiseaseInfo()
                    {
                        DiseaseName = "Maize Rust",
                        Symptoms = new List<string>() { "Orange pustules on leaves", "Premature leaf death", "Reduced vigor" },
                        Causes = "Puccinia spp. fungal infection.",
                        Recommendation = "Plant rust-resistant hybrids; apply fungicide if severe.",
                        Precautions = "Monitor fields; control volunteer maize; practice crop rotation.",
                        ImagePath = "MaizeRust.jpg"
                    },
                    new DiseaseInfo()
                    {
                        DiseaseName = "Common Smut",
                        Symptoms = new List<string>() { "Swollen galls on ears and tassels", "Tumor-like growths" },
                        Causes = "Ustilago maydis fungal pathogen.",
                        Recommendation = "Remove galls; avoid mechanical injury; use resistant varieties.",
                        Precautions = "Sanitation and crop rotation; avoid excessive N fertilization.",
                        ImagePath = "MaizeSmut.jpg"
                    }
                }
            },
            { "Groundnut", new List<DiseaseInfo>()
                {
                    new DiseaseInfo()
                    {
                        DiseaseName = "Early Leaf Spot",
                        Symptoms = new List<string>() { "Small brown spots with yellow halo", "Defoliation", "Dark lesions on leaves" },
                        Causes = "Fungal pathogen Cercospora arachidicola.",
                        Recommendation = "Use fungicide schedule; rotate crops; plant tolerant varieties.",
                        Precautions = "Timely fungicide application; remove infected residues.",
                        ImagePath = "GroundnutEarlyLeafSpot.jpg"
                    },
                    new DiseaseInfo()
                    {
                        DiseaseName = "Late Leaf Spot",
                        Symptoms = new List<string>() { "Dark brown/black spots", "Leaf drop", "Reduced pod yield" },
                        Causes = "Phaeoisariopsis personata fungus.",
                        Recommendation = "Apply fungicides; use resistant cultivars where available.",
                        Precautions = "Avoid dense planting; manage residues; crop rotation.",
                        ImagePath = "GroundnutLateLeafSpot.jpg"
                    },
                    new DiseaseInfo()
                    {
                        DiseaseName = "Aflatoxin (Aspergillus)",
                        Symptoms = new List<string>() { "Discolored or shriveled kernels", "Poor germination", "Mold on pods" },
                        Causes = "Aspergillus flavus infection under drought/stress.",
                        Recommendation = "Harvest timely; dry and store properly; use biological control where available.",
                        Precautions = "Avoid drought stress; proper post-harvest drying and storage.",
                        ImagePath = "GroundnutAflatoxin.jpg"
                    }
                }
            },
            { "Millet", new List<DiseaseInfo>()
                {
                    new DiseaseInfo()
                    {
                        DiseaseName = "Millet Blast",
                        Symptoms = new List<string>() { "Lesions on leaves and nodes", "White/gray spots", "Panicle discoloration" },
                        Causes = "Pyricularia spp. fungus.",
                        Recommendation = "Use tolerant varieties; apply fungicides when necessary.",
                        Precautions = "Rotate crops; avoid high humidity conditions.",
                        ImagePath = "MilletBlast.jpg"
                    },
                    new DiseaseInfo()
                    {
                        DiseaseName = "Downy Mildew",
                        Symptoms = new List<string>() { "White downy growth underside of leaves", "Stunted growth", "Yellow streaks" },
                        Causes = "Peronosclerospora or Sclerospora species.",
                        Recommendation = "Use clean seed; resistant varieties; seed treatment.",
                        Precautions = "Control volunteer plants; avoid excessively wet conditions.",
                        ImagePath = "MilletDownyMildew.jpg"
                    }
                }
            },
            { "Sorghum", new List<DiseaseInfo>()
                {
                    new DiseaseInfo()
                    {
                        DiseaseName = "Anthracnose",
                        Symptoms = new List<string>() { "Dark lesions on leaves", "Stem rot", "Grain discoloration" },
                        Causes = "Colletotrichum sublineolum fungus.",
                        Recommendation = "Use resistant hybrids; apply fungicides in severe outbreaks.",
                        Precautions = "Rotate crops; remove infected residue.",
                        ImagePath = "SorghumAnthracnose.jpg"
                    },
                    new DiseaseInfo()
                    {
                        DiseaseName = "Sorghum Head Smut",
                        Symptoms = new List<string>() { "Black powdery spores in heads", "Distorted panicles" },
                        Causes = "Tolyposporium/Head smut fungi.",
                        Recommendation = "Use certified clean seed; seed treatments where recommended.",
                        Precautions = "Sanitation and crop rotation.",
                        ImagePath = "SorghumHeadSmut.jpg"
                    }
                }
            },
            { "Cowpea", new List<DiseaseInfo>()
                {
                    new DiseaseInfo()
                    {
                        DiseaseName = "Cowpea Aphid-borne Mosaic Virus (CABMV)",
                        Symptoms = new List<string>() { "Mosaic mottling", "Leaf distortion", "Stunted plants" },
                        Causes = "Aphid-transmitted virus.",
                        Recommendation = "Use virus-free seed; control aphids; remove infected plants.",
                        Precautions = "Rogue infected plants; manage vector populations.",
                        ImagePath = "CowpeaCABMV.jpg"
                    },
                    new DiseaseInfo()
                    {
                        DiseaseName = "Cowpea Rust",
                        Symptoms = new List<string>() { "Reddish-brown pustules on leaves", "Defoliation", "Reduced yield" },
                        Causes = "Uromyces spp. fungus.",
                        Recommendation = "Use resistant varieties; fungicide application if necessary.",
                        Precautions = "Avoid overcrowding; remove infected debris.",
                        ImagePath = "CowpeaRust.jpg"
                    }
                }
            }
        };
    }
}
