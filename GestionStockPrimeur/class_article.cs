using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace GestionStockPrimeur
{
    public class class_article
    {
        int id_article;
        string nom;
        string type;
        float prix_unitaire;
        int quantite_stock;
        int id_fournisseur;

        // Constructeurs
        public class_article(int id_article, string nom, string type, float prix_unitaire, int quantite_stock, int id_fournisseur)
        {
            this.id_article = id_article;
            this.nom = nom;
            this.type = type;
            this.prix_unitaire = prix_unitaire;
            this.quantite_stock = quantite_stock;
            this.id_fournisseur = id_fournisseur;
        }

        // Getters
        public int Getidentifiant()
        {
            return this.id_article;
        }
        public string Getnom()
        {
            return this.nom;
        }
        public string Gettype()
        {
            return this.type;
        }
        public float Getprix_unitaire()
        {
            return this.prix_unitaire;
        }
        public int Getquantite_stock()
        {
            return this.quantite_stock;
        }
        public int Getid_fournisseur()
        {
            return this.id_fournisseur;
        }


        public void Setid_article(int id_article)
        {
            this.id_article = id_article;
        }
        public void Setnom(string nom)
        {
            this.nom = nom;
        }
        public void Settype(string type)
        {
            this.type = type;
        }
        public void Setprix_unitaire(float prix_unitaire)
        {
            this.prix_unitaire = prix_unitaire;
        }
        public void Setquantite_stock(int quantite_stock)
        {
            this.quantite_stock = quantite_stock;
        }
        public void Setid_fournisseur(int id_fournisseur)
        {
            this.id_fournisseur = id_fournisseur;
        }
    }
}
