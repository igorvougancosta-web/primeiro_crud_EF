using crud_praticaEF.Data;
using crud_praticaEF.Repositories;


using var context = new AppDbContext();

var ClienteRepository = new ClienteRepository(context);

ClienteRepository.BuscarclienteporId(1);

ClienteRepository.ListarClientes();






