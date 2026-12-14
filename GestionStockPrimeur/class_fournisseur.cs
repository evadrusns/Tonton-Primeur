using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace GestionStockPrimeur
{
    public class class_fournisseur
    {
        int id_fournisseur;
        string nom;
        string telephone;
        string email;
        string adresse;
    
        // Constructeurs
        public class_fournisseur(int id_fournisseur, string nom, string telephone, string email, string adresse)
        {
            this.id_fournisseur = id_fournisseur;
            this.nom = nom;
            this.telephone = telephone;
            this.email = email;
            this.adresse = adresse;
        }

        // Getters
        public int Getid_fournisseur()
        {
            return this.id_fournisseur;
        }
        public string Getnom()
        {
            return this.nom;
        }
        public string Gettelephone()
        {
            return this.telephone;
        }
        public string Getemail()
        {
            return this.email;
        }
        public string Getadresse()
        {
            return this.adresse;
        }

        //Setter
        public void Setid_fournisseur(int id_fournisseur)
        {
            this.id_fournisseur = id_fournisseur;
        }
        public void Setnom(string nom)
        {
            this.nom = nom;
        }
        public void Settelephone (string telephone)
        {
            this.telephone = telephone;
        }
        public void Setadressemail(string email)
        {
            this.email = email;
        }
        public void Setadresse(string adresse)
        {
            this.adresse = adresse;
        }


    }
}
