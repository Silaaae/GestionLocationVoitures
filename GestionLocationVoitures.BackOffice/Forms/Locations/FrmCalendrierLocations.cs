using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionLocationVoitures.DAL.Repositories;
using GestionLocationVoitures.DAL.Models;

namespace GestionLocationVoitures.BackOffice.Forms.Locations
{
    public partial class FrmCalendrierLocations : Form
    {
        private LocationRepository _locationRepo;
        private DateTime _currentMonth;

        public FrmCalendrierLocations()
        {
            InitializeComponent();
            _locationRepo = new LocationRepository();
            _currentMonth = DateTime.Today;
            LoadCalendrier();
        }

        private void LoadCalendrier()
        {
            lblMoisAnnee.Text = _currentMonth.ToString("MMMM yyyy");
            flowLayoutPanel.Controls.Clear();

            try
            {
                // Charger les locations du mois
                DateTime debutMois = new DateTime(_currentMonth.Year, _currentMonth.Month, 1);
                DateTime finMois = debutMois.AddMonths(1).AddDays(-1);

                var locations = _locationRepo.GetByPeriode(debutMois, finMois);

                // Créer les jours du mois
                for (int i = 1; i <= DateTime.DaysInMonth(_currentMonth.Year, _currentMonth.Month); i++)
                {
                    DateTime date = new DateTime(_currentMonth.Year, _currentMonth.Month, i);
                    AddDayPanel(date, locations);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur");
            }
        }

        private void AddDayPanel(DateTime date, List<Location> locations)
        {
            Panel dayPanel = new Panel
            {
                Size = new Size(120, 100),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(2)
            };

            // Titre du jour
            Label lblDay = new Label
            {
                Text = date.ToString("ddd dd"),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(5, 5),
                AutoSize = true
            };
            dayPanel.Controls.Add(lblDay);

            // Locations pour ce jour
            int yPos = 25;
            foreach (var loc in locations)
            {
                if (date >= loc.DateDebut && date <= loc.DateFin)
                {
                    Label lblLocation = new Label
                    {
                        Text = $"{loc.Vehicule.Marque} - {loc.Client.Nom}",
                        Font = new Font("Segoe UI", 8),
                        Location = new Point(5, yPos),
                        AutoSize = true,
                        ForeColor = loc.EstRetourne ? Color.Gray : Color.Green
                    };
                    dayPanel.Controls.Add(lblLocation);
                    yPos += 15;
                }
            }

            flowLayoutPanel.Controls.Add(dayPanel);
        }

        private void btnMoisPrecedent_Click(object sender, EventArgs e)
        {
            _currentMonth = _currentMonth.AddMonths(-1);
            LoadCalendrier();
        }

        private void btnMoisSuivant_Click(object sender, EventArgs e)
        {
            _currentMonth = _currentMonth.AddMonths(1);
            LoadCalendrier();
        }

        private void btnAujourdhui_Click(object sender, EventArgs e)
        {
            _currentMonth = DateTime.Today;
            LoadCalendrier();
        }
    }
}
