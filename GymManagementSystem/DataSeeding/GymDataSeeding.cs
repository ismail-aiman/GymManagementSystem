using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using System.Text.Json;

namespace GymManagementSystem.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext, string seedPath, CancellationToken ct = default) 
        {
            try
            {
                if (!dbContext.Plans.Any())
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.json", seedPath);

                    dbContext.Plans.AddRange(plans);
                    await dbContext.SaveChangesAsync(ct);
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
        }

        private static IEnumerable<T> LoadDataFromJsonFile<T>(string fileName,string folderPath) 
        {
            var filePath = Path.Combine(folderPath, fileName);

            if (!File.Exists(filePath)) 
            {
                throw new FileNotFoundException($"File not found: {filePath}");
            }
            var jsonData = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData, options) ?? [];
        }
    }
}
