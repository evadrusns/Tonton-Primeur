using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace GestionStockPrimeur
{
    internal class Database
    {
        public DataTable ConnexionBDD(string requete)
        {
            string connectionString = "server=localhost;database=stock_fruits_legumes;userID=root;password=caribou;";
            // string requete = "SELECT * FROM article;";
            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (var commande = new MySqlConnector.MySqlDataAdapter(requete, connection))
                {
                    try
                    {
                        DataTable table = new DataTable();
                        commande.Fill(table);
                        return table;
                    } catch (Exception ex) 
                    {
                        MessageBox.Show($"{ex.ToString()}, {requete}");
                        return new DataTable();
                    }
                    
                }
            }

        }
    }
}
