using crud_praticaEF.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using crud_praticaEF.Models;
using System.Security.Cryptography.X509Certificates;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;
using System.ComponentModel;


namespace crud_praticaEF.Repositories
{
    public class ClienteRepository
    {
        private readonly AppDbContext _context;


        public ClienteRepository(AppDbContext context)
        {
            _context = context; 
        }

        public async Task<Cliente?> BuscarclienteporId(int id)
        
        {
           
           Cliente? cliente = await _context.Clientes.FirstOrDefaultAsync(x => x.ID == id);

            if (cliente == null)
            {
                Console.WriteLine("Cliente Não encontrado");
            }
            else
            {
                Console.WriteLine($"{cliente.ID} , {cliente.Nome}");

            }
            return cliente; 


        }

        public async Task CadastrarCliente(Cliente cliente)
        {
            await _context.AddAsync(cliente);

            await _context.SaveChangesAsync();

        }

        public async Task TestarChangeTrackerAsync()
        {
            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.ID == 1);

            Console.WriteLine(_context.Entry(cliente!).State);

            cliente!.Nome = "Carlos";

            Console.WriteLine(_context.Entry(cliente).State);
        }

       


        public async Task ListarClientesAsync()
        {
            var clientes = await _context.Clientes
                .AsNoTracking()
                .Include(p => p.Pedidos)
                .ToListAsync();

            foreach (var cliente in clientes) 
            {

                Console.WriteLine($"{cliente.ID}, {cliente.Nome}");

                foreach (var pedidos in cliente.Pedidos)
                {
                    Console.WriteLine($"Pedios - Id : {pedidos.Id}, Nome : {pedidos.Nome}, Valor ; {pedidos.Valor} ");
                }

                
                
            }

         
        }

     

        public async  Task<bool> DeletarCliente(int id)
        {

            Cliente? cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.ID == id);

            if (cliente == null)
            {
                Console.WriteLine("Nenhum cliente encontrado");
                return false; 
            }
            else
            {

               _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
           
            }
            return true;

           






        }



   

        public async Task<bool> AtualizarCliente(int id , string novonome) 
        {
            Cliente? cliente = await  _context.Clientes.FirstAsync(c => c.ID == id);

            if (cliente == null)
            {
                return false;
            }
            cliente.Nome = novonome;

            await _context.SaveChangesAsync();

            return true;
        
        
        }
    }


}
