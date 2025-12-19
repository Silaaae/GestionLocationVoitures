using System;

namespace GestionLocationVoitures.DAL.Models
{
    public class Client
    {
        public int IdClient { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string MotDePasse { get; set; }
        public string Telephone { get; set; }
        public string Adresse { get; set; }
        public string Ville { get; set; }
        public string CodePostal { get; set; }
        public string NumeroPermis { get; set; }
        public DateTime DateNaissance { get; set; }
        public DateTime DateInscription { get; set; }
        public bool Actif { get; set; }

        // Lecture seule pour affichage complet
        public string NomComplet => $"{Nom} {Prenom}";
    }
}
