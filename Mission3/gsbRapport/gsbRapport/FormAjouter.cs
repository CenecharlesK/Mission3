using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gsbRapport
{
    public partial class FormAjouter : Form
    {
        private gsbrapports2016Entitie mesDonnees;

        public FormAjouter(gsbrapports2016Entitie mesDonnees)
        {
            InitializeComponent();
            this.mesDonnees = mesDonnees;
        }

        private void FormAjouter_Load(object sender, EventArgs e)
        {
            // Mettre l'ID en lecture seule pour éviter les erreurs de saisie
            txtId.ReadOnly = true;
            txtId.BackColor = Color.LightGray;

            // Calculer et afficher le prochain ID directement au chargement
            txtId.Text = GenererProchainID();
        }

        // Méthode pour calculer le dernier ID + 1 (Format "aXXX")
        private string GenererProchainID()
        {
            try
            {
                // Récupérer tous les IDs
                var ids = mesDonnees.visiteurs
                            .Select(v => v.id)
                            .ToList();

                int max = 0;

                foreach (var id in ids)
                {
                    if (!string.IsNullOrEmpty(id) && id.Length > 1)
                    {
                        string numPart = id.Substring(1);
                        if (int.TryParse(numPart, out int num))
                        {
                            if (num > max)
                                max = num;
                        }
                    }
                }

                int prochainNumero = max + 1;
                return "a" + prochainNumero.ToString("D3");
            }
            catch
            {
                return "a001";
            }
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            try
            {
                visiteur nouveauVisiteur = new visiteur();

                nouveauVisiteur.id = txtId.Text;
                nouveauVisiteur.nom = txtNom.Text.Trim();
                nouveauVisiteur.prenom = txtPrenom.Text.Trim();
                nouveauVisiteur.login = txtLogin.Text.Trim();
                nouveauVisiteur.mdp = txtMdp.Text.Trim();
                nouveauVisiteur.adresse = txtAdresse.Text.Trim();
                nouveauVisiteur.cp = txtCP.Text.Trim();
                nouveauVisiteur.ville = txtVille.Text.Trim();
                nouveauVisiteur.dateEmbauche = DateTime.Now;

                mesDonnees.visiteurs.Add(nouveauVisiteur);
                mesDonnees.SaveChanges();
                mesDonnees = new gsbrapports2016Entitie();

                MessageBox.Show("Visiteur ajouté avec succès !");

                ViderChamps();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
            {
                foreach (var validationErrors in dbEx.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        MessageBox.Show("Champ : " + validationError.PropertyName +
                                        " - Erreur : " + validationError.ErrorMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ViderChamps()
        {
            txtNom.Clear();
            txtPrenom.Clear();
            txtLogin.Clear();
            txtMdp.Clear();
            txtAdresse.Clear();
            txtCP.Clear();
            txtVille.Clear();
            // On recalcule l'ID pour le suivant si on reste sur la page
            txtId.Text = GenererProchainID();
        }
    }
}