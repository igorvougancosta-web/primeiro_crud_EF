using crud_cliente_pedido.Data;
using crud_cliente_pedido.Models;
using Microsoft.Data.SqlClient;

Conexao conexao = new Conexao();

using (SqlConnection con = conexao.Conectar())
{
    con.Open();

    Console.WriteLine("Conexao Estabelecida");
}

PedidosDAO pedidosDAO = new PedidosDAO();

List<Pedidos> pedidos = pedidosDAO.ListarPedidos();

foreach (var iteam in pedidos)
{
    Console.WriteLine($"Nome {iteam.Nome}");
    Console.WriteLine($"ClienteId  {iteam.ClienteId}");
    Console.WriteLine($"Valor  {iteam.Valor}");


    Console.WriteLine("--------------------");
   
}



/*PedidosDAO pedidosDAO1 = new PedidosDAO();

List<Pedidos> pedidos1 = pedidosDAO1.ListarPedidosPorCliente(2);
foreach (var iteam in pedidos1)
{
    Console.WriteLine($"Nome {iteam.Nome}");
    Console.WriteLine($"ClienteId  {iteam.ClienteId}");
    Console.WriteLine($"Valor  {iteam.Valor}");


    Console.WriteLine("--------------------");

}

PedidosDAO p = new PedidosDAO();
p.CadatrarPedido("toca disco", 123.20m, 3);
Console.WriteLine("Cadastrado com sucesso");
*/

PedidosDAO dao = new PedidosDAO();
dao.AtualizarPedido("radio", 200.35m, 1 , 1);
Console.WriteLine("Produto atualizado com sucesso");
