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
    public partial class WordsListDialog : Form
    {
        public WordsListDialog()
        {
            InitializeComponent();
        }

        public void Init(IReadOnlyList<Word> words)
        {
            Words = words.ToList();
            UpdateList();
        }

        public void UpdateList()
        {
            listView1.Items.Clear();
            foreach (var word in Words)
            {
                if (!word.Name.ToLower().Contains(filter.ToLower()))
                    continue;

                listView1.Items.Add(new ListViewItem([word.Name, word.Translates[0]]) { Tag = word });
            }
        }


        public List<Word> Words = new List<Word>();
        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < listView1.SelectedItems.Count; i++)
            {
                var w = listView1.SelectedItems[i].Tag as Word;
                Words.Remove(w);
            }
            UpdateList();
        }

        string filter = "";
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            filter = textBox1.Text;
            UpdateList();
        }
    }
}
