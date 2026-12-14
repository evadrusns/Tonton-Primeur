using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GestionStockPrimeur
{
    public partial class suppressionF : Form
    {
        Database db = new Database();
        public suppressionF()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Ligne = textBox1.Text;

            db.ConnexionBDD($"DELETE FROM fournisseur WHERE id_fournisseur={Ligne};");
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
