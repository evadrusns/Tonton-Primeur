using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GestionStockPrimeur
{
    public partial class creationA : Form
    {
        Database db = new Database();

        public creationA()
        {
            InitializeComponent();
            foreach (DataRow fournisseur in db.ConnexionBDD("SELECT nom FROM Fournisseur;").Rows)
            {
                comboBox1.Items.AddRange(fournisseur["nom"]);
            }
        }

        private void button2_Click(object sender, EventArgs e) 
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e) 
        {
            string Nom= textBox1.Text;
            string Type= textBox2.Text;
            string Prix_Unitaire = textBox3.Text;
            string Quantite = textBox4.Text;
            string Fournisseur = comboBox1.Text;

            
            string id_fournisseur = db.ConnexionBDD($"SELECT f.id_fournisseur FROM article a, fournisseur f WHERE f.id_fournisseur=a.id_fournisseur AND f.nom='{Fournisseur}';").Rows[0]["id_fournisseur"].ToString()!;

            db.ConnexionBDD($"INSERT INTO article (nom, type, prix_unitaire, quantite_stock, id_fournisseur) VALUES ('{Nom}','{Type}',{Prix_Unitaire},{Quantite},{id_fournisseur});");
            this.Close();

        }

    }
}
