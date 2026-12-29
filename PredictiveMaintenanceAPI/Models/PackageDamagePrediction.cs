namespace PredictiveMaintenanceAPI.Models
{
    public class PackageDamagePrediction
    {
        public bool IsDamaged { get; set; }

        public float Confidence { get; set; }

        public List<PackageDetection> Detections { get; set; } = new();
    }

    public class PackageDetection
    {
        public string ClassName { get; set; } = string.Empty;

        public float Confidence { get; set; }

        public float X { get; set; }

        public float Y { get; set; }

        public float Width { get; set; }

        public float Height { get; set; }
    }
}