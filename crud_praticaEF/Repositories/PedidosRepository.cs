using crud_praticaEF.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using crud_praticaEF.Models;

namespace crud_praticaEF.Repositories
{
    public class PedidosRepository
    {
        private readonly AppDbContext _context;
        public PedidosRepository(AppDbContext context)
        {
            _context = context;
        }

        public void CadastrarPedido(Pedido pedido)
        {
            _context.Add(pedido);
            _context.SaveChanges();
        }


        public List<Pedido> pedidos()
        {
            return _context.Pedidos.ToList(); 
        }

    }
}
