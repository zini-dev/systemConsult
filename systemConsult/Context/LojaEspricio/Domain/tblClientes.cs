using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace systemConsult.Context.LojaEspricio.Domain
{
    [Table("tbl_Clientes")]
    public class tblClientes
    {
        [Key]
        [Column ("id")]
        public int idClient { get; set; }

        [Column("nome")]
        public string nameClient { get; set; }

        [Column ("email")]
        public string emailClient { get; set; }

    }
}