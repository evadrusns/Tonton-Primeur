using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace GestionStockPrimeur
{
    public partial class Articles : Form
    {
        Database db = new Database();
        public Articles()
        {
            InitializeComponent();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.ConnexionBDD("SELECT * FROM article;");
            SuppressionA s = new SuppressionA();
            s.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            creationA f = new creationA();
            f.Show();
        }

        private void Articles_Load_1(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.ConnexionBDD("SELECT id_article, a.nom AS nom, type, prix_unitaire, quantite_stock, f.nom AS fournisseur FROM fournisseur f, article a WHERE a.id_fournisseur=f.id_fournisseur;");
        }

        string id_article = "";

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1)
            {
                dataGridView1.Columns["nom"].SortMode = DataGridViewColumnSortMode.Automatic;
            }
            else
            {
                id_article = dataGridView1.Rows[e.RowIndex].Cells["Id"].Value?.ToString();
                textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["nom"].Value?.ToString();
                textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells["type"].Value?.ToString();
                textBox4.Text = dataGridView1.Rows[e.RowIndex].Cells["prix"].Value?.ToString();
                textBox5.Text = dataGridView1.Rows[e.RowIndex].Cells["quantite"].Value?.ToString();
                textBox6.Text = dataGridView1.Rows[e.RowIndex].Cells["fournisseur"].Value?.ToString();
            }
        }

        private void Modifier_Click(object sender, EventArgs e)
        {
            CultureInfo cultureUS = new CultureInfo("en-US");

            int id_article1 = int.Parse(id_article);    // modification de la donnée
            string nv_nom = textBox2.Text;
            string nv_type = textBox3.Text;
            float nv_prix = float.Parse(textBox4.Text);
            int nv_quantite = int.Parse(textBox5.Text);
            string nv_fournisseur = textBox6.Text;

            string id_fournisseur = db.ConnexionBDD($"SELECT f.id_fournisseur FROM article a, fournisseur f WHERE f.id_fournisseur=a.id_fournisseur AND f.nom='{nv_fournisseur}';").Rows[0]["id_fournisseur"].ToString()!;

            class_article nv_article = new class_article(id_article1, nv_nom, nv_type, nv_prix, nv_quantite, int.Parse(id_fournisseur));     // création du nouveau fournisseur modifié

            db.ConnexionBDD(System.FormattableString.Invariant($"UPDATE article SET nom='{nv_nom}', type='{nv_type}', prix_unitaire='{nv_prix}', quantite_stock='{nv_quantite}', id_fournisseur='{id_fournisseur}' WHERE id_article='{id_article1}';"));

            dataGridView1.DataSource = db.ConnexionBDD("SELECT * FROM article;");
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";

            dataGridView1.Show(); 
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.ConnexionBDD("SELECT * FROM article;");
        }
    }
}
