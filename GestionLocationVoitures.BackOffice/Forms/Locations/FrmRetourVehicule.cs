using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionLocationVoitures.DAL.Repositories;

namespace GestionLocationVoitures.BackOffice.Forms.Locations
{
    public partial class FrmRetourVehicule : Form
    {
        private LocationRepository _locationRepo;
        private VehiculeRepository _vehiculeRepo;
        private int _locationId;

        public FrmRetourVehicule(int locationId)
        {
            InitializeComponent();
            _locationRepo = new LocationRepository();
            _vehiculeRepo = new VehiculeRepository();
            _locationId = locationId;
            LoadLocationInfo();
        }

        private void LoadLocationInfo()
        {
            try
            {
                var location = _locationRepo.GetByIdWithDetails(_locationId);
                if (location != null)
                {
                    lblLocationId.Text = location.Id.ToString();
                    lblClient.Text = $"{location.Client.Nom} {location.Client.Prenom}";
                    lblVehicule.Text = $"{location.Vehicule.Marque} {location.Vehicule.Modele}";
                    lblDateDebut.Text = location.DateDebut.ToString("dd/MM/yyyy");
                    lblDateFinPrevue.Text = location.DateFin.ToString("dd/MM/yyyy");
                    lblMontantPrevu.Text = $"{location.MontantTotal:C}";

                    dtpDateRetour.Value = DateTime.Now;
                    txtKilometrageDepart.Value = location.Vehicule.Kilometrage;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur");
            }
        }

        private void CalculerFraisSupplementaires()
        {
            try
            {
                var location = _locationRepo.GetById(_locationId);
                int joursPrevu = (location.DateFin - location.DateDebut).Days;
                int joursReel = (dtpDateRetour.Value - location.DateDebut).Days;

                decimal fraisRetard = 0;
                if (dtpDateRetour.Value > location.DateFin)
                {
                    int joursRetard = joursReel - joursPrevu;
                    fraisRetard = joursRetard * (location.MontantTotal / joursPrevu) * 1.5m; // 50% de majoration
                }

                // Frais pour kilométrage supplémentaire
                decimal kmSupplementaires = txtKilometrageArrivee.Value - txtKilometrageDepart.Value;
                decimal fraisKm = 0;
                if (kmSupplementaires > 100) // Au-delà de 100 km inclus
                {
                    fraisKm = (kmSupplementaires - 100) * 0.50m; // 0.50€ par km supplémentaire
                }

                // Frais pour dommages
                decimal fraisDommages = 0;
                if (chkDommages.Checked)
                {
                    fraisDommages = numMontantDommages.Value;
                }

                decimal totalSupplement = fraisRetard + fraisKm + fraisDommages;
                decimal totalFinal = location.MontantTotal + totalSupplement;

                lblFraisRetard.Text = $"{fraisRetard:C}";
                lblFraisKm.Text = $"{fraisKm:C}";
                lblFraisDommages.Text = $"{fraisDommages:C}";
                lblTotalSupplement.Text = $"{totalSupplement:C}";
                lblTotalFinal.Text = $"{totalFinal:C}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur calcul: {ex.Message}", "Erreur");
            }
        }

        private void dtpDateRetour_ValueChanged(object sender, EventArgs e)
        {
            CalculerFraisSupplementaires();
        }

        private void txtKilometrageArrivee_ValueChanged(object sender, EventArgs e)
        {
            CalculerFraisSupplementaires();
        }

        private void chkDommages_CheckedChanged(object sender, EventArgs e)
        {
            numMontantDommages.Enabled = chkDommages.Checked;
            CalculerFraisSupplementaires();
        }

        private void numMontantDommages_ValueChanged(object sender, EventArgs e)
        {
            CalculerFraisSupplementaires();
        }

        private void btnEnregistrerRetour_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Mettre à jour la location
                var location = _locationRepo.GetById(_locationId);
                location.DateRetourReel = dtpDateRetour.Value;
                location.EstRetourne = true;
                location.FraisSupplementaires = decimal.Parse(lblTotalSupplement.Text.Replace("€", "").Trim());
                location.MontantTotal = decimal.Parse(lblTotalFinal.Text.Replace("€", "").Trim());
                location.NotesRetour = rtbNotesRetour.Text;

                _locationRepo.Update(location);

                // 2. Mettre à jour le véhicule
                var vehicule = _vehiculeRepo.GetById(location.VehiculeId);
                vehicule.EstDisponible = true;
                vehicule.Kilometrage = (int)txtKilometrageArrivee.Value;

                _vehiculeRepo.Update(vehicule);

                MessageBox.Show("Retour enregistré avec succès", "Succès");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur");
            }
        }
    }
}
