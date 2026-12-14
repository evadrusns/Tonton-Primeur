namespace GestionStockPrimeur
{
    partial class Fournisseurs
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            nom = new DataGridViewTextBoxColumn();
            numero = new DataGridViewTextBoxColumn();
            email = new DataGridViewTextBoxColumn();
            adresse = new DataGridViewTextBoxColumn();
            ajouter = new Button();
            supprimer = new Button();
            modifier = new Button();
            label2 = new Label();
            textBox2 = new TextBox();
            label3 = new Label();
            textBox3 = new TextBox();
            label4 = new Label();
            textBox4 = new TextBox();
            label5 = new Label();
            textBox5 = new TextBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Id, nom, numero, email, adresse });
            dataGridView1.Location = new Point(31, 49);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(626, 332);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Id
            // 
            Id.DataPropertyName = "id_fournisseur";
            Id.HeaderText = "id_fournisseur";
            Id.Name = "Id";
            // 
            // nom
            // 
            nom.DataPropertyName = "nom";
            nom.HeaderText = "Nom";
            nom.Name = "nom";
            // 
            // numero
            // 
            numero.DataPropertyName = "telephone";
            numero.HeaderText = "Numéro";
            numero.Name = "numero";
            // 
            // email
            // 
            email.DataPropertyName = "email";
            email.HeaderText = "Adresse Mail";
            email.Name = "email";
            // 
            // adresse
            // 
            adresse.DataPropertyName = "adresse";
            adresse.HeaderText = "Adresse";
            adresse.Name = "adresse";
            // 
            // ajouter
            // 
            ajouter.Location = new Point(31, 410);
            ajouter.Name = "ajouter";
            ajouter.Size = new Size(75, 23);
            ajouter.TabIndex = 6;
            ajouter.Text = "Ajouter";
            ajouter.UseVisualStyleBackColor = true;
            ajouter.Click += ajouter_Click;
            // 
            // supprimer
            // 
            supprimer.Location = new Point(264, 410);
            supprimer.Name = "supprimer";
            supprimer.Size = new Size(75, 23);
            supprimer.TabIndex = 5;
            supprimer.Text = "Supprimer";
            supprimer.UseVisualStyleBackColor = true;
            supprimer.Click += supprimer_Click;
            // 
            // modifier
            // 
            modifier.Location = new Point(149, 410);
            modifier.Name = "modifier";
            modifier.Size = new Size(75, 23);
            modifier.TabIndex = 4;
            modifier.Text = "Modifier";
            modifier.UseVisualStyleBackColor = true;
            modifier.Click += modifier_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 455);
            label2.Name = "label2";
            label2.Size = new Size(34, 15);
            label2.TabIndex = 10;
            label2.Text = "Nom";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(71, 452);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(182, 456);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 12;
            label3.Text = "Numéro";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(239, 453);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(350, 456);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 14;
            label4.Text = "Email";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(392, 452);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(100, 23);
            textBox4.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(503, 456);
            label5.Name = "label5";
            label5.Size = new Size(48, 15);
            label5.TabIndex = 16;
            label5.Text = "Adresse";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(557, 453);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(100, 23);
            textBox5.TabIndex = 15;
            // 
            // button1
            // 
            button1.Location = new Point(711, 49);
            button1.Name = "button1";
            button1.Size = new Size(109, 23);
            button1.TabIndex = 30;
            button1.Text = "Réinitialisation";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Fournisseurs
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(959, 627);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(textBox5);
            Controls.Add(label4);
            Controls.Add(textBox4);
            Controls.Add(label3);
            Controls.Add(textBox3);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Controls.Add(ajouter);
            Controls.Add(supprimer);
            Controls.Add(modifier);
            Controls.Add(dataGridView1);
            Name = "Fournisseurs";
            Text = "Form3";
            Load += Fournisseurs_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button ajouter;
        private Button supprimer;
        private Button modifier;
        private Label label2;
        private TextBox textBox2;
        private Label label3;
        private TextBox textBox3;
        private Label label4;
        private TextBox textBox4;
        private Label label5;
        private TextBox textBox5;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn nom;
        private DataGridViewTextBoxColumn numero;
        private DataGridViewTextBoxColumn email;
        private DataGridViewTextBoxColumn adresse;
        private Button button1;
    }
}