using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crud_praticaEF.Models
{
    public class Pedido
    {
        public int Id { get; set; }   

        public string? Nome { get; set;  }


        public decimal Valor { get; set; }

        public int ClienteID { get; set; }

        public Cliente Cliente { get; set; } = null!; 

    }
}
