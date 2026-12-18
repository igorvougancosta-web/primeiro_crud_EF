using crud_praticaEF.Data;
using crud_praticaEF.Repositories;
using crud_praticaEF.Models;



using var context = new AppDbContext();

var ClienteRepository = new ClienteRepository(context);

var pedidoRepository = new PedidosRepository(context);


await ClienteRepository.ListarClientesAsync();

