using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GestionStockPrimeur
{
    public partial class creationF : Form
    {
        Database db = new Database();
        public creationF()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Nom = textBox1.Text;
            string Numero = textBox2.Text;
            string Email = textBox3.Text;
            string Adresse = textBox4.Text;

            db.ConnexionBDD($"INSERT INTO fournisseur (nom, telephone, email, adresse) VALUES ('{Nom}','{Numero}','{Email}','{Adresse}');");
            this.Close();
        }
    }
}
