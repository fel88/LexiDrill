using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LexiDrill
{
    public partial class mdi : Form
    {
        public mdi()
        {
            InitializeComponent();
            SingleWordDrill swd = new SingleWordDrill();
            swd.MdiParent = this;
            swd.Show();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.MdiParent = this;
            f.Show();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            SingleWordDrill swd = new SingleWordDrill();
            swd.MdiParent = this;
            swd.Show();
        }
    }
}
