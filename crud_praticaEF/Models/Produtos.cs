using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crud_praticaEF.Models
{
    public  class Produtos
    {

        public int Id { get; set; }

        public required string Nome { get; set; }

        public decimal? Valor { get; set; } 

        public ICollection<IteamPedido> iteamPedidos { get; set; } = new List<IteamPedido>();


    }
}
