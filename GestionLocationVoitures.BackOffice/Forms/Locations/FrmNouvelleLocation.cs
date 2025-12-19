using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionLocationVoitures.DAL.Repositories;
using GestionLocationVoitures.DAL.Models;

namespace GestionLocationVoitures.BackOffice.Forms.Locations
{
    public partial class FrmNouvelleLocation : Form
    {
        private ClientRepository _clientRepo;
        private VehiculeRepository _vehiculeRepo;
        private LocationRepository _locationRepo;

        public FrmNouvelleLocation()
        {
            InitializeComponent();
            InitializeRepositories();
            LoadClients();
            LoadVehiculesDisponibles();
        }

        private void InitializeRepositories()
        {
            _clientRepo = new ClientRepository();
            _vehiculeRepo = new VehiculeRepository();
            _locationRepo = new LocationRepository();
        }

        private void LoadClients()
        {
            try
            {
                var clients = _clientRepo.GetAll();
                cmbClient.DataSource = clients;
                cmbClient.DisplayMember = "NomComplet";
                cmbClient.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur clients: {ex.Message}", "Erreur");
            }
        }

        private void LoadVehiculesDisponibles()
        {
            try
            {
                var vehicules = _vehiculeRepo.GetDisponibles();
                cmbVehicule.DataSource = vehicules;
                cmbVehicule.DisplayMember = "InfoComplete";
                cmbVehicule.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur véhicules: {ex.Message}", "Erreur");
            }
        }

        private void dtpDateDebut_ValueChanged(object sender, EventArgs e)
        {
            CalculerMontant();
        }

        private void dtpDateFin_ValueChanged(object sender, EventArgs e)
        {
            CalculerMontant();
        }

        private void CalculerMontant()
        {
            if (cmbVehicule.SelectedValue != null && dtpDateDebut.Value < dtpDateFin.Value)
            {
                try
                {
                    int vehiculeId = (int)cmbVehicule.SelectedValue;
                    var vehicule = _vehiculeRepo.GetById(vehiculeId);

                    if (vehicule != null)
                    {
                        int jours = (int)(dtpDateFin.Value - dtpDateDebut.Value).TotalDays;
                        decimal montant = jours * vehicule.PrixJournalier;

                        lblDuree.Text = $"{jours} jours";
                        lblMontantTotal.Text = $"{montant:C}";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur calcul: {ex.Message}", "Erreur");
                }
            }
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                var location = new Location
                {
                    ClientId = (int)cmbClient.SelectedValue,
                    VehiculeId = (int)cmbVehicule.SelectedValue,
                    DateDebut = dtpDateDebut.Value,
                    DateFin = dtpDateFin.Value,
                    DateLocation = DateTime.Now,
                    MontantTotal = decimal.Parse(lblMontantTotal.Text.Replace("€", "").Trim()),
                    EstRetourne = false,
                    Notes = rtbNotes.Text
                };

                // Marquer le véhicule comme indisponible
                var vehicule = _vehiculeRepo.GetById(location.VehiculeId);
                vehicule.EstDisponible = false;
                _vehiculeRepo.Update(vehicule);

                _locationRepo.Add(location);

                MessageBox.Show("Location créée avec succès", "Succès");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur");
            }
        }

        private bool ValidateForm()
        {
            if (cmbClient.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un client", "Validation");
                return false;
            }

            if (cmbVehicule.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un véhicule", "Validation");
                return false;
            }

            if (dtpDateDebut.Value >= dtpDateFin.Value)
            {
                MessageBox.Show("La date de fin doit être après la date de début", "Validation");
                return false;
            }

            if (dtpDateDebut.Value < DateTime.Today)
            {
                MessageBox.Show("La date de début ne peut pas être dans le passé", "Validation");
                return false;
            }

            return true;
        }
    }
}
