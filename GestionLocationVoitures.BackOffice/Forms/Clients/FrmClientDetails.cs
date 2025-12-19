using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionLocationVoitures.DAL.Repositories;
using GestionLocationVoitures.DAL.Models;

namespace GestionLocationVoitures.BackOffice.Forms.Clients
{
    public partial class FrmClientDetails : Form
    {
        private ClientRepository _clientRepo;
        private Client _client;
        private bool _isEditMode;
        private int _clientId;

        public FrmClientDetails() // Mode ajout
        {
            InitializeComponent();
            _clientRepo = new ClientRepository();
            _isEditMode = false;
            this.Text = "Nouveau Client";
        }

        public FrmClientDetails(int clientId) // Mode modification
        {
            InitializeComponent();
            _clientRepo = new ClientRepository();
            _clientId = clientId;
            _isEditMode = true;
            this.Text = "Modifier Client";
            LoadClientData();
        }

        private void LoadClientData()
        {
            try
            {
                _client = _clientRepo.GetById(_clientId);
                if (_client != null)
                {
                    txtNom.Text = _client.Nom;
                    txtPrenom.Text = _client.Prenom;
                    txtEmail.Text = _client.Email;
                    txtTelephone.Text = _client.Telephone;
                    txtAdresse.Text = _client.Adresse;
                    dtpDateInscription.Value = _client.DateInscription;
                    txtPermis.Text = _client.NumeroPermis;
                    txtCNI.Text = _client.NumeroCNI;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                MessageBox.Show("Le nom est obligatoire", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNom.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("L'email est obligatoire", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            // Validation email format
            try
            {
                var addr = new System.Net.Mail.MailAddress(txtEmail.Text);
                if (addr.Address != txtEmail.Text)
                {
                    MessageBox.Show("Format d'email invalide", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
            catch
            {
                MessageBox.Show("Format d'email invalide", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                if (_isEditMode)
                {
                    // Mettre à jour
                    _client.Nom = txtNom.Text;
                    _client.Prenom = txtPrenom.Text;
                    _client.Email = txtEmail.Text;
                    _client.Telephone = txtTelephone.Text;
                    _client.Adresse = txtAdresse.Text;
                    _client.NumeroPermis = txtPermis.Text;
                    _client.NumeroCNI = txtCNI.Text;

                    _clientRepo.Update(_client);
                    MessageBox.Show("Client mis à jour avec succès", "Succès",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Ajouter
                    var nouveauClient = new Client
                    {
                        Nom = txtNom.Text,
                        Prenom = txtPrenom.Text,
                        Email = txtEmail.Text,
                        Telephone = txtTelephone.Text,
                        Adresse = txtAdresse.Text,
                        DateInscription = DateTime.Now,
                        NumeroPermis = txtPermis.Text,
                        NumeroCNI = txtCNI.Text,
                        EstActif = true
                    };

                    _clientRepo.Add(nouveauClient);
                    MessageBox.Show("Client ajouté avec succès", "Succès",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
