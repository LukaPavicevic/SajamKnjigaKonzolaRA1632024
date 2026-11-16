using System.Collections.Generic;
using System.Linq;
using SajamKnjigaKonzolaRA1632024.Model;
using SajamKnjigaKonzolaRA1632024.Serialization;

namespace SajamKnjigaKonzolaRA1632024.DAO
{
    public class IzdavacDAO
    {
        private readonly List<Izdavac> _izdavaci;
        private readonly Storage<Izdavac> _storage;

        public IzdavacDAO()
        {
            _storage = new Storage<Izdavac>("izdavaci.csv");
            _izdavaci = _storage.Load();
        }

        private int GenerateId()
        {
            if (_izdavaci.Count == 0) return 1;
            return _izdavaci.Max(i => i.Id) + 1;
        }

        public Izdavac Add(Izdavac izdavac)
        {
            izdavac.Id = GenerateId();
            _izdavaci.Add(izdavac);
            _storage.Save(_izdavaci);
            return izdavac;
        }

        public Izdavac? Update(Izdavac izdavac)
        {
            Izdavac? stari = GetById(izdavac.Id);
            if (stari == null) return null;

            stari.Sifra = izdavac.Sifra;
            stari.Naziv = izdavac.Naziv;
            stari.SefIzdavacaId = izdavac.SefIzdavacaId;

            _storage.Save(_izdavaci);
            return stari;
        }

        public Izdavac? Remove(int id)
        {
            Izdavac? izdavac = GetById(id);
            if (izdavac == null) return null;

            _izdavaci.Remove(izdavac);
            _storage.Save(_izdavaci);
            return izdavac;
        }

        public Izdavac? GetById(int id)
        {
            return _izdavaci.Find(i => i.Id == id);
        }

        public List<Izdavac> GetAll()
        {
            return _izdavaci;
        }
    }
}