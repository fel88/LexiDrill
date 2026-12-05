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
            comboBox1.SelectedIndex = 2;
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
                List<string> toCheck = new List<string>();
                string wordLabel = word.Name;
                if (word.Synonyms.Any())
                {
                    wordLabel += " (" + string.Join(", ", word.Synonyms) + ")";
                }
                if (comboBox1.SelectedIndex == 0)
                    toCheck.Add(wordLabel.ToLower());

                if (comboBox1.SelectedIndex == 1)
                    toCheck.Add(word.Translates[0].ToLower());

                if (comboBox1.SelectedIndex == 2)
                {
                    toCheck.Add(wordLabel.ToLower());
                    toCheck.Add(word.Translates[0].ToLower());
                }

                if (toCheck.Any() && !toCheck.Any(z => z.Contains(filter.ToLower())))
                    continue;
                               

                listView1.Items.Add(new ListViewItem([wordLabel, string.Join(", ", word.Translates)]) { Tag = word });
            }
        }


        public List<Word> Words = new List<Word>();
        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeleteSelected();
        }
        public void DeleteSelected()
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


        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Delete)
            {
                DeleteSelected();
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateList();
        }
    }
}
