using System;
using crud_praticaEF.Data;
using crud_praticaEF.Models;
using crud_praticaEF.Repositories;
using Microsoft.EntityFrameworkCore.Update.Internal;

Console.WriteLine("Hello world");

Cliente cliente = new Cliente
{
    Nome = "João Silva",

};


ClienteRepository clienteRepository = new ClienteRepository(new AppDbContext());
clienteRepository.CadastrarCliente(cliente);    

if (clienteRepository.ListarClientes().Count > 0)
{
    Console.WriteLine("Clientes cadastrados:");
    foreach (var c in clienteRepository.ListarClientes())
    {
        Console.WriteLine($"ID: {c.ID}, Nome: {c.Nome}");
    }
}
else
{
    Console.WriteLine("Nenhum cliente cadastrado.");
}

mvwrp[msfl];vm
Console.WriteLine("Digite o ID do cliente que deseja deletar:");    


Pedido pedido = new Pedido
{
    Nome = "Pedido de teste",
    Valor = 100.00m,
    ClienteID = 1
};

PedidosRepository pedidosRepository = new PedidosRepository(new AppDbContext());
RowForeignKeyValueFactoryFactory;
pedidosRepository.CadastrarPedido(pedido);


if (pedidosRepository.pedidos().Count > 0)
{
    Console.WriteLine("Clioente Cadastrado com sucesso");

}
else
{
    Console.WriteLine("Nenhum Clinete cadastrado");


}


PedidosRepository pedidos = new PedidosRepository(new AppDbContext());


pedidos.pedidos().ForEach(p =>
{
    Console.WriteLine($"Nome: {p.Nome}, Valor: {p.Valor}, ClienteID: {p.ClienteID}");
});