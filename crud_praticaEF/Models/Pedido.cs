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


        public required decimal Valor { get; set; }

        public int ClienteID { get; set; }

        public DateTime datapedido { get; set; } = DateTime.Now;

        public DateTime Dataentrega { get; set; }  
        public Cliente Cliente { get; set; } = null!;

        public ICollection<IteamPedido> iteamPedidos { get; set; } =new List<IteamPedido>();

        public Status status { get; set; } = Status.Pendente;


        public decimal CalcularTotal()
        {
            return iteamPedidos.Sum(iteam => iteam.CalcularSubTotal());
        }

    }


    public enum Status
    {
        Pendente = 0,
        Pago, 
        Cancelado
    }
}
