using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProfessorNovo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void btn_adicionar_Click(object sender, EventArgs e)
        {
            string lista = Convert.ToString(txt_colocar.Text);

            listBox_lista.Items.Add(lista);
        }

        private void btn_tirar_Click(object sender, EventArgs e)
        {
            string lista = Convert.ToString(txt_colocar.Text);
            listBox_lista.Items.Remove(lista);
        }
    }
}
