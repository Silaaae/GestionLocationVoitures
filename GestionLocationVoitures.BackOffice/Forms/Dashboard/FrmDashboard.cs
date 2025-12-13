using System;
using System.Drawing;
using System.Windows.Forms;

namespace GestionLocationVoitures.BackOffice.Forms.Dashboard
{
    partial class FrmDashboard
    {
        private Label lblTotalClients;
        private Label lblTotalVehicules;
        private Label lblLocationsActives;
        private Label lblRevenusMois;
        private Button btnRefresh;
        private DataGridView dgvRecentLocations;
        private TableLayoutPanel layoutStats;

        private void InitializeComponent()
        {
            this.lblTotalClients = new Label();
            this.lblTotalVehicules = new Label();
            this.lblLocationsActives = new Label();
            this.lblRevenusMois = new Label();
            this.btnRefresh = new Button();
            this.dgvRecentLocations = new DataGridView();
            this.layoutStats = new TableLayoutPanel();

            this.Text = "Dashboard";
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            this.layoutStats.ColumnCount = 4;
            this.layoutStats.RowCount = 1;
            this.layoutStats.Dock = DockStyle.Top;
            this.layoutStats.Height = 100;
            this.layoutStats.Padding = new Padding(10);

            this.layoutStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.layoutStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.layoutStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.layoutStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            ConfigureStatLabel(this.lblTotalClients, "Clients\n0");
            ConfigureStatLabel(this.lblTotalVehicules, "Véhicules\n0");
            ConfigureStatLabel(this.lblLocationsActives, "Locations actives\n0");
            ConfigureStatLabel(this.lblRevenusMois, "Revenus du mois\n0 DH");

            this.layoutStats.Controls.Add(this.lblTotalClients, 0, 0);
            this.layoutStats.Controls.Add(this.lblTotalVehicules, 1, 0);
            this.layoutStats.Controls.Add(this.lblLocationsActives, 2, 0);
            this.layoutStats.Controls.Add(this.lblRevenusMois, 3, 0);

            this.btnRefresh.Text = "Actualiser";
            this.btnRefresh.Width = 120;
            this.btnRefresh.Height = 35;
            this.btnRefresh.Location = new Point(10, 120);
            this.btnRefresh.Click += BtnRefresh_Click;

            this.dgvRecentLocations.Location = new Point(10, 170);
            this.dgvRecentLocations.Width = 900;
            this.dgvRecentLocations.Height = 400;
            this.dgvRecentLocations.ReadOnly = true;
            this.dgvRecentLocations.AllowUserToAddRows = false;
            this.dgvRecentLocations.AllowUserToDeleteRows = false;
            this.dgvRecentLocations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.Controls.Add(this.dgvRecentLocations);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.layoutStats);
        }

        private void ConfigureStatLabel(Label label, string text)
        {
            label.Text = text;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleCenter;
            label.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label.BackColor = Color.FromArgb(245, 246, 250);
            label.BorderStyle = BorderStyle.FixedSingle;
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
           
            MessageBox.Show("Actualisation des données...");
        }
    }
}
