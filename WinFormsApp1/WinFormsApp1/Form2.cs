using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            var ps = new ProcessStartInfo("https://web.seducoahuila.gob.mx/biblioweb/upload/J.R.R.%20Tolkien%20La%20Comunidad%20del%20anillo%20I.pdf")
            {
                UseShellExecute = true,
                Verb = "open"
            };
            Process.Start(ps);

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            var ps = new ProcessStartInfo("https://cvc.cervantes.es/literatura/lee/coleccion/pdf/quijote.pdf")
            {
                UseShellExecute = true,
                Verb = "open"
            };
            Process.Start(ps);
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            var ps = new ProcessStartInfo("https://proassetspdlcom.cdnstatics2.com/usuaris/libros_contenido/arxius/40/39901_Metro_2035.pdf")
            {
                UseShellExecute = true,
                Verb = "open"
            };
            Process.Start(ps);

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            var ps = new ProcessStartInfo("https://biblioteca-digital.universidadcolumbia.edu.mx/acervo/LITERATURA/Harry_Potter_y_la_Piedra_Filosofal-J_K_Rowling.pdf")
            {
                UseShellExecute = true,
                Verb = "open"
            };
            Process.Start(ps);
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            var ps = new ProcessStartInfo("https://web.seducoahuila.gob.mx/biblioweb/upload/J.R.R.%20Tolkien%20La%20Comunidad%20del%20anillo%20I.pdf")
            {
                UseShellExecute = true,
                Verb = "open"
            };
            Process.Start(ps);

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            var ps = new ProcessStartInfo("https://www.mendoza.edu.ar/wp-content/uploads/2020/04/La-Odisea-de-Homero.pdf")
            {
                UseShellExecute = true,
                Verb = "open"
            };
            Process.Start(ps);

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            var ps = new ProcessStartInfo("https://www.philosophia.cl/biblioteca/orwell/1984.pdf")
            {
                UseShellExecute = true,
                Verb = "open"
            };
            Process.Start(ps);
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            var ps = new ProcessStartInfo("https://proassets.planetadelibros.com.ar/usuaris/libros_contenido/arxius/29/28882_EL%20RUBIUS-El%20libro%20troll.pdf")
            {
                UseShellExecute = true,
                Verb = "open"
            };
            Process.Start(ps);
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            var ps = new ProcessStartInfo("https://tavapy.gov.py/biblioteca/wp-content/uploads/2023/01/McCarthyC-Meridiano-de-sangre.pdf")
            {
                UseShellExecute = true,
                Verb = "open"
            };
            Process.Start(ps);
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            var ps = new ProcessStartInfo("https://www.secst.cl/upfiles/documentos/19072016_1207am_578dc39115fe9.pdf")
            {
                UseShellExecute = true,
                Verb = "open"
            };
            Process.Start(ps);
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            var ps = new ProcessStartInfo("https://www.secst.cl/upfiles/documentos/29082016_1042am_57c465f3719b0.pdf")
            {
                UseShellExecute = true,
                Verb = "open"
            };
            Process.Start(ps);
        }
    }
}
