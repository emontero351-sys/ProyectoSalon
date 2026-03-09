using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoSalon
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void btncita_Click(object sender, EventArgs e)
        {
            FormCITAS f1 = new FormCITAS();
            f1.Show();

        }

        private void btndetalle_Click(object sender, EventArgs e)
        {
            FormDETALLE f2 = new FormDETALLE();
            f2.Show();

        }

        private void btnempleado_Click(object sender, EventArgs e)
        {
            FormEMPLEADO f3 = new FormEMPLEADO();
            f3.Show();
        }
    }
}
