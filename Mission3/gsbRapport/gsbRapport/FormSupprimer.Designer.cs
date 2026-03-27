namespace gsbRapport
{
    partial class FormSupprimer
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
            this.ll = new System.Windows.Forms.Label();
            this.txt = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtid = new System.Windows.Forms.TextBox();
            this.txtnom = new System.Windows.Forms.TextBox();
            this.txtprenom = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.bdgSourcesVisiteurs = new System.Windows.Forms.BindingSource(this.components);
            this.gsbrapports2016EntitieDataSet = new gsbRapport.gsbrapports2016EntitieDataSet();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.bdgSourcesVisiteurs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gsbrapports2016EntitieDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // ll
            // 
            this.ll.AutoSize = true;
            this.ll.Location = new System.Drawing.Point(442, 35);
            this.ll.Name = "ll";
            this.ll.Size = new System.Drawing.Size(33, 16);
            this.ll.TabIndex = 0;
            this.ll.Text = "nom";
            // 
            // txt
            // 
            this.txt.AutoSize = true;
            this.txt.Location = new System.Drawing.Point(188, 44);
            this.txt.Name = "txt";
            this.txt.Size = new System.Drawing.Size(18, 16);
            this.txt.TabIndex = 1;
            this.txt.Text = "id";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(664, 35);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "prenom";
            // 
            // txtid
            // 
            this.txtid.Location = new System.Drawing.Point(150, 83);
            this.txtid.Name = "txtid";
            this.txtid.Size = new System.Drawing.Size(100, 22);
            this.txtid.TabIndex = 10;
            // 
            // txtnom
            // 
            this.txtnom.Location = new System.Drawing.Point(411, 65);
            this.txtnom.Name = "txtnom";
            this.txtnom.Size = new System.Drawing.Size(100, 22);
            this.txtnom.TabIndex = 11;
            // 
            // txtprenom
            // 
            this.txtprenom.Location = new System.Drawing.Point(632, 65);
            this.txtprenom.Name = "txtprenom";
            this.txtprenom.Size = new System.Drawing.Size(100, 22);
            this.txtprenom.TabIndex = 12;
            // 
            // button2
            // 
            this.button2.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bdgSourcesVisiteurs, "nom", true));
            this.button2.Location = new System.Drawing.Point(617, 415);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 20;
            this.button2.Text = "supprimer";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // bdgSourcesVisiteurs
            // 
            this.bdgSourcesVisiteurs.DataSource = typeof(gsbRapport.visiteur);
            this.bdgSourcesVisiteurs.CurrentChanged += new System.EventHandler(this.bdgSourcesVisiteurs_CurrentChanged);
            // 
            // gsbrapports2016EntitieDataSet
            // 
            this.gsbrapports2016EntitieDataSet.DataSetName = "gsbrapports2016EntitieDataSet";
            this.gsbrapports2016EntitieDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(86, 231);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(631, 167);
            this.dataGridView1.TabIndex = 21;
            // 
            // FormSupprimer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.txtprenom);
            this.Controls.Add(this.txtnom);
            this.Controls.Add(this.txtid);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt);
            this.Controls.Add(this.ll);
            this.Name = "FormSupprimer";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.FormSupprimer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bdgSourcesVisiteurs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gsbrapports2016EntitieDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label ll;
        private System.Windows.Forms.Label txt;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtid;
        private System.Windows.Forms.TextBox txtnom;
        private System.Windows.Forms.TextBox txtprenom;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.BindingSource bdgSourcesVisiteurs;
        private gsbrapports2016EntitieDataSet gsbrapports2016EntitieDataSet;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.BindingSource visiteurBindingSource;
    }
}