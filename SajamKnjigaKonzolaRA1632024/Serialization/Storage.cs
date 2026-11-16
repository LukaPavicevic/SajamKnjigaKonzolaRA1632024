using System.Collections.Generic;
using System.IO;
using SajamKnjigaKonzolaRA1632024.Model;

namespace SajamKnjigaKonzolaRA1632024.Serialization
{
    public class Storage<T> where T : ISerializable, new()
    {
        private readonly string _filePath;
        private readonly Serializer<T> _serializer = new Serializer<T>();

        public Storage(string fileName)
        {
            // Pravi folder Data i koristi Path.DirectorySeparatorChar po specifikaciji
            string folder = "Data";
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            _filePath = $"{folder}{Path.DirectorySeparatorChar}{fileName}";
        }

        public List<T> Load()
        {
            if (!File.Exists(_filePath))
            {
                File.Create(_filePath).Close();
                return new List<T>();
            }
            IEnumerable<string> lines = File.ReadLines(_filePath);
            return _serializer.FromCSV(lines);
        }

        public void Save(List<T> objects)
        {
            string serialized = _serializer.ToCSV(objects);
            File.WriteAllText(_filePath, serialized);
        }
    }
}