using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionLocationVoitures.DAL.Repositories;
using GestionLocationVoitures.DAL.Models;

namespace GestionLocationVoitures.BackOffice.Forms.Clients
{
    public partial class FrmClients : Form
    {
        private ClientRepository _clientRepo;
        private DataTable _clientsTable;

        public FrmClients()
        {
            InitializeComponent();
            _clientRepo = new ClientRepository();
            LoadClients();
        }

        private void LoadClients()
        {
            try
            {
                var clients = _clientRepo.GetAll();
                _clientsTable = new DataTable();

                _clientsTable.Columns.Add("ID", typeof(int));
                _clientsTable.Columns.Add("Nom", typeof(string));
                _clientsTable.Columns.Add("Prénom", typeof(string));
                _clientsTable.Columns.Add("Email", typeof(string));
                _clientsTable.Columns.Add("Téléphone", typeof(string));
                _clientsTable.Columns.Add("Adresse", typeof(string));
                _clientsTable.Columns.Add("DateInscription", typeof(DateTime));

                foreach (var client in clients)
                {
                    _clientsTable.Rows.Add(
                        client.Id,
                        client.Nom,
                        client.Prenom,
                        client.Email,
                        client.Telephone,
                        client.Adresse,
                        client.DateInscription
                    );
                }

                dgvClients.DataSource = _clientsTable;
                dgvClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement: {ex.Message}", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            var formDetails = new FrmClientDetails();
            if (formDetails.ShowDialog() == DialogResult.OK)
            {
                LoadClients(); 
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgvClients.SelectedRows.Count > 0)
            {
                int clientId = Convert.ToInt32(dgvClients.SelectedRows[0].Cells["ID"].Value);
                var formDetails = new FrmClientDetails(clientId);
                if (formDetails.ShowDialog() == DialogResult.OK)
                {
                    LoadClients();
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un client", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgvClients.SelectedRows.Count > 0)
            {
                int clientId = Convert.ToInt32(dgvClients.SelectedRows[0].Cells["ID"].Value);
                string nomClient = dgvClients.SelectedRows[0].Cells["Nom"].Value.ToString();

                var result = MessageBox.Show($"Voulez-vous vraiment supprimer le client {nomClient} ?",
                    "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        _clientRepo.Delete(clientId);
                        LoadClients();
                        MessageBox.Show("Client supprimé avec succès", "Succès",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erreur: {ex.Message}", "Erreur",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            var searchForm = new FrmClientSearch();
            if (searchForm.ShowDialog() == DialogResult.OK)
            {
                
                string critere = searchForm.CritereRecherche;
             
            }
        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtRecherche.Text) && _clientsTable != null)
            {
                string filter = string.Format("Nom LIKE '%{0}%' OR Prénom LIKE '%{0}%' OR Email LIKE '%{0}%'",
                    txtRecherche.Text);
                _clientsTable.DefaultView.RowFilter = filter;
            }
            else
            {
                _clientsTable.DefaultView.RowFilter = "";
            }
        }
    }
}
