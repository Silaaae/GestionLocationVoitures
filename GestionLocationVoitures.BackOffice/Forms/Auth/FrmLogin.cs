using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionLocationVoitures.BackOffice.Forms.Dashboard
{
    public partial class FrmDashboard : Form
    {
        public FrmDashboard()
        {
            InitializeComponent();
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            // Ici, tu chargeras les données depuis la DAL
            // Pour l'instant, données de démo

            lblTotalClients.Text = "125";
            lblTotalVehicules.Text = "45";
            lblLocationsActives.Text = "18";
            lblRevenusMois.Text = "12 850 €";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDashboardData();
            MessageBox.Show("Données actualisées", "Information",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnVoirClients_Click(object sender, EventArgs e)
        {
            // Navigation vers la liste des clients
        }

        private void btnVoirVehicules_Click(object sender, EventArgs e)
        {
            // Navigation vers la liste des véhicules
        }
    }
}
