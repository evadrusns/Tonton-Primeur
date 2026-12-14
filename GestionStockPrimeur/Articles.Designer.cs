namespace GestionStockPrimeur
{
    partial class Articles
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
            type = new DataGridViewTextBoxColumn();
            prix = new DataGridViewTextBoxColumn();
            quantite = new DataGridViewTextBoxColumn();
            fournisseur = new DataGridViewTextBoxColumn();
            Modifier = new Button();
            Supprimer = new Button();
            button3 = new Button();
            label5 = new Label();
            textBox5 = new TextBox();
            label4 = new Label();
            textBox4 = new TextBox();
            label3 = new Label();
            textBox3 = new TextBox();
            label2 = new Label();
            textBox2 = new TextBox();
            label6 = new Label();
            textBox6 = new TextBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Id, nom, type, prix, quantite, fournisseur });
            dataGridView1.Location = new Point(33, 66);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(652, 227);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Id
            // 
            Id.DataPropertyName = "id_article";
            Id.HeaderText = "Id";
            Id.Name = "Id";
            // 
            // nom
            // 
            nom.DataPropertyName = "nom";
            nom.HeaderText = "Nom";
            nom.Name = "nom";
            // 
            // type
            // 
            type.DataPropertyName = "type";
            type.HeaderText = "Type";
            type.Name = "type";
            // 
            // prix
            // 
            prix.DataPropertyName = "prix_unitaire";
            prix.HeaderText = "Prix unitaire";
            prix.Name = "prix";
            // 
            // quantite
            // 
            quantite.DataPropertyName = "quantite_stock";
            quantite.HeaderText = "Quantité";
            quantite.Name = "quantite";
            // 
            // fournisseur
            // 
            fournisseur.DataPropertyName = "fournisseur";
            fournisseur.HeaderText = "Fournisseur";
            fournisseur.Name = "fournisseur";
            // 
            // Modifier
            // 
            Modifier.Location = new Point(292, 308);
            Modifier.Name = "Modifier";
            Modifier.Size = new Size(75, 23);
            Modifier.TabIndex = 1;
            Modifier.Text = "Modifier";
            Modifier.UseVisualStyleBackColor = true;
            Modifier.Click += Modifier_Click;
            // 
            // Supprimer
            // 
            Supprimer.Location = new Point(460, 308);
            Supprimer.Name = "Supprimer";
            Supprimer.Size = new Size(75, 23);
            Supprimer.TabIndex = 2;
            Supprimer.Text = "Supprimer";
            Supprimer.UseVisualStyleBackColor = true;
            Supprimer.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(141, 308);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 3;
            button3.Text = "Ajouter";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(526, 350);
            label5.Name = "label5";
            label5.Size = new Size(53, 15);
            label5.TabIndex = 26;
            label5.Text = "Quantité";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(585, 347);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(100, 23);
            textBox5.TabIndex = 25;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(338, 350);
            label4.Name = "label4";
            label4.Size = new Size(70, 15);
            label4.TabIndex = 24;
            label4.Text = "Prix Unitaire";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(414, 347);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(100, 23);
            textBox4.TabIndex = 23;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(184, 350);
            label3.Name = "label3";
            label3.Size = new Size(32, 15);
            label3.TabIndex = 22;
            label3.Text = "Type";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(222, 346);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 21;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(33, 349);
            label2.Name = "label2";
            label2.Size = new Size(34, 15);
            label2.TabIndex = 20;
            label2.Text = "Nom";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(73, 346);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 19;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(248, 391);
            label6.Name = "label6";
            label6.Size = new Size(68, 15);
            label6.TabIndex = 28;
            label6.Text = "Fournisseur";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(322, 388);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(100, 23);
            textBox6.TabIndex = 27;
            // 
            // button1
            // 
            button1.Location = new Point(722, 66);
            button1.Name = "button1";
            button1.Size = new Size(109, 23);
            button1.TabIndex = 29;
            button1.Text = "Réinitialisation";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Articles
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(843, 450);
            Controls.Add(button1);
            Controls.Add(label6);
            Controls.Add(textBox6);
            Controls.Add(label5);
            Controls.Add(textBox5);
            Controls.Add(label4);
            Controls.Add(textBox4);
            Controls.Add(label3);
            Controls.Add(textBox3);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Controls.Add(button3);
            Controls.Add(Supprimer);
            Controls.Add(Modifier);
            Controls.Add(dataGridView1);
            Name = "Articles";
            Text = "Form2";
            Load += Articles_Load_1;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button Modifier;
        private Button Supprimer;
        private Button button3;
        private Label label5;
        private TextBox textBox5;
        private Label label4;
        private TextBox textBox4;
        private Label label3;
        private TextBox textBox3;
        private Label label2;
        private TextBox textBox2;
        private Label label6;
        private TextBox textBox6;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn nom;
        private DataGridViewTextBoxColumn type;
        private DataGridViewTextBoxColumn prix;
        private DataGridViewTextBoxColumn quantite;
        private DataGridViewTextBoxColumn fournisseur;
        private Button button1;
    }
}