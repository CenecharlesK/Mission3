namespace gsbRapport
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.enregistreToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ajouteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.supprimeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sourceVisiteurs = new System.Windows.Forms.BindingSource(this.components);
            this.menuStrip2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sourceVisiteurs)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip2
            // 
            this.menuStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.enregistreToolStripMenuItem,
            this.ajouteToolStripMenuItem,
            this.supprimeToolStripMenuItem});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(1399, 28);
            this.menuStrip2.TabIndex = 1;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // enregistreToolStripMenuItem
            // 
            this.enregistreToolStripMenuItem.Name = "enregistreToolStripMenuItem";
            this.enregistreToolStripMenuItem.Size = new System.Drawing.Size(80, 24);
            this.enregistreToolStripMenuItem.Text = "Modifier";
            this.enregistreToolStripMenuItem.Click += new System.EventHandler(this.enregistreToolStripMenuItem_Click);
            // 
            // ajouteToolStripMenuItem
            // 
            this.ajouteToolStripMenuItem.Name = "ajouteToolStripMenuItem";
            this.ajouteToolStripMenuItem.Size = new System.Drawing.Size(72, 24);
            this.ajouteToolStripMenuItem.Text = "Ajouter";
            this.ajouteToolStripMenuItem.Click += new System.EventHandler(this.ajouteToolStripMenuItem_Click);
            // 
            // supprimeToolStripMenuItem
            // 
            this.supprimeToolStripMenuItem.Name = "supprimeToolStripMenuItem";
            this.supprimeToolStripMenuItem.Size = new System.Drawing.Size(92, 24);
            this.supprimeToolStripMenuItem.Text = "Supprimer";
            this.supprimeToolStripMenuItem.Click += new System.EventHandler(this.supprimeToolStripMenuItem_Click);
            // 
            // sourceVisiteurs
            // 
            this.sourceVisiteurs.DataSource = typeof(gsbRapport.visiteur);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1399, 615);
            this.Controls.Add(this.menuStrip2);
            this.MainMenuStrip = this.menuStrip2;
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sourceVisiteurs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem modifierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ajouterToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem supprimerToolStripMenuItem;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nomDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn prenomDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn loginDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn mdpDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn adresseDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cpDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn villeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dateEmbaucheDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn rapportsDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource visiteurBindingSource;
        private System.Windows.Forms.BindingSource sourceVisiteurs;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem enregistreToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ajouteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem supprimeToolStripMenuItem;
    }
}

