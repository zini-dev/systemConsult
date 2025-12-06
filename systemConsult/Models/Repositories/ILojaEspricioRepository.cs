using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using systemConsult.Context.LojaEspricio.Domain;

namespace systemConsult.Models.Repositories
{
    public interface ILojaEspricioRepository
    {

        List<tblClientes> GetAllClients();

    }
}
