using crud_praticaEF.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using crud_praticaEF.Models;
using System.Security.Cryptography.X509Certificates;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;


namespace crud_praticaEF.Repositories
{
    public class ClienteRepository
    {
        private readonly AppDbContext _context;


        public ClienteRepository(AppDbContext context)
        {
            _context = context; 
        }

        public void  BuscarclienteporId(int id)
        
        {
           
          var clientes = _context.Clientes.FirstOrDefault(x => x.ID == id);

            if (clientes == null)
            {
                Console.WriteLine("Cliente Não encontrado");
            }
            else
            {
                Console.WriteLine($"{clientes.ID} , {clientes.Nome}");

            }



        }

        public void CadastrarCliente(Cliente cliente)
        {
            _context.Add(cliente);

            _context.SaveChanges();

        }


        public void ListarClientes()
        {
            var clientes = _context.Clientes.ToList();

            foreach (var cliente in clientes) 
            {

                Console.WriteLine($"{cliente.ID}, {cliente.Nome}");
                
            }
        }

     

        public bool DeletarCliente(int id)
        {

            Cliente? cliente = _context.Clientes.FirstOrDefault(c => c.ID == id);

            if (cliente == null)
            {
                Console.WriteLine("Nenhum cliente encontrado");
                return false; 
            }
            else
            {

                _context.Clientes.Remove(cliente);
                _context.SaveChanges();
           
            }
            return true;

           






        }



   

        public bool AtualizarCliente(int id , string novonome) 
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
