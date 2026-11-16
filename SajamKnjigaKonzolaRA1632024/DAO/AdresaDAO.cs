using System.Collections.Generic;
using System.Linq;
using SajamKnjigaKonzolaRA1632024.Model;
using SajamKnjigaKonzolaRA1632024.Serialization;

namespace SajamKnjigaKonzolaRA1632024.DAO
{
    public class AdresaDAO
    {
        private readonly List<Adresa> _adrese;
        private readonly Storage<Adresa> _storage;

        public AdresaDAO()
        {
            _storage = new Storage<Adresa>("adrese.csv");
            _adrese = _storage.Load();
        }

        private int GenerateId()
        {
            if (_adrese.Count == 0) return 1;
            return _adrese.Max(a => a.Id) + 1;
        }

        public Adresa Add(Adresa adresa)
        {
            adresa.Id = GenerateId();
            _adrese.Add(adresa);
            _storage.Save(_adrese);
            return adresa;
        }

        public Adresa? Update(Adresa adresa)
        {
            Adresa? stari = GetById(adresa.Id);
            if (stari == null) return null;

            stari.Ulica = adresa.Ulica;
            stari.Broj = adresa.Broj;
            stari.Grad = adresa.Grad;
            stari.Drzava = adresa.Drzava;

            _storage.Save(_adrese);
            return stari;
        }

        public Adresa? Remove(int id)
        {
            Adresa? adresa = GetById(id);
            if (adresa == null) return null;

            _adrese.Remove(adresa);
            _storage.Save(_adrese);
            return adresa;
        }

        public Adresa? GetById(int id)
        {
            return _adrese.Find(a => a.Id == id);
        }

        public List<Adresa> GetAll()
        {
            return _adrese;
        }
    }
}