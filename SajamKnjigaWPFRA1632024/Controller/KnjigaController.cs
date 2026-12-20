using System.Collections.Generic;
using SajamKnjigaWPFRA1632024.DAO;
using SajamKnjigaWPFRA1632024.Model;
using SajamKnjigaWPFRA1632024.Observer;

namespace SajamKnjigaWPFRA1632024.Controller
{
    public class KnjigaController : Subject
    {
        private readonly KnjigaDAO _dao;

        public KnjigaController(KnjigaDAO dao) => _dao = dao;

        public List<Knjiga> GetAll() => _dao.GetAll();

        public void Add(Knjiga knjiga)
        {
            _dao.Add(knjiga);
            NotifyObservers();
        }

        public void UpdateKnjiga(Knjiga knjiga)
        {
            _dao.Update(knjiga);
            NotifyObservers();
        }

        public bool Delete(int id)
        {
            if (_dao.Remove(id) == null) return false;
            NotifyObservers();
            return true;
        }
    }
}
