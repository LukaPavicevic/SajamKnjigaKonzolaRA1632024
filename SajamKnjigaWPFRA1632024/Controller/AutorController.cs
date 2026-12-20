using System.Collections.Generic;
using SajamKnjigaWPFRA1632024.DAO;
using SajamKnjigaWPFRA1632024.Model;
using SajamKnjigaWPFRA1632024.Observer;

namespace SajamKnjigaWPFRA1632024.Controller
{
    public class AutorController : Subject
    {
        private readonly AutorDAO _dao;

        public AutorController(AutorDAO dao) => _dao = dao;

        public List<Autor> GetAll() => _dao.GetAll();

        public void Add(Autor autor)
        {
            _dao.Add(autor);
            NotifyObservers();
        }

        public void UpdateAutor(Autor autor)
        {
            _dao.Update(autor);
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
