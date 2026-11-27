using crud_praticaEF.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using crud_praticaEF.Models;


namespace crud_praticaEF.Repositories
{
    public class ClienteRepository
    {
        private readonly AppDbContext _context;


        public ClienteRepository(AppDbContext context)
        {
            _context = context; 
        }

        public void CadastrarCliente(Cliente cliente)
        {
            _context.Add(cliente);

            _context.SaveChanges();

        }


        public List<Cliente> ListarClientes()
        {
            return _context.Clientes.ToList();
        }


        public bool DeletarCliente(int id)
        {

            Cliente? cliente = _context.Clientes.FirstOrDefault(c => c.ID == id);

            if ( cliente == null)
            {
                Console.WriteLine("Nenhum cliente encontrado");
            }

            
                _context.Clientes.Remove(cliente);
            _context.SaveChanges();
            return true;
            








        }



        public Cliente? BuscarClienteporId(int id )
        {
            return _context.Clientes.FirstOrDefault(x => x.ID == id);
        }


        public bool AtualizarPedido(int id , string novonome) 
        {
            Cliente? cliente = _context.Clientes.FirstOrDefault(c => c.ID == id);

            if (cliente == null)
            {
                return false;
            }
            cliente.Nome = novonome;

            _context.SaveChanges();

            return true;
        
        
        }
    }


}
