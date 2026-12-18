using crud_praticaEF.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using crud_praticaEF.Models;
using Microsoft.EntityFrameworkCore;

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

            _context.Pedidos.Add(pedido);
            _context.SaveChanges();
        }


        public async Task<List<Pedido>> Pedidos()
        {
           var pedidos = await _context.Pedidos
                .AsNoTracking()
                .Include(p => p.iteamPedidos)
                .ThenInclude(item=> item.Produto)
                .ToListAsync();
            
            return pedidos;
                
        }

        public async Task <Pedido?> ObterPedidopoId(int id)
        {
            Pedido? pedidos = await  _context.Pedidos.FirstOrDefaultAsync(x => x.Id == id);
            return  pedidos;
        }



    }
}
