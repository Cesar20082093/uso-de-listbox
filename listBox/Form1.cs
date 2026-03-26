using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace listBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbContinente.Items.Add("América");
            cmbContinente.Items.Add("Europa");
            cmbContinente.Items.Add("Asia");
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cmbContinente.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un continente",
                    "Uso de Listbox");
                return;
            }
            lstPais.Items.Clear();
            switch (cmbContinente.SelectedItem.ToString())
            {
                case "América":
                    lstPais.Items.Add("Honduras");
                    lstPais.Items.Add("Brasil");
                    lstPais.Items.Add("Canada");
                    break;

                case "Europa":
                    lstPais.Items.Add("España");
                    lstPais.Items.Add("Italia");
                    lstPais.Items.Add("Suiza");
                    break;

                case "Asia":
                    lstPais.Items.Add("Japón");
                    lstPais.Items.Add("China");
                    lstPais.Items.Add("India");
                    break;
            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {

            if (lstPais.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un país",
                    "Uso de Listbox");
                return;
            }
            string pais = lstPais.SelectedItem.ToString();
            lstLista.Items.Add(pais);
            lstPais.Items.Remove(pais);
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (lstLista.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un país",
                    "Uso de Listbox");
                return;
            }
            string pais = lstLista.SelectedItem.ToString();
            lstLista.Items.Remove(pais);
        }
    }
}
