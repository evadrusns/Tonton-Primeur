namespace GestionStockPrimeur
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            tontonToolStripMenuItem = new ToolStripMenuItem();
            arToolStripMenuItem = new ToolStripMenuItem();
            fournisseursToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { tontonToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 4;
            menuStrip1.Text = "menuStrip1";
            // 
            // tontonToolStripMenuItem
            // 
            tontonToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { arToolStripMenuItem, fournisseursToolStripMenuItem });
            tontonToolStripMenuItem.Name = "tontonToolStripMenuItem";
            tontonToolStripMenuItem.Size = new Size(57, 20);
            tontonToolStripMenuItem.Text = "Tonton";
            tontonToolStripMenuItem.Click += tontonToolStripMenuItem_Click;
            // 
            // arToolStripMenuItem
            // 
            arToolStripMenuItem.Name = "arToolStripMenuItem";
            arToolStripMenuItem.Size = new Size(180, 22);
            arToolStripMenuItem.Text = "Articles";
            arToolStripMenuItem.Click += arToolStripMenuItem_Click;
            // 
            // fournisseursToolStripMenuItem
            // 
            fournisseursToolStripMenuItem.Name = "fournisseursToolStripMenuItem";
            fournisseursToolStripMenuItem.Size = new Size(180, 22);
            fournisseursToolStripMenuItem.Text = "Fournisseurs";
            fournisseursToolStripMenuItem.Click += fournisseursToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem tontonToolStripMenuItem;
        private ToolStripMenuItem arToolStripMenuItem;
        private ToolStripMenuItem fournisseursToolStripMenuItem;
    }
}
