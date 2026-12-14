using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GestionStockPrimeur
{
    public partial class Fournisseurs : Form
    {
        Database db = new Database();
        public Fournisseurs()
        {
            InitializeComponent();
        }

        private void Fournisseurs_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.ConnexionBDD("SELECT * FROM fournisseur;");
        }

        private void ajouter_Click(object sender, EventArgs e)
        {
            creationF f = new creationF();
            f.Show();
        }

        private void supprimer_Click(object sender, EventArgs e)
        {
            suppressionF s = new suppressionF();
            s.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        string id_fournisseur = "";

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1)
            {
                dataGridView1.Columns["nom"].SortMode = DataGridViewColumnSortMode.Automatic;
            }
            else
            {
                id_fournisseur = dataGridView1.Rows[e.RowIndex].Cells["Id"].Value?.ToString();
                textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["nom"].Value?.ToString();
                textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells["numero"].Value?.ToString();
                textBox4.Text = dataGridView1.Rows[e.RowIndex].Cells["email"].Value?.ToString();
                textBox5.Text = dataGridView1.Rows[e.RowIndex].Cells["adresse"].Value?.ToString();
            }
        }

        private void modifier_Click(object sender, EventArgs e)
        {
            CultureInfo cultureUS = new CultureInfo("en-US");

            int id_fournisseur1 = int.Parse(id_fournisseur);
            string nv_nom = textBox2.Text;
            string nv_numero = textBox3.Text;
            string nv_email = textBox4.Text;
            string nv_adresse = textBox5.Text;

            class_fournisseur nv_article = new class_fournisseur(id_fournisseur1, nv_nom, nv_numero, nv_email, nv_adresse);     // création du nouveau fournisseur modifié
            db.ConnexionBDD($"UPDATE fournisseur SET nom='{nv_nom}', telephone='{nv_numero}', email='{nv_email}', adresse='{nv_adresse}' WHERE id_fournisseur='{id_fournisseur1}';");

            dataGridView1.DataSource = db.ConnexionBDD("SELECT * FROM fournisseur;");
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.ConnexionBDD("SELECT * FROM fournisseur;");
        }
    }
}
