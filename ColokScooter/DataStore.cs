using System.Text.Json;

namespace ColokScooter
{
    public static class DataStore
    {
        private const string FileName = "rentalpoints.json";

        public static List<RentalPoint> Load()
        {
            if (!File.Exists(FileName)) return new List<RentalPoint>();
            var json = File.ReadAllText(FileName);
            return JsonSerializer.Deserialize<List<RentalPoint>>(json) ?? new List<RentalPoint>();
        }

        public static void Save(List<RentalPoint> points)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(points, options);
            File.WriteAllText(FileName, json);
        }
    }
}
