namespace JobSearch
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            groupBox1 = new GroupBox();
            listView1 = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            btnSearch = new Button();
            cmbCountry = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            txtPosition = new TextBox();
            label3 = new Label();
            dtPicPostedDate = new DateTimePicker();
            label4 = new Label();
            dtPicExpiryDate = new DateTimePicker();
            btnApply = new Button();
            button1 = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(listView1);
            groupBox1.FlatStyle = FlatStyle.Popup;
            groupBox1.Location = new Point(12, 79);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1462, 708);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Job List";
            // 
            // listView1
            // 
            listView1.BackColor = Color.Silver;
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5, columnHeader6, columnHeader7 });
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(6, 26);
            listView1.Name = "listView1";
            listView1.Size = new Size(1450, 676);
            listView1.TabIndex = 0;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Job Title";
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Location";
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Publisher";
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Company Name";
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Posted Date";
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "Expiry Date";
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "Apply Url";
            // 
            // btnSearch
            // 
            btnSearch.FlatStyle = FlatStyle.Popup;
            btnSearch.Location = new Point(1240, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(193, 29);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "Search and Find";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // cmbCountry
            // 
            cmbCountry.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCountry.FlatStyle = FlatStyle.Popup;
            cmbCountry.FormattingEnabled = true;
            cmbCountry.Location = new Point(12, 32);
            cmbCountry.Name = "cmbCountry";
            cmbCountry.Size = new Size(337, 28);
            cmbCountry.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Popup;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(86, 20);
            label1.TabIndex = 3;
            label1.Text = "Country List";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.FlatStyle = FlatStyle.Popup;
            label2.Location = new Point(364, 9);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 3;
            label2.Text = "Position";
            // 
            // txtPosition
            // 
            txtPosition.Location = new Point(355, 32);
            txtPosition.Name = "txtPosition";
            txtPosition.Size = new Size(367, 27);
            txtPosition.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.FlatStyle = FlatStyle.Popup;
            label3.Location = new Point(728, 9);
            label3.Name = "label3";
            label3.Size = new Size(89, 20);
            label3.TabIndex = 3;
            label3.Text = "Posted Date";
            // 
            // dtPicPostedDate
            // 
            dtPicPostedDate.Location = new Point(728, 32);
            dtPicPostedDate.Name = "dtPicPostedDate";
            dtPicPostedDate.Size = new Size(250, 27);
            dtPicPostedDate.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.FlatStyle = FlatStyle.Popup;
            label4.Location = new Point(991, 9);
            label4.Name = "label4";
            label4.Size = new Size(85, 20);
            label4.TabIndex = 3;
            label4.Text = "Expiry Date";
            // 
            // dtPicExpiryDate
            // 
            dtPicExpiryDate.Location = new Point(984, 32);
            dtPicExpiryDate.Name = "dtPicExpiryDate";
            dtPicExpiryDate.Size = new Size(250, 27);
            dtPicExpiryDate.TabIndex = 4;
            // 
            // btnApply
            // 
            btnApply.FlatStyle = FlatStyle.Popup;
            btnApply.Location = new Point(1240, 47);
            btnApply.Name = "btnApply";
            btnApply.Size = new Size(193, 29);
            btnApply.TabIndex = 6;
            btnApply.Text = "Apply";
            btnApply.UseVisualStyleBackColor = true;
            btnApply.Click += btnApply_Click;
            // 
            // button1
            // 
            button1.BackgroundImage = (Image)resources.GetObject("button1.BackgroundImage");
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Location = new Point(1439, 12);
            button1.Name = "button1";
            button1.Size = new Size(35, 64);
            button1.TabIndex = 7;
            button1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1486, 799);
            Controls.Add(button1);
            Controls.Add(btnApply);
            Controls.Add(dtPicExpiryDate);
            Controls.Add(dtPicPostedDate);
            Controls.Add(txtPosition);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbCountry);
            Controls.Add(btnSearch);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Job Search App";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private ListView listView1;
        private Button btnSearch;
        private ComboBox cmbCountry;
        private Label label1;
        private Label label2;
        private TextBox txtPosition;
        private Label label3;
        private DateTimePicker dtPicPostedDate;
        private Label label4;
        private DateTimePicker dtPicExpiryDate;
        private Button btnApply;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private ColumnHeader columnHeader7;
        private Button button1;
    }
}
