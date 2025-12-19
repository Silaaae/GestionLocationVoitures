using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionLocationVoitures.BackOffice
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
            ApplyStyles();
            UpdateStatusBar();
        }

        private void ApplyStyles()
        {
            this.BackColor = Color.FromArgb(240, 245, 249);
        }

        private void UpdateStatusBar()
        {
            toolStripStatusDate.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            toolStripStatusUser.Text = "Administrateur"; // À remplacer par l'utilisateur connecté
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            // Au chargement, afficher le formulaire de login
            var loginForm = new Forms.Auth.FrmLogin();
            if (loginForm.ShowDialog() != DialogResult.OK)
            {
                Application.Exit();
            }
        }

        #region Gestionnaires d'événements du menu

        private void DéconnexionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Voulez-vous vous déconnecter ?",
                "Déconnexion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        private void QuitterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Voulez-vous vraiment quitter ?",
                "Quitter", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void ClientsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFormInMdi(new Forms.Clients.FrmClients());
        }

        private void VéhiculesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFormInMdi(new Forms.Vehicules.FrmVehicules());
        }

        private void LocationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFormInMdi(new Forms.Locations.FrmLocations());
        }

        private void PaiementsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Module paiements - À implémenter", "Information");
        }

        private void EntretiensToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Module entretiens - À implémenter", "Information");
        }

        private void UtilisateursToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Module utilisateurs - À implémenter", "Information");
        }

        private void RapportLocationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFormInMdi(new Forms.Rapports.FrmRapportLocations());
        }

        private void RapportRevenusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFormInMdi(new Forms.Rapports.FrmRapportRevenus());
        }

        private void RapportVéhiculesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFormInMdi(new Forms.Rapports.FrmRapportVehicules());
        }

        private void ÀProposToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Gestion Location Voitures v1.0\n© 2024\nBackOffice Administratif",
                "À propos", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        private void OpenFormInMdi(Form form)
        {
            // Fermer les formulaires ouverts du même type
            foreach (Form frm in this.MdiChildren)
            {
                if (frm.GetType() == form.GetType())
                {
                    frm.Close();
                    break;
                }
            }

            form.MdiParent = this;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }
    }
}
