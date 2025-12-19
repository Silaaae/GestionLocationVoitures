using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionLocationVoitures.BackOffice.Forms.Clients
{
    public partial class FrmClientSearch : Form
    {
        public string CritereRecherche { get; private set; }

        public FrmClientSearch()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // Construire le critère de recherche
            string critere = "";

            if (!string.IsNullOrWhiteSpace(txtNom.Text))
                critere += $"Nom LIKE '%{txtNom.Text}%' AND ";

            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
                critere += $"Email LIKE '%{txtEmail.Text}%' AND ";

            if (!string.IsNullOrWhiteSpace(txtTelephone.Text))
                critere += $"Telephone LIKE '%{txtTelephone.Text}%' AND ";

            if (critere.Length > 0)
                critere = critere.Substring(0, critere.Length - 5); // Enlever le dernier " AND "

            CritereRecherche = critere;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
