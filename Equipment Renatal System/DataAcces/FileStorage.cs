using Equipment_Renatal_System.Repositories.Interfaces;
using System.Text.Json;

namespace Equipment_Renatal_System.DataAcces
{
    public class FileStorage<T> : IStorage<T>
    {
        private readonly string _filePath;

        public FileStorage(string fileName)
        {
            _filePath = fileName;
        }

        public List<T> GetAll()
        {
            if (string.IsNullOrWhiteSpace(_filePath) ||
                !File.Exists(_filePath))
            {
                return new List<T>();
            }

            string json = File.ReadAllText(_filePath);

            return JsonSerializer.Deserialize<List<T>>(json)
                   ?? new List<T>();
        }

        public void Save(List<T> items)
        {
            string? directory = Path.GetDirectoryName(_filePath);

            if (!string.IsNullOrWhiteSpace(directory) &&
                !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json = JsonSerializer.Serialize(
                items,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(_filePath, json);
        }
    }
}
