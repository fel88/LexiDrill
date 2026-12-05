using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Transcriber;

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

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            var d = AutoDialog.DialogHelpers.StartDialog();
            d.CellStep += 20;

            var ggufPath = d.AddString("GGUF path", Configs.GGUFPath);
            var transcribeEnabled = d.AddBool("Auto transcribing", Configs.AutoTranscribing);
            var runtimeTranscribing = d.AddBool("Runtime transcribing", Configs.RuntimeTranscribing);
            var runtimeSlicing = d.AddBool("Runtime slicing", Configs.RuntimeSlicing);

            if (!d.ShowDialog())
                return;

            Configs.GGUFPath = ggufPath.Value;
            Configs.AutoTranscribing = transcribeEnabled.Value;
            Configs.RuntimeTranscribing = runtimeTranscribing.Value;
            Configs.RuntimeSlicing = runtimeSlicing.Value;
            SaveConfig();
        }

        public void SaveConfig()
        {
            XElement root = new XElement("root");
            root.Add(new XElement("setting", new XAttribute("name", "ggufPath"), new XCData(Configs.GGUFPath)));
            root.Add(new XElement("setting", new XAttribute("name", "autoTranscribing"), Configs.AutoTranscribing));
            root.Add(new XElement("setting", new XAttribute("name", "runtimeTranscribing"), Configs.RuntimeTranscribing));
            root.Add(new XElement("setting", new XAttribute("name", "runtimeSlicing"), Configs.RuntimeSlicing));
            File.WriteAllText("config.xml", root.ToString());
        }

    }
}
