using System.Collections.Generic;
using SajamKnjigaWPFRA1632024.DAO;
using SajamKnjigaWPFRA1632024.Model;
using SajamKnjigaWPFRA1632024.Observer;

namespace SajamKnjigaWPFRA1632024.Controller
{
    public class PosetilacController : Subject
    {
        private readonly PosetilacDAO _dao;

        public PosetilacController(PosetilacDAO dao)
        {
            _dao = dao;
        }

        public List<Posetilac> GetAll() => _dao.GetAll();

        public void Add(Posetilac posetilac)
        {
            _dao.Add(posetilac);
            NotifyObservers();
        }

        public void UpdatePosetilac(Posetilac posetilac)
        {
            _dao.Update(posetilac);
            NotifyObservers();
        }

        public bool Delete(int id)
        {
            var removed = _dao.Remove(id);
            if (removed == null) return false;
            NotifyObservers();
            return true;
        }
    }
}
