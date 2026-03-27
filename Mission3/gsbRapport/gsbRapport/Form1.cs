using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace gsbRapport
{
    public partial class Form1 : Form
    {
        private gsbrapports2016Entitie mesDonnees;

         public Form1()
        {
            
            InitializeComponent();
            mesDonnees = new gsbrapports2016Entitie();

        }

        private void enregistreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormModifier f = new FormModifier(this.mesDonnees);
            //f.MdiParent = this;
            f.Show();
        }
        private void ChargerVisiteurs()
        {
            mesDonnees = new gsbrapports2016Entitie();
            dataGridView.DataSource = mesDonnees.visiteurs.ToList();
        }

        private void ajouteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAjouter f = new FormAjouter(this.mesDonnees);

            if (f.ShowDialog() == DialogResult.OK)
            {
                ChargerVisiteurs();
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void supprimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormSupprimer f = new FormSupprimer(this.mesDonnees);
            //f.MdiParent = this;
            f.Show();

        }
    }
}
