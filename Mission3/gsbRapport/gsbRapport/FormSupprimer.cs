using System;
using System.Collections.Generic;
using System.ComponentModel; // Ajout nécessaire pour BindingList
using System.Data;
using System.Data.Entity; // Ajout nécessaire pour Entity Framework
using System.Linq;
using System.Windows.Forms;

namespace gsbRapport
{
    public partial class FormSupprimer : Form
    {
        private gsbrapports2016Entitie mesDonnees;
        private BindingSource bsVisiteurs = new BindingSource();

        public FormSupprimer(gsbrapports2016Entitie mesDonnees)
        {
            InitializeComponent();
            this.mesDonnees = mesDonnees;
        }

        private void FormSupprimer_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Charger les données et les transformer en BindingList
                // .Load() charge les données en mémoire, .Local permet une synchronisation directe
                mesDonnees.visiteurs.Load();
                bsVisiteurs.DataSource = mesDonnees.visiteurs.Local.ToBindingList();

                // 2. Lier le DataGridView
                dataGridView1.DataSource = bsVisiteurs;

                // 3. Liaison des TextBox (Vérifie bien que les noms txtnom, txtprenom, txtid existent)
                // Clear avant d'ajouter pour éviter les doublons si le Load est rappelé
                txtnom.DataBindings.Clear();
                txtprenom.DataBindings.Clear();
                txtid.DataBindings.Clear();

                txtnom.DataBindings.Add("Text", bsVisiteurs, "nom");
                txtprenom.DataBindings.Add("Text", bsVisiteurs, "prenom");
                txtid.DataBindings.Add("Text", bsVisiteurs, "id");

                // Optionnel : verrouiller l'ID car on ne doit pas le modifier ici
                txtid.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur au chargement : " + ex.Message);
            }
        }

        private void btnSuivant_Click(object sender, EventArgs e)
        {
            bsVisiteurs.MoveNext();
        }

        private void btnPrecedent_Click(object sender, EventArgs e)
        {
            bsVisiteurs.MovePrevious();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            // Ce message DOIT s'afficher. Si non, le bouton n'est pas branché (voir étape ci-dessus)
            MessageBox.Show("Le bouton Supprimer a bien été cliqué !");

            try
            {
                visiteur v = (visiteur)bsVisiteurs.Current;

                if (v != null)
                {
                    DialogResult dr = MessageBox.Show($"Supprimer {v.nom} ?", "Confirmation", MessageBoxButtons.YesNo);

                    if (dr == DialogResult.Yes)
                    {
                        // 1. Supprimer de la base
                        mesDonnees.visiteurs.Remove(v);
                        mesDonnees.SaveChanges();

                        // 2. Supprimer de l'affichage
                        bsVisiteurs.RemoveCurrent();

                        MessageBox.Show("Supprimé avec succès !");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void bdgSourcesVisiteurs_CurrentChanged(object sender, EventArgs e)
        {
            
        }
    }
}