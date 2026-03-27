using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;

namespace gsbRapport
{
    public partial class FormModifier : Form
    {
        private gsbrapports2016Entitie mesDonnees;
        private gsbrapports2016Entitie mesDonnees1;

        public FormModifier(gsbrapports2016Entitie mesDonnees)
        {
            InitializeComponent();
            this.mesDonnees = mesDonnees;
            this.sourceVisiteurs.DataSource = mesDonnees.visiteurs.ToList();
            this.dataGridView1.DataSource = this.sourceVisiteurs;
        }

     
        private void FormModifier_Load(object sender, EventArgs e)
        {
           //0 mesDonnees.visiteurs.Load();
            dataGridView1.DataSource = mesDonnees.visiteurs.Local.ToBindingList();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Enregistrer dans la base
                mesDonnees.SaveChanges();
                MessageBox.Show("Modifications enregistrées !");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                dataGridView1.EndEdit();
                mesDonnees.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
