using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionLocationVoitures.DAL.Repositories;
using GestionLocationVoitures.DAL.Models;

namespace GestionLocationVoitures.BackOffice.Forms.Vehicules
{
    public partial class FrmVehicules : Form
    {
        private VehiculeRepository _vehiculeRepo;
        private DataTable _vehiculesTable;

        public FrmVehicules()
        {
            InitializeComponent();
            _vehiculeRepo = new VehiculeRepository();
            LoadVehicules();
        }

        private void LoadVehicules()
        {
            try
            {
                var vehicules = _vehiculeRepo.GetAll();
                _vehiculesTable = new DataTable();

                _vehiculesTable.Columns.Add("ID", typeof(int));
                _vehiculesTable.Columns.Add("Immatriculation", typeof(string));
                _vehiculesTable.Columns.Add("Marque", typeof(string));
                _vehiculesTable.Columns.Add("Modèle", typeof(string));
                _vehiculesTable.Columns.Add("Type", typeof(string));
                _vehiculesTable.Columns.Add("Année", typeof(int));
                _vehiculesTable.Columns.Add("Couleur", typeof(string));
                _vehiculesTable.Columns.Add("Prix/Jour", typeof(decimal));
                _vehiculesTable.Columns.Add("Statut", typeof(string));

                foreach (var vehicule in vehicules)
                {
                    _vehiculesTable.Rows.Add(
                        vehicule.Id,
                        vehicule.Immatriculation,
                        vehicule.Marque,
                        vehicule.Modele,
                        vehicule.TypeVehicule?.Nom ?? "N/A",
                        vehicule.Annee,
                        vehicule.Couleur,
                        vehicule.PrixJournalier,
                        vehicule.EstDisponible ? "Disponible" : "Indisponible"
                    );
                }

                dgvVehicules.DataSource = _vehiculesTable;
                dgvVehicules.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            var formDetails = new FrmVehiculeDetails();
            if (formDetails.ShowDialog() == DialogResult.OK)
            {
                LoadVehicules();
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgvVehicules.SelectedRows.Count > 0)
            {
                int vehiculeId = Convert.ToInt32(dgvVehicules.SelectedRows[0].Cells["ID"].Value);
                var formDetails = new FrmVehiculeDetails(vehiculeId);
                if (formDetails.ShowDialog() == DialogResult.OK)
                {
                    LoadVehicules();
                }
            }
        }

        private void btnTypes_Click(object sender, EventArgs e)
        {
            var formTypes = new FrmTypesVehicules();
            formTypes.ShowDialog();
        }
    }
}
