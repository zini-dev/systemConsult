using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Web;
using systemConsult.Context.LojaEspricio.Domain;

namespace systemConsult.Context.LojaEspricio
{
    public class LojaEspricioContext : DbContext
    {
        public LojaEspricioContext()
            : base(ConfigurationManager.ConnectionStrings["LojaEspricioContext"].ConnectionString)
        {
            Database.SetInitializer<LojaEspricioContext>(null);

            Database.CommandTimeout = 120;
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;

            Database.Log = s => System.Diagnostics.Debug.WriteLine(s);
        }

        public DbSet<tblClientes> tblClientes { get; set; }
    }
}