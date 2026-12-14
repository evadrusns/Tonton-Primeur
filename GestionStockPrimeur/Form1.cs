namespace GestionStockPrimeur
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void tontonToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void arToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Articles f = new Articles(); // initialisation de le troisième From
            f.MdiParent = this; // liaison avec le premier et qu'il soit a l'interieur de celui ci 
            f.Show(); // faire apparaitre la page 
        }

        private void fournisseursToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Fournisseurs f = new Fournisseurs(); // initialisation de le deuxieme From
            f.MdiParent = this; // liaison avec le premier et qu'il soit a l'interieur de celui ci 
            f.Show(); // faire apparaitre la page 
        }
    }
}
