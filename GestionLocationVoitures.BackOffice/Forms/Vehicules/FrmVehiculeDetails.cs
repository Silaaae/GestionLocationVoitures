using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionLocationVoitures.DAL.Repositories;
using GestionLocationVoitures.DAL.Models;

namespace GestionLocationVoitures.BackOffice.Forms.Vehicules
{
    public partial class FrmVehiculeDetails : Form
    {
        private VehiculeRepository _vehiculeRepo;
        private TypeVehiculeRepository _typeRepo;
        private Vehicule _vehicule;
        private bool _isEditMode;
        private int _vehiculeId;

        public FrmVehiculeDetails()
        {
            InitializeComponent();
            InitializeRepositories();
            _isEditMode = false;
            LoadTypesVehicules();
            this.Text = "Nouveau Véhicule";
        }

        public FrmVehiculeDetails(int vehiculeId)
        {
            InitializeComponent();
            InitializeRepositories();
            _vehiculeId = vehiculeId;
            _isEditMode = true;
            LoadTypesVehicules();
            LoadVehiculeData();
            this.Text = "Modifier Véhicule";
        }

        private void InitializeRepositories()
        {
            _vehiculeRepo = new VehiculeRepository();
            _typeRepo = new TypeVehiculeRepository();
        }

        private void LoadTypesVehicules()
        {
            try
            {
                var types = _typeRepo.GetAll();
                cmbType.DataSource = types;
                cmbType.DisplayMember = "Nom";
                cmbType.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur chargement types: {ex.Message}", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadVehiculeData()
        {
            try
            {
                _vehicule = _vehiculeRepo.GetById(_vehiculeId);
                if (_vehicule != null)
                {
                    txtImmatriculation.Text = _vehicule.Immatriculation;
                    txtMarque.Text = _vehicule.Marque;
                    txtModele.Text = _vehicule.Modele;
                    cmbType.SelectedValue = _vehicule.TypeVehiculeId;
                    numAnnee.Value = _vehicule.Annee;
                    txtCouleur.Text = _vehicule.Couleur;
                    numPrixJournalier.Value = _vehicule.PrixJournalier;
                    txtKilometrage.Value = _vehicule.Kilometrage;
                    chkDisponible.Checked = _vehicule.EstDisponible;
                    rtbDescription.Text = _vehicule.Description;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                if (_isEditMode)
                {
                    // Mise à jour
                    _vehicule.Immatriculation = txtImmatriculation.Text;
                    _vehicule.Marque = txtMarque.Text;
                    _vehicule.Modele = txtModele.Text;
                    _vehicule.TypeVehiculeId = (int)cmbType.SelectedValue;
                    _vehicule.Annee = (int)numAnnee.Value;
                    _vehicule.Couleur = txtCouleur.Text;
                    _vehicule.PrixJournalier = numPrixJournalier.Value;
                    _vehicule.Kilometrage = (int)txtKilometrage.Value;
                    _vehicule.EstDisponible = chkDisponible.Checked;
                    _vehicule.Description = rtbDescription.Text;

                    _vehiculeRepo.Update(_vehicule);
                    MessageBox.Show("Véhicule mis à jour", "Succès");
                }
                else
                {
                    // Nouveau
                    var nouveauVehicule = new Vehicule
                    {
                        Immatriculation = txtImmatriculation.Text,
                        Marque = txtMarque.Text,
                        Modele = txtModele.Text,
                        TypeVehiculeId = (int)cmbType.SelectedValue,
                        Annee = (int)numAnnee.Value,
                        Couleur = txtCouleur.Text,
                        PrixJournalier = numPrixJournalier.Value,
                        Kilometrage = (int)txtKilometrage.Value,
                        EstDisponible = chkDisponible.Checked,
                        Description = rtbDescription.Text,
                        DateAjout = DateTime.Now
                    };

                    _vehiculeRepo.Add(nouveauVehicule);
                    MessageBox.Show("Véhicule ajouté", "Succès");
                }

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
            if (string.IsNullOrWhiteSpace(txtImmatriculation.Text))
            {
                MessageBox.Show("L'immatriculation est obligatoire", "Validation");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtMarque.Text))
            {
                MessageBox.Show("La marque est obligatoire", "Validation");
                return false;
            }

            return true;
        }
    }
}
