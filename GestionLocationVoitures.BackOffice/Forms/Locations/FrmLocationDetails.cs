using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionLocationVoitures.DAL.Repositories;

namespace GestionLocationVoitures.BackOffice.Forms.Locations
{
    public partial class FrmLocationDetails : Form
    {
        private LocationRepository _locationRepo;
        private int _locationId;

        public FrmLocationDetails(int locationId)
        {
            InitializeComponent();
            _locationRepo = new LocationRepository();
            _locationId = locationId;
            LoadLocationDetails();
        }

        private void LoadLocationDetails()
        {
            try
            {
                var location = _locationRepo.GetByIdWithDetails(_locationId);
                if (location != null)
                {
                    lblClient.Text = $"{location.Client.Nom} {location.Client.Prenom}";
                    lblVehicule.Text = $"{location.Vehicule.Marque} {location.Vehicule.Modele} ({location.Vehicule.Immatriculation})";
                    lblDateDebut.Text = location.DateDebut.ToString("dd/MM/yyyy");
                    lblDateFin.Text = location.DateFin.ToString("dd/MM/yyyy");
                    lblDateLocation.Text = location.DateLocation.ToString("dd/MM/yyyy HH:mm");
                    lblMontant.Text = $"{location.MontantTotal:C}";
                    lblStatut.Text = location.EstRetourne ? "Retourné" : "En cours";
                    rtbNotes.Text = location.Notes;

                    if (location.DateRetourReel.HasValue)
                    {
                        lblDateRetour.Text = location.DateRetourReel.Value.ToString("dd/MM/yyyy HH:mm");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur");
            }
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnImprimer_Click(object sender, EventArgs e)
        {
            // À implémenter : impression du contrat
            MessageBox.Show("Fonction d'impression à implémenter", "Information");
        }
    }
}
