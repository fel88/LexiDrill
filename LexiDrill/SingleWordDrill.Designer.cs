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
            label1 = new Label();
            toolStrip1 = new ToolStrip();
            toolStripDropDownButton1 = new ToolStripDropDownButton();
            singleWordsToolStripMenuItem = new ToolStripMenuItem();
            fruitsAndVegetables100WordsToolStripMenuItem = new ToolStripMenuItem();
            cookingVocabulary100ЦщквыToolStripMenuItem = new ToolStripMenuItem();
            invertedCollocations100CollocationsToolStripMenuItem = new ToolStripMenuItem();
            toolStripButton1 = new ToolStripButton();
            toolStripButton2 = new ToolStripButton();
            toolStripButton3 = new ToolStripButton();
            toolStripButton4 = new ToolStripButton();
            toolStripButton5 = new ToolStripButton();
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
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            label3 = new Label();
            toolStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(19, 25);
            label1.Name = "label1";
            label1.Size = new Size(136, 65);
            label1.TabIndex = 0;
            label1.Text = "word";
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripDropDownButton1, toolStripButton1, toolStripButton2, toolStripButton3, toolStripButton4, toolStripButton5 });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(788, 25);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripDropDownButton1
            // 
            toolStripDropDownButton1.DropDownItems.AddRange(new ToolStripItem[] { singleWordsToolStripMenuItem, fruitsAndVegetables100WordsToolStripMenuItem, cookingVocabulary100ЦщквыToolStripMenuItem, invertedCollocations100CollocationsToolStripMenuItem });
            toolStripDropDownButton1.Image = Properties.Resources.book_open_text;
            toolStripDropDownButton1.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton1.Name = "toolStripDropDownButton1";
            toolStripDropDownButton1.Size = new Size(74, 22);
            toolStripDropDownButton1.Text = "dataset";
            // 
            // singleWordsToolStripMenuItem
            // 
            singleWordsToolStripMenuItem.Name = "singleWordsToolStripMenuItem";
            singleWordsToolStripMenuItem.Size = new Size(255, 22);
            singleWordsToolStripMenuItem.Text = "single words B2 (200 words)";
            singleWordsToolStripMenuItem.Click += singleWordsToolStripMenuItem_Click;
            // 
            // fruitsAndVegetables100WordsToolStripMenuItem
            // 
            fruitsAndVegetables100WordsToolStripMenuItem.Name = "fruitsAndVegetables100WordsToolStripMenuItem";
            fruitsAndVegetables100WordsToolStripMenuItem.Size = new Size(255, 22);
            fruitsAndVegetables100WordsToolStripMenuItem.Text = "food (100+ words)";
            fruitsAndVegetables100WordsToolStripMenuItem.Click += fruitsAndVegetables100WordsToolStripMenuItem_Click;
            // 
            // cookingVocabulary100ЦщквыToolStripMenuItem
            // 
            cookingVocabulary100ЦщквыToolStripMenuItem.Name = "cookingVocabulary100ЦщквыToolStripMenuItem";
            cookingVocabulary100ЦщквыToolStripMenuItem.Size = new Size(255, 22);
            cookingVocabulary100ЦщквыToolStripMenuItem.Text = "cooking vocabulary (100 words)";
            cookingVocabulary100ЦщквыToolStripMenuItem.Click += cookingVocabulary100ЦщквыToolStripMenuItem_Click;
            // 
            // invertedCollocations100CollocationsToolStripMenuItem
            // 
            invertedCollocations100CollocationsToolStripMenuItem.Name = "invertedCollocations100CollocationsToolStripMenuItem";
            invertedCollocations100CollocationsToolStripMenuItem.Size = new Size(255, 22);
            invertedCollocations100CollocationsToolStripMenuItem.Text = "inverted collocations (100 samples";
            invertedCollocations100CollocationsToolStripMenuItem.Click += invertedCollocations100CollocationsToolStripMenuItem_Click;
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
            statusStrip1.Size = new Size(788, 22);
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
            toolStripStatusLabel2.Size = new Size(631, 17);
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
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4 });
            listView1.Dock = DockStyle.Fill;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(3, 123);
            listView1.Name = "listView1";
            listView1.Size = new Size(782, 134);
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
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(788, 260);
            tableLayoutPanel1.TabIndex = 5;
            // 
            // panel1
            // 
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(782, 114);
            panel1.TabIndex = 0;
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
            // SingleWordDrill
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(788, 307);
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

        private Label label1;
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
    }
}