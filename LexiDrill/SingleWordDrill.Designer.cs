namespace LexiDrill
{
    partial class SingleWordDrill
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolStrip1 = new ToolStrip();
            toolStripDropDownButton1 = new ToolStripDropDownButton();
            singleWordsToolStripMenuItem = new ToolStripMenuItem();
            fruitsAndVegetables100WordsToolStripMenuItem = new ToolStripMenuItem();
            cookingVocabulary100ЦщквыToolStripMenuItem = new ToolStripMenuItem();
            invertedCollocations100CollocationsToolStripMenuItem = new ToolStripMenuItem();
            prepositionsToolStripMenuItem = new ToolStripMenuItem();
            articlesToolStripMenuItem = new ToolStripMenuItem();
            toolStripButton1 = new ToolStripButton();
            toolStripButton2 = new ToolStripButton();
            toolStripButton3 = new ToolStripButton();
            toolStripButton4 = new ToolStripButton();
            toolStripButton5 = new ToolStripButton();
            toolStripButton6 = new ToolStripButton();
            toolStripButton7 = new ToolStripButton();
            label2 = new Label();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            toolStripStatusLabel4 = new ToolStripStatusLabel();
            toolStripStatusLabel3 = new ToolStripStatusLabel();
            timer1 = new System.Windows.Forms.Timer(components);
            listView1 = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            richTextBox1 = new RichTextBox();
            label3 = new Label();
            toolStripButton8 = new ToolStripButton();
            toolStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripDropDownButton1, toolStripButton1, toolStripButton2, toolStripButton3, toolStripButton4, toolStripButton5, toolStripButton6, toolStripButton7, toolStripButton8 });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(838, 25);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripDropDownButton1
            // 
            toolStripDropDownButton1.DropDownItems.AddRange(new ToolStripItem[] { singleWordsToolStripMenuItem, fruitsAndVegetables100WordsToolStripMenuItem, cookingVocabulary100ЦщквыToolStripMenuItem, invertedCollocations100CollocationsToolStripMenuItem, prepositionsToolStripMenuItem, articlesToolStripMenuItem });
            toolStripDropDownButton1.Image = Properties.Resources.book_open_text;
            toolStripDropDownButton1.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton1.Name = "toolStripDropDownButton1";
            toolStripDropDownButton1.Size = new Size(74, 22);
            toolStripDropDownButton1.Text = "dataset";
            // 
            // singleWordsToolStripMenuItem
            // 
            singleWordsToolStripMenuItem.Name = "singleWordsToolStripMenuItem";
            singleWordsToolStripMenuItem.Size = new Size(259, 22);
            singleWordsToolStripMenuItem.Text = "single words B2 (200 words)";
            singleWordsToolStripMenuItem.Click += singleWordsToolStripMenuItem_Click;
            // 
            // fruitsAndVegetables100WordsToolStripMenuItem
            // 
            fruitsAndVegetables100WordsToolStripMenuItem.Name = "fruitsAndVegetables100WordsToolStripMenuItem";
            fruitsAndVegetables100WordsToolStripMenuItem.Size = new Size(259, 22);
            fruitsAndVegetables100WordsToolStripMenuItem.Text = "food (100+ words)";
            fruitsAndVegetables100WordsToolStripMenuItem.Click += fruitsAndVegetables100WordsToolStripMenuItem_Click;
            // 
            // cookingVocabulary100ЦщквыToolStripMenuItem
            // 
            cookingVocabulary100ЦщквыToolStripMenuItem.Name = "cookingVocabulary100ЦщквыToolStripMenuItem";
            cookingVocabulary100ЦщквыToolStripMenuItem.Size = new Size(259, 22);
            cookingVocabulary100ЦщквыToolStripMenuItem.Text = "cooking vocabulary (100 words)";
            cookingVocabulary100ЦщквыToolStripMenuItem.Click += cookingVocabulary100ЦщквыToolStripMenuItem_Click;
            // 
            // invertedCollocations100CollocationsToolStripMenuItem
            // 
            invertedCollocations100CollocationsToolStripMenuItem.Name = "invertedCollocations100CollocationsToolStripMenuItem";
            invertedCollocations100CollocationsToolStripMenuItem.Size = new Size(259, 22);
            invertedCollocations100CollocationsToolStripMenuItem.Text = "inverted collocations (100 samples)";
            invertedCollocations100CollocationsToolStripMenuItem.Click += invertedCollocations100CollocationsToolStripMenuItem_Click;
            // 
            // prepositionsToolStripMenuItem
            // 
            prepositionsToolStripMenuItem.Name = "prepositionsToolStripMenuItem";
            prepositionsToolStripMenuItem.Size = new Size(259, 22);
            prepositionsToolStripMenuItem.Text = "prepositions";
            prepositionsToolStripMenuItem.Click += prepositionsToolStripMenuItem_Click;
            // 
            // articlesToolStripMenuItem
            // 
            articlesToolStripMenuItem.Name = "articlesToolStripMenuItem";
            articlesToolStripMenuItem.Size = new Size(259, 22);
            articlesToolStripMenuItem.Text = "articles";
            articlesToolStripMenuItem.Click += articlesToolStripMenuItem_Click;
            // 
            // toolStripButton1
            // 
            toolStripButton1.Image = Properties.Resources.disc_blue;
            toolStripButton1.ImageTransparentColor = Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new Size(91, 22);
            toolStripButton1.Text = "load dataset";
            toolStripButton1.Click += toolStripButton1_Click;
            // 
            // toolStripButton2
            // 
            toolStripButton2.Image = Properties.Resources.flag_green;
            toolStripButton2.ImageTransparentColor = Color.Magenta;
            toolStripButton2.Name = "toolStripButton2";
            toolStripButton2.Size = new Size(50, 22);
            toolStripButton2.Text = "start";
            toolStripButton2.Click += toolStripButton2_Click;
            // 
            // toolStripButton3
            // 
            toolStripButton3.Image = Properties.Resources.flag_checker;
            toolStripButton3.ImageTransparentColor = Color.Magenta;
            toolStripButton3.Name = "toolStripButton3";
            toolStripButton3.Size = new Size(50, 22);
            toolStripButton3.Text = "stop";
            toolStripButton3.Click += toolStripButton3_Click;
            // 
            // toolStripButton4
            // 
            toolStripButton4.Image = Properties.Resources.eraser;
            toolStripButton4.ImageTransparentColor = Color.Magenta;
            toolStripButton4.Name = "toolStripButton4";
            toolStripButton4.Size = new Size(74, 22);
            toolStripButton4.Text = "reset stat";
            toolStripButton4.Click += toolStripButton4_Click_1;
            // 
            // toolStripButton5
            // 
            toolStripButton5.Image = Properties.Resources.eye;
            toolStripButton5.ImageTransparentColor = Color.Magenta;
            toolStripButton5.Name = "toolStripButton5";
            toolStripButton5.Size = new Size(81, 22);
            toolStripButton5.Text = "List visible";
            toolStripButton5.Click += toolStripButton5_Click;
            // 
            // toolStripButton6
            // 
            toolStripButton6.Alignment = ToolStripItemAlignment.Right;
            toolStripButton6.Image = Properties.Resources.gear;
            toolStripButton6.ImageTransparentColor = Color.Magenta;
            toolStripButton6.Name = "toolStripButton6";
            toolStripButton6.Size = new Size(68, 22);
            toolStripButton6.Text = "settings";
            toolStripButton6.Click += toolStripButton6_Click;
            // 
            // toolStripButton7
            // 
            toolStripButton7.Image = Properties.Resources.edit_language;
            toolStripButton7.ImageTransparentColor = Color.Magenta;
            toolStripButton7.Name = "toolStripButton7";
            toolStripButton7.Size = new Size(59, 22);
            toolStripButton7.Text = "words";
            toolStripButton7.Click += toolStripButton7_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(566, 10);
            label2.Name = "label2";
            label2.Size = new Size(44, 15);
            label2.TabIndex = 2;
            label2.Text = "Scores:";
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, toolStripStatusLabel2, toolStripStatusLabel4, toolStripStatusLabel3 });
            statusStrip1.Location = new Point(0, 285);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(838, 22);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(0, 17);
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(681, 17);
            toolStripStatusLabel2.Spring = true;
            // 
            // toolStripStatusLabel4
            // 
            toolStripStatusLabel4.Name = "toolStripStatusLabel4";
            toolStripStatusLabel4.Size = new Size(66, 17);
            toolStripStatusLabel4.Text = "Best streak:";
            // 
            // toolStripStatusLabel3
            // 
            toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            toolStripStatusLabel3.Size = new Size(76, 17);
            toolStripStatusLabel3.Text = "Session time:";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 10;
            timer1.Tick += timer1_Tick;
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5 });
            listView1.Dock = DockStyle.Fill;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(3, 89);
            listView1.Name = "listView1";
            listView1.Size = new Size(832, 168);
            listView1.TabIndex = 4;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Correct";
            columnHeader1.Width = 120;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Your answer";
            columnHeader2.Width = 120;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Translations";
            columnHeader3.Width = 360;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Time, ms";
            columnHeader4.Width = 120;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Statistic";
            columnHeader5.Width = 120;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Controls.Add(listView1, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 25);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 66.6666641F));
            tableLayoutPanel1.Size = new Size(838, 260);
            tableLayoutPanel1.TabIndex = 5;
            // 
            // panel1
            // 
            panel1.Controls.Add(richTextBox1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(832, 80);
            panel1.TabIndex = 0;
            // 
            // richTextBox1
            // 
            richTextBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            richTextBox1.BackColor = SystemColors.Control;
            richTextBox1.BorderStyle = BorderStyle.None;
            richTextBox1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            richTextBox1.Location = new Point(9, 28);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.ReadOnly = true;
            richTextBox1.Size = new Size(814, 52);
            richTextBox1.TabIndex = 4;
            richTextBox1.TabStop = false;
            richTextBox1.Text = "";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(379, 10);
            label3.Name = "label3";
            label3.Size = new Size(96, 15);
            label3.TabIndex = 3;
            label3.Text = "Median reaction:";
            // 
            // toolStripButton8
            // 
            toolStripButton8.Image = Properties.Resources.disk;
            toolStripButton8.ImageTransparentColor = Color.Magenta;
            toolStripButton8.Name = "toolStripButton8";
            toolStripButton8.Size = new Size(91, 22);
            toolStripButton8.Text = "save dataset";
            toolStripButton8.Click += toolStripButton8_Click;
            // 
            // SingleWordDrill
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(838, 307);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(statusStrip1);
            Controls.Add(toolStrip1);
            Name = "SingleWordDrill";
            Text = "Words Drill";
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ToolStrip toolStrip1;
        private ToolStripButton toolStripButton1;
        private ToolStripButton toolStripButton2;
        private Label label2;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.Timer timer1;
        private ListView listView1;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private ToolStripButton toolStripButton3;
        private ColumnHeader columnHeader4;
        private ToolStripDropDownButton toolStripDropDownButton1;
        private ToolStripMenuItem singleWordsToolStripMenuItem;
        private ToolStripMenuItem fruitsAndVegetables100WordsToolStripMenuItem;
        private ToolStripButton toolStripButton4;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private ToolStripStatusLabel toolStripStatusLabel3;
        private ToolStripStatusLabel toolStripStatusLabel4;
        private ToolStripMenuItem cookingVocabulary100ЦщквыToolStripMenuItem;
        private Label label3;
        private ToolStripButton toolStripButton5;
        private ToolStripMenuItem invertedCollocations100CollocationsToolStripMenuItem;
        private ToolStripMenuItem prepositionsToolStripMenuItem;
        private ToolStripMenuItem articlesToolStripMenuItem;
        private RichTextBox richTextBox1;
        private ToolStripButton toolStripButton6;
        private ToolStripButton toolStripButton7;
        private ColumnHeader columnHeader5;
        private ToolStripButton toolStripButton8;
    }
}