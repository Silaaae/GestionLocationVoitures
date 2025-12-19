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
    public partial class FrmTypesVehicules : Form
    {
        private TypeVehiculeRepository _typeRepo;

        public FrmTypesVehicules()
        {
            InitializeComponent();
            _typeRepo = new TypeVehiculeRepository();
            LoadTypes();
        }

        private void LoadTypes()
        {
            try
            {
                var types = _typeRepo.GetAll();
                listBoxTypes.DataSource = types;
                listBoxTypes.DisplayMember = "Nom";
                listBoxTypes.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur");
            }
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtNomType.Text))
            {
                try
                {
                    var nouveauType = new TypeVehicule
                    {
                        Nom = txtNomType.Text,
                        Description = txtDescriptionType.Text
                    };

                    _typeRepo.Add(nouveauType);
                    LoadTypes();
                    txtNomType.Clear();
                    txtDescriptionType.Clear();

                    MessageBox.Show("Type ajouté", "Succès");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur: {ex.Message}", "Erreur");
                }
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (listBoxTypes.SelectedItem != null)
            {
                var type = (TypeVehicule)listBoxTypes.SelectedItem;
                var result = MessageBox.Show($"Supprimer le type '{type.Nom}' ?",
                    "Confirmation", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        _typeRepo.Delete(type.Id);
                        LoadTypes();
                        MessageBox.Show("Type supprimé", "Succès");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erreur: {ex.Message}", "Erreur");
                    }
                }
            }
        }
    }
}
