using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crud_cliente_pedido.Models
{
    public  class Pedidos
    {
        public int Id { get; set; }

        public string? Nome { get; set; }

        public decimal Valor { get; set; }  

        public int ClienteId { get; set; }

    }
}
