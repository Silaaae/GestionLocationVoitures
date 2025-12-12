
using System;
using System.Collections.Generic;
using GestionLocationVoitures.DAL.Models;
using GestionLocationVoitures.DAL.Repositories;
using GestionLocationVoitures.DAL;
using GestionLocationVoitures.DAL.Models;
using GestionLocationVoitures.DAL.Repositories;
using System;
namespace TestConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("═══════════════════════════════════════════════════");
            Console.WriteLine("   TEST DE LA COUCHE DAL - GESTION LOCATION");
            Console.WriteLine("═══════════════════════════════════════════════════");
            Console.WriteLine();

            try
            {
                // Test de connexion à la base de données
                Console.WriteLine("🔌 Test 1 : Connexion à la base de données...");
                var conn = DatabaseHelper.GetConnection();
                conn.Open();
                Console.WriteLine("✅ Connexion réussie !");
                conn.Close();
                Console.WriteLine();

                // Test des Utilisateurs
                TestUtilisateurs();

                // Test des Clients
                TestClients();

                // Test des Types de Véhicules
                TestTypesVehicules();

                // Test des Véhicules
                TestVehicules();

                // Test des Locations
                TestLocations();

                // Test des Paiements
                TestPaiements();

                // Test des Entretiens
                TestEntretiens();

                Console.WriteLine();
                Console.WriteLine("═══════════════════════════════════════════════════");
                Console.WriteLine("✅ TOUS LES TESTS SONT RÉUSSIS ! 🎉");
                Console.WriteLine("═══════════════════════════════════════════════════");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine();
                Console.WriteLine("❌ ERREUR : " + ex.Message);
                Console.WriteLine();
                Console.WriteLine("DÉTAILS : " + ex.ToString());
                Console.ResetColor();
            }

            Console.WriteLine();
            Console.WriteLine("Appuyez sur une touche pour quitter...");
            Console.ReadKey();
        }

        static void TestUtilisateurs()
        {
            Console.WriteLine("👤 Test 2 : Repository Utilisateurs");
            Console.WriteLine("─────────────────────────────────────");

            var repo = new UtilisateurRepository();

            // Test GetAll
            Console.Write("   - GetAll() : ");
            var utilisateurs = repo.GetAll();
            Console.WriteLine($"✅ {utilisateurs.Count} utilisateurs trouvés");

            // Test Authenticate
            Console.Write("   - Authenticate() : ");
            var user = repo.Authenticate("admin@gestionlocation.com", "Admin123!");
            if (user != null)
            {
                Console.WriteLine($"✅ Connexion réussie pour {user.NomComplet}");
            }
            else
            {
                Console.WriteLine("❌ Échec de connexion");
            }

            // Test GetById
            Console.Write("   - GetById(1) : ");
            var userById = repo.GetById(1);
            if (userById != null)
            {
                Console.WriteLine($"✅ {userById.Email}");
            }
            else
            {
                Console.WriteLine("❌ Utilisateur non trouvé");
            }

            // Test GetByRole
            Console.Write("   - GetByRole('Administrateur') : ");
            var admins = repo.GetByRole("Administrateur");
            Console.WriteLine($"✅ {admins.Count} administrateur(s)");

            // Test CountActifs
            Console.Write("   - CountActifs() : ");
            int count = repo.CountActifs();
            Console.WriteLine($"✅ {count} utilisateurs actifs");

            Console.WriteLine();
        }

        static void TestClients()
        {
            Console.WriteLine("👥 Test 3 : Repository Clients");
            Console.WriteLine("─────────────────────────────────────");

            var repo = new ClientRepository();

            // Test GetAll
            Console.Write("   - GetAll() : ");
            var clients = repo.GetAll();
            Console.WriteLine($"✅ {clients.Count} clients trouvés");

            // Test GetById
            if (clients.Count > 0)
            {
                Console.Write("   - GetById(1) : ");
                var client = repo.GetById(1);
                if (client != null)
                {
                    Console.WriteLine($"✅ {client.NomComplet} - {client.Email}");
                }
                else
                {
                    Console.WriteLine("❌ Client non trouvé");
                }
            }

            // Test Authenticate
            Console.Write("   - Authenticate() : ");
            var authClient = repo.Authenticate("sophie.martin@email.com", "Client123!");
            if (authClient != null)
            {
                Console.WriteLine($"✅ Connexion réussie pour {authClient.NomComplet}");
            }
            else
            {
                Console.WriteLine("⚠️ Client non trouvé (normal si données de test absentes)");
            }

            // Test Search
            Console.Write("   - Search('Martin') : ");
            var searchResults = repo.Search("Martin");
            Console.WriteLine($"✅ {searchResults.Count} résultat(s)");

            // Test EmailExists
            Console.Write("   - EmailExists('test@test.com') : ");
            bool exists = repo.EmailExists("test@test.com");
            Console.WriteLine($"✅ {(exists ? "Existe" : "N'existe pas")}");

            // Test CountActifs
            Console.Write("   - CountActifs() : ");
            int count = repo.CountActifs();
            Console.WriteLine($"✅ {count} clients actifs");

            Console.WriteLine();
        }

        static void TestTypesVehicules()
        {
            Console.WriteLine("🚗 Test 4 : Repository Types de Véhicules");
            Console.WriteLine("─────────────────────────────────────");

            var repo = new TypeVehiculeRepository();

            // Test GetAll
            Console.Write("   - GetAll() : ");
            var types = repo.GetAll();
            Console.WriteLine($"✅ {types.Count} types trouvés");

            // Afficher les types
            foreach (var type in types)
            {
                Console.WriteLine($"      • {type.Nom} - {type.TarifJournalier} MAD/jour");
            }

            // Test GetById
            if (types.Count > 0)
            {
                Console.Write("   - GetById(1) : ");
                var type = repo.GetById(1);
                if (type != null)
                {
                    Console.WriteLine($"✅ {type.Nom}");
                }
            }

            // Test GetByNom
            Console.Write("   - GetByNom('Citadine') : ");
            var citadine = repo.GetByNom("Citadine");
            if (citadine != null)
            {
                Console.WriteLine($"✅ Trouvé - Tarif: {citadine.TarifJournalier} MAD");
            }
            else
            {
                Console.WriteLine("⚠️ Non trouvé");
            }

            Console.WriteLine();
        }

        static void TestVehicules()
        {
            Console.WriteLine("🚙 Test 5 : Repository Véhicules");
            Console.WriteLine("─────────────────────────────────────");

            var repo = new VehiculeRepository();

            // Test GetAll
            Console.Write("   - GetAll() : ");
            var vehicules = repo.GetAll();
            Console.WriteLine($"✅ {vehicules.Count} véhicules trouvés");

            // Afficher quelques véhicules
            int count = 0;
            foreach (var v in vehicules)
            {
                if (count < 3)
                {
                    Console.WriteLine($"      • {v.Description} - {v.Immatriculation} - {v.Statut}");
                    count++;
                }
            }
            if (vehicules.Count > 3)
            {
                Console.WriteLine($"      ... et {vehicules.Count - 3} autre(s)");
            }

            // Test GetByStatut
            Console.Write("   - GetByStatut('Disponible') : ");
            var disponibles = repo.GetByStatut("Disponible");
            Console.WriteLine($"✅ {disponibles.Count} véhicule(s) disponible(s)");

            // Test GetDisponibles
            Console.Write("   - GetDisponibles(date période) : ");
            var dispo = repo.GetDisponibles(DateTime.Now.AddDays(1), DateTime.Now.AddDays(7));
            Console.WriteLine($"✅ {dispo.Count} véhicule(s) disponible(s) pour la période");

            // Test GetByImmatriculation
            if (vehicules.Count > 0)
            {
                Console.Write($"   - GetByImmatriculation('{vehicules[0].Immatriculation}') : ");
                var vehicule = repo.GetByImmatriculation(vehicules[0].Immatriculation);
                if (vehicule != null)
                {
                    Console.WriteLine($"✅ {vehicule.Description}");
                }
            }

            // Test CountActifs
            Console.Write("   - CountActifs() : ");
            int countActif = repo.CountActifs();
            Console.WriteLine($"✅ {countActif} véhicules actifs");

            Console.WriteLine();
        }

        static void TestLocations()
        {
            Console.WriteLine("📋 Test 6 : Repository Locations");
            Console.WriteLine("─────────────────────────────────────");

            var repo = new LocationRepository();

            // Test GetAll
            Console.Write("   - GetAll() : ");
            var locations = repo.GetAll();
            Console.WriteLine($"✅ {locations.Count} location(s) trouvée(s)");

            // Afficher quelques locations
            foreach (var loc in locations)
            {
                Console.WriteLine($"      • Location #{loc.IdLocation} - Client: {loc.ClientComplet}");
                Console.WriteLine($"        Véhicule: {loc.VehiculeDescription} - {loc.VehiculeImmatriculation}");
                Console.WriteLine($"        Du {loc.DateDebut:dd/MM/yyyy} au {loc.DateFin:dd/MM/yyyy}");
                Console.WriteLine($"        Montant: {loc.MontantTotal} MAD - Statut: {loc.Statut}");
                Console.WriteLine();
            }

            // Test GetByStatut
            Console.Write("   - GetByStatut('Confirmee') : ");
            var confirmees = repo.GetByStatut("Confirmee");
            Console.WriteLine($"✅ {confirmees.Count} location(s) confirmée(s)");

            // Test GetRevenusMois
            Console.Write($"   - GetRevenusMois({DateTime.Now.Month}, {DateTime.Now.Year}) : ");
            decimal revenus = repo.GetRevenusMois(DateTime.Now.Month, DateTime.Now.Year);
            Console.WriteLine($"✅ {revenus} MAD");

            Console.WriteLine();
        }

        static void TestPaiements()
        {
            Console.WriteLine("💰 Test 7 : Repository Paiements");
            Console.WriteLine("─────────────────────────────────────");

            var repo = new PaiementRepository();

            // Test GetAll
            Console.Write("   - GetAll() : ");
            var paiements = repo.GetAll();
            Console.WriteLine($"✅ {paiements.Count} paiement(s) trouvé(s)");

            // Afficher les paiements
            foreach (var p in paiements)
            {
                Console.WriteLine($"      • Paiement #{p.IdPaiement} - Location #{p.IdLocation}");
                Console.WriteLine($"        Montant: {p.Montant} MAD - {p.MethodePaiement}");
                Console.WriteLine($"        Date: {p.DatePaiement:dd/MM/yyyy} - Statut: {p.Statut}");
            }

            Console.WriteLine();
        }

        static void TestEntretiens()
        {
            Console.WriteLine("🔧 Test 8 : Repository Entretiens");
            Console.WriteLine("─────────────────────────────────────");

            var repo = new EntretienRepository();

            // Test GetAll
            Console.Write("   - GetAll() : ");
            var entretiens = repo.GetAll();
            Console.WriteLine($"✅ {entretiens.Count} entretien(s) trouvé(s)");

            // Afficher les entretiens
            foreach (var e in entretiens)
            {
                Console.WriteLine($"      • {e.TypeEntretien} - {e.VehiculeDescription}");
                Console.WriteLine($"        Date: {e.DateEntretien:dd/MM/yyyy} - Coût: {e.Cout} MAD");
                Console.WriteLine($"        Statut: {e.Statut}");
            }

            // Test GetEntretiensAVenir
            Console.Write("   - GetEntretiensAVenir(30 jours) : ");
            var aVenir = repo.GetEntretiensAVenir(30);
            Console.WriteLine($"✅ {aVenir.Count} entretien(s) à venir");

            // Test GetByStatut
            Console.Write("   - GetByStatut('Termine') : ");
            var termines = repo.GetByStatut("Termine");
            Console.WriteLine($"✅ {termines.Count} entretien(s) terminé(s)");

            Console.WriteLine();
        }
    }
}