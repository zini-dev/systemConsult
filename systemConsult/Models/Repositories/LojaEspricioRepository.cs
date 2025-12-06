using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using systemConsult.Context.LojaEspricio;
using systemConsult.Context.LojaEspricio.Domain;

namespace systemConsult.Models.Repositories
{
    public class LojaEspricioRepository : ILojaEspricioRepository
    {

        private LojaEspricioContext _context;

        public List<tblClientes> GetAllClients()
        {
            _context = new LojaEspricioContext();
            return _context.tblClientes.ToList();
        }
    }
}