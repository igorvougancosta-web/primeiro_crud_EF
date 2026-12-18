using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crud_praticaEF.Models
{
    public class Cliente
    {

        public int ID { get; set; } 


        public string? Nome { get; set; }

        public string? Email { get; set; }

        public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();

    }
}
