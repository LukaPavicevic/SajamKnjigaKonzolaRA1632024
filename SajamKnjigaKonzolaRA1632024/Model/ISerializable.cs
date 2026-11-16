using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SajamKnjigaKonzolaRA1632024.Model
{
    internal class ISerializable
    {
        string[] ToCSV();
        void FromCSV(string[] values);
    }
}
