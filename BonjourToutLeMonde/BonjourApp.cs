using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BonjourToutLeMonde
{
    public partial class BonjourApp : Form
    {
        public BonjourApp()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void BonjourApp_Load(object sender, EventArgs e)
        {

        }

        private void textNom_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPrenom_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBonjour_Click(object sender, EventArgs e)
        {
            string prenom = txtPrenom.Text.Trim();
            string nom = textNom.Text.Trim();

            // Vérifier si les champs sont vides
            if (prenom == "" || nom == "")
            {
                MessageBox.Show(
                    "Les champs prénom et nom ne doivent pas être vides.",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            else
            {
                MessageBox.Show(
                    "Bonjour " + prenom + " " + nom + "!",
                    "Message",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }
    }
}
