using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SajamKnjigaKonzolaRA1632024.Model;

namespace SajamKnjigaKonzolaRA1632024.Serialization
{
    public class Serializer<T> where T : ISerializable, new()
    {
        private const char Delimiter = '|'; // Koristimo '|' da zarezi u adresi/tekstu ne prave problem

        public string ToCSV(List<T> objects)
        {
            return string.Join(Environment.NewLine, objects.Select(o => string.Join(Delimiter, o.ToCSV())));
        }

        public List<T> FromCSV(IEnumerable<string> lines)
        {
            List<T> objects = new List<T>();
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] csvValues = line.Split(Delimiter);
                T obj = new T();
                obj.FromCSV(csvValues);
                objects.Add(obj);
            }
            return objects;
        }
    }
}