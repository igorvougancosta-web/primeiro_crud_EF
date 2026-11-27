using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using crud_cliente_pedido.Models;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;

namespace crud_cliente_pedido.Data
{
    public class PedidosDAO
    {
        private readonly Conexao conexao = new Conexao();

        public List<Pedidos> ListarPedidos()
        {
            List<Pedidos> pedidos = new List<Pedidos>();

            using (SqlConnection con = conexao.Conectar())
            {
                con.Open();


                string sql = @"Select
                                 Pedidos.Nome as NomePedido,
                                 Cliente.Id,   
                                 Pedidos.ClienteId as idCliente,
                                 Pedidos.Valor as ValordoPedido
                                 From Pedidos
                                 Join Cliente
                                  On Cliente.Id = Pedidos.ClienteId";


                using (SqlCommand cmd = new SqlCommand(sql, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Pedidos pedido = new Pedidos
                        {
                            ClienteId = reader.GetInt32
                            (reader.GetOrdinal("IdCliente")),

                            Nome = reader.GetString
                            (reader.GetOrdinal("NomePedido")),

                            Valor = reader.GetDecimal
                            (reader.GetOrdinal("ValordoPedido")), 

                        };

                        pedidos.Add(pedido);
                    }


                }

           
            
            }
        
            return pedidos;
        }
    
            

        public List<Pedidos> ListarPedidosPorCliente(int clienteId)
        {

            List<Pedidos> pedidos= new List<Pedidos>();

            using ( SqlConnection con = conexao.Conectar())
            {
                con.Open();


                string sql = @"Select
                                 Pedidos.Nome as NomePedido,
                                 Cliente.Id,   
                                 Pedidos.ClienteId as IdCliente,
                                 Pedidos.Valor as ValordoPedido
                                 From Pedidos
                                 Join Cliente
                                  On Cliente.Id = Pedidos.ClienteId
                                    where Pedidos.ClienteId = @ClienteId";

                using ( SqlCommand cmd = new SqlCommand(sql , con))
                {
                    cmd.Parameters.AddWithValue("@ClienteId", clienteId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Pedidos pedido = new Pedidos
                            {
                                ClienteId = reader.GetInt32
                                (reader.GetOrdinal("IdCliente")),
                                Nome = reader.GetString
                                (reader.GetOrdinal("NomePedido")),
                                Valor = reader.GetDecimal
                                (reader.GetOrdinal("ValordoPedido")),
                            };

                            pedidos.Add(pedido);
                        }

                        
                    }

                    
                }
               
                

                


            }

            return pedidos;

        }




        public int CadatrarPedido(string nome, decimal valor, int clienteId) 
        {
            using (SqlConnection con = conexao.Conectar())
            {
                con.Open ();


                string sql = @"Insert Into Pedidos(Nome , Valor , ClienteId)
                                Values (@Nome, @Valor, @ClienteId)";


                using (SqlCommand cmd = new SqlCommand(sql , con))
                {
                    cmd.Parameters.Add("@Nome", SqlDbType.VarChar,100).Value = nome;
                    cmd.Parameters.Add("@Valor", SqlDbType.Decimal).Value = valor;
                    cmd.Parameters.AddWithValue("@ClienteId", SqlDbType.Int).Value = clienteId;


                   int linhasAfetadas =  cmd.ExecuteNonQuery();

                    return linhasAfetadas;


                   
                }

            }
            
        
        }

        public void DeletarPedido(int id)
        {

            using (SqlConnection conn = conexao.Conectar()) 
            { 
                conn.Open ();

                string sql = @"Delete Pedidos
                                Where Id = @Id";


                using(SqlCommand cmd = new SqlCommand(sql, conn))
                {

                    cmd.Parameters.Add("@Id",SqlDbType.Int).Value = id;

                }
            
            
            
            }


        }

        public void AtualizarPedido(string nome, decimal valor, int clienteid, int id)
        {
            using (SqlConnection conn = conexao.Conectar())
            {

                conn.Open();
                {

                    string sql = @"Update Pedidos Set 
                                   Nome = @Nome,
                                    Valor = @Valor,
                                      ClienteId = @ClienteId
                                        Where Id = @Id";



                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        cmd.Parameters.Add("@Nome", SqlDbType.VarChar,100).Value = nome;
                        cmd.Parameters.Add("@ClienteId", SqlDbType.Int).Value = clienteid;
                        cmd.Parameters.Add("@Valor", SqlDbType.Decimal).Value = valor;


                        cmd.ExecuteNonQuery();
                    }

                }

            }


        }
    }
}
