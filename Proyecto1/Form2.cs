using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void medicamentosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Evita abrir dos copias
            foreach (Form f in this.MdiChildren)
            {
                if (f is Form1)
                {
                    f.Activate();
                    return;
                }
            }

            Form1 frm = new Form1();
            frm.MdiParent = this;
            frm.Show();
        }
            
        private void menu1ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void laboratoriosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f is Form3)
                {
                    f.Activate();
                    return;
                }
            }

            Form3 frm = new Form3();
            frm.MdiParent = this;
            frm.Show();
        }
    }
}
