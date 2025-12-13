using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionLocationVoitures.DAL.Repositories;

namespace GestionLocationVoitures.BackOffice.Forms.Locations
{
    public partial class FrmLocations : Form
    {
        private LocationRepository _locationRepo;
        private DataTable _locationsTable;

        public FrmLocations()
        {
            InitializeComponent();
            _locationRepo = new LocationRepository();
            LoadLocations();
        }

        private void LoadLocations()
        {
            try
            {
                var locations = _locationRepo.GetAllWithDetails();
                _locationsTable = new DataTable();

                _locationsTable.Columns.Add("ID", typeof(int));
                _locationsTable.Columns.Add("Client", typeof(string));
                _locationsTable.Columns.Add("Véhicule", typeof(string));
                _locationsTable.Columns.Add("Date Début", typeof(DateTime));
                _locationsTable.Columns.Add("Date Fin", typeof(DateTime));
                _locationsTable.Columns.Add("Durée", typeof(int));
                _locationsTable.Columns.Add("Montant", typeof(decimal));
                _locationsTable.Columns.Add("Statut", typeof(string));

                foreach (var loc in locations)
                {
                    _locationsTable.Rows.Add(
                        loc.Id,
                        $"{loc.Client.Nom} {loc.Client.Prenom}",
                        $"{loc.Vehicule.Marque} {loc.Vehicule.Modele}",
                        loc.DateDebut,
                        loc.DateFin,
                        (loc.DateFin - loc.DateDebut).Days,
                        loc.MontantTotal,
                        loc.EstRetourne ? "Retourné" : "En cours"
                    );
                }

                dgvLocations.DataSource = _locationsTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur");
            }
        }

        private void btnNouvelle_Click(object sender, EventArgs e)
        {
            var form = new FrmNouvelleLocation();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadLocations();
            }
        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            if (dgvLocations.SelectedRows.Count > 0)
            {
                int locationId = Convert.ToInt32(dgvLocations.SelectedRows[0].Cells["ID"].Value);
                var form = new FrmLocationDetails(locationId);
                form.ShowDialog();
            }
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            if (dgvLocations.SelectedRows.Count > 0)
            {
                int locationId = Convert.ToInt32(dgvLocations.SelectedRows[0].Cells["ID"].Value);
                string statut = dgvLocations.SelectedRows[0].Cells["Statut"].Value.ToString();

                if (statut == "En cours")
                {
                    var form = new FrmRetourVehicule(locationId);
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadLocations();
                    }
                }
                else
                {
                    MessageBox.Show("Cette location est déjà retournée", "Information");
                }
            }
        }

        private void btnCalendrier_Click(object sender, EventArgs e)
        {
            var form = new FrmCalendrierLocations();
            form.ShowDialog();
        }
    }
}
