using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crud_praticaEF.Models
{
    public class IteamPedido
    {
        public int Id { get; set; }

        public int PedidoId { get; set; }
        public Pedido Pedido { get; set; } = null!;

        public int ProdutoId { get; set;} 

        public Produtos Produto { get; set; } = null!;

        public int Quatidade { get; set; } 
        
        public decimal precoUnitario { get; set; }

        public decimal CalcularSubTotal()
        {
            return Quatidade * precoUnitario;
        }

      
    }
}
