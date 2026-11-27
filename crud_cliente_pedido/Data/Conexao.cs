using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace crud_cliente_pedido.Data
{
    public class Conexao
    {

        private readonly string connectionString = "Server=(localdb)\\mssqllocaldb;" +
                                                    "Database=Sistemacomercial;" +
                                                    "Integrated Security=True;" +
                                                    "TrustServerCertificate=True;";


        public SqlConnection Conectar()
        {
            return new SqlConnection(connectionString);
        }

    }
}
