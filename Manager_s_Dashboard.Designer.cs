namespace GrocyDeskFinal
{
    partial class manager_report_check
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(manager_report_check));
            this.dgvCheckHistory = new System.Windows.Forms.DataGridView();
            this.txtSearchProduct = new System.Windows.Forms.TextBox();
            this.cmbSearchCategory = new System.Windows.Forms.ComboBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.dataGridViewSales = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lbltime = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btnAdminDashboard = new System.Windows.Forms.Button();
            this.btnlogout = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnmyprofile = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.Dahbbutton = new System.Windows.Forms.Button();
            this.btnnotice = new System.Windows.Forms.Button();
            this.btnemployeefeedback = new System.Windows.Forms.Button();
            this.btnemployeeattentence = new System.Windows.Forms.Button();
            this.btnproductinfo = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCheckHistory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSales)).BeginInit();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvCheckHistory
            // 
            this.dgvCheckHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCheckHistory.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(207)))), ((int)(((byte)(206)))));
            this.dgvCheckHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCheckHistory.Location = new System.Drawing.Point(500, 238);
            this.dgvCheckHistory.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvCheckHistory.Name = "dgvCheckHistory";
            this.dgvCheckHistory.RowHeadersWidth = 51;
            this.dgvCheckHistory.RowTemplate.Height = 24;
            this.dgvCheckHistory.Size = new System.Drawing.Size(911, 221);
            this.dgvCheckHistory.TabIndex = 208;
            // 
            // txtSearchProduct
            // 
            this.txtSearchProduct.Location = new System.Drawing.Point(751, 140);
            this.txtSearchProduct.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSearchProduct.Name = "txtSearchProduct";
            this.txtSearchProduct.Size = new System.Drawing.Size(169, 22);
            this.txtSearchProduct.TabIndex = 212;
            // 
            // cmbSearchCategory
            // 
            this.cmbSearchCategory.FormattingEnabled = true;
            this.cmbSearchCategory.Items.AddRange(new object[] {
            "Fruits",
            "Vegetables",
            "Meat",
            "Fish",
            "Household Essentials",
            "Dairy",
            "Snacks",
            "Beverages",
            "Frozen Items",
            "Baby Products",
            "Stationery"});
            this.cmbSearchCategory.Location = new System.Drawing.Point(528, 138);
            this.cmbSearchCategory.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbSearchCategory.Name = "cmbSearchCategory";
            this.cmbSearchCategory.Size = new System.Drawing.Size(121, 24);
            this.cmbSearchCategory.TabIndex = 211;
            // 
            // btnFind
            // 
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnFind.Font = new System.Drawing.Font("Corbel", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFind.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnFind.Image = ((System.Drawing.Image)(resources.GetObject("btnFind.Image")));
            this.btnFind.Location = new System.Drawing.Point(984, 134);
            this.btnFind.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(126, 41);
            this.btnFind.TabIndex = 210;
            this.btnFind.Text = " Find";
            this.btnFind.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnFind.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnFind.UseVisualStyleBackColor = false;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnRefresh.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnRefresh.Image = ((System.Drawing.Image)(resources.GetObject("btnRefresh.Image")));
            this.btnRefresh.Location = new System.Drawing.Point(1152, 133);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(155, 42);
            this.btnRefresh.TabIndex = 209;
            this.btnRefresh.Text = " Refresh";
            this.btnRefresh.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnRefresh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Corbel", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(819, 192);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(250, 28);
            this.label1.TabIndex = 213;
            this.label1.Text = "Checked Report History";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.button1.Font = new System.Drawing.Font("Corbel", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.Location = new System.Drawing.Point(917, 477);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(124, 41);
            this.button1.TabIndex = 215;
            this.button1.Text = " Find";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.button2.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.Location = new System.Drawing.Point(1152, 477);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(155, 41);
            this.button2.TabIndex = 214;
            this.button2.Text = " Refresh";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // dataGridViewSales
            // 
            this.dataGridViewSales.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewSales.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(207)))), ((int)(((byte)(206)))));
            this.dataGridViewSales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSales.Location = new System.Drawing.Point(500, 583);
            this.dataGridViewSales.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridViewSales.Name = "dataGridViewSales";
            this.dataGridViewSales.RowHeadersWidth = 51;
            this.dataGridViewSales.RowTemplate.Height = 24;
            this.dataGridViewSales.Size = new System.Drawing.Size(911, 268);
            this.dataGridViewSales.TabIndex = 218;
            this.dataGridViewSales.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Corbel", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(845, 532);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(218, 28);
            this.label2.TabIndex = 219;
            this.label2.Text = "Sales Report History";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(528, 480);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(4);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(299, 22);
            this.dateTimePicker1.TabIndex = 221;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(170)))));
            this.panel3.Controls.Add(this.lbltime);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Location = new System.Drawing.Point(330, 2);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1320, 109);
            this.panel3.TabIndex = 223;
            // 
            // lbltime
            // 
            this.lbltime.AutoSize = true;
            this.lbltime.Font = new System.Drawing.Font("Britannic Bold", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltime.Location = new System.Drawing.Point(1010, 57);
            this.lbltime.Name = "lbltime";
            this.lbltime.Size = new System.Drawing.Size(132, 31);
            this.lbltime.TabIndex = 3;
            this.lbltime.Text = "00:00:00";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Cooper Black", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(872, 48);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(132, 42);
            this.label5.TabIndex = 2;
            this.label5.Text = "Time :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Cooper Black", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(93, 32);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(226, 42);
            this.label6.TabIndex = 1;
            this.label6.Text = "GrocyDesk";
            // 
            // panel4
            // 
            this.panel4.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel4.BackgroundImage")));
            this.panel4.Location = new System.Drawing.Point(19, 14);
            this.panel4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(69, 74);
            this.panel4.TabIndex = 0;
            // 
            // btnAdminDashboard
            // 
            this.btnAdminDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnAdminDashboard.FlatAppearance.BorderSize = 0;
            this.btnAdminDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdminDashboard.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdminDashboard.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAdminDashboard.Image = ((System.Drawing.Image)(resources.GetObject("btnAdminDashboard.Image")));
            this.btnAdminDashboard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdminDashboard.Location = new System.Drawing.Point(13, 237);
            this.btnAdminDashboard.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAdminDashboard.Name = "btnAdminDashboard";
            this.btnAdminDashboard.Size = new System.Drawing.Size(0, 0);
            this.btnAdminDashboard.TabIndex = 140;
            this.btnAdminDashboard.Text = "  Dashboard";
            this.btnAdminDashboard.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAdminDashboard.UseVisualStyleBackColor = false;
            // 
            // btnlogout
            // 
            this.btnlogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnlogout.FlatAppearance.BorderSize = 0;
            this.btnlogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnlogout.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlogout.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnlogout.Image = ((System.Drawing.Image)(resources.GetObject("btnlogout.Image")));
            this.btnlogout.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnlogout.Location = new System.Drawing.Point(31, 859);
            this.btnlogout.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Size = new System.Drawing.Size(200, 43);
            this.btnlogout.TabIndex = 141;
            this.btnlogout.Text = "  Log Out";
            this.btnlogout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnlogout.UseVisualStyleBackColor = false;
            this.btnlogout.Click += new System.EventHandler(this.btnlogout_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Cooper Black", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(13, 23);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(166, 32);
            this.label4.TabIndex = 0;
            this.label4.Text = "WELCOME";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Cooper Black", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(129, 57);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(171, 32);
            this.label3.TabIndex = 1;
            this.label3.Text = "MANAGER";
            // 
            // btnmyprofile
            // 
            this.btnmyprofile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnmyprofile.FlatAppearance.BorderSize = 0;
            this.btnmyprofile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnmyprofile.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmyprofile.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnmyprofile.Image = ((System.Drawing.Image)(resources.GetObject("btnmyprofile.Image")));
            this.btnmyprofile.Location = new System.Drawing.Point(19, 524);
            this.btnmyprofile.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnmyprofile.Name = "btnmyprofile";
            this.btnmyprofile.Size = new System.Drawing.Size(269, 43);
            this.btnmyprofile.TabIndex = 220;
            this.btnmyprofile.Text = " My profile";
            this.btnmyprofile.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnmyprofile.UseVisualStyleBackColor = false;
            this.btnmyprofile.Click += new System.EventHandler(this.btnmyprofile_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.panel2.Controls.Add(this.Dahbbutton);
            this.panel2.Controls.Add(this.btnnotice);
            this.panel2.Controls.Add(this.btnemployeefeedback);
            this.panel2.Controls.Add(this.btnemployeeattentence);
            this.panel2.Controls.Add(this.btnproductinfo);
            this.panel2.Controls.Add(this.btnmyprofile);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.btnlogout);
            this.panel2.Controls.Add(this.btnAdminDashboard);
            this.panel2.Location = new System.Drawing.Point(-4, 2);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(336, 938);
            this.panel2.TabIndex = 222;
            // 
            // Dahbbutton
            // 
            this.Dahbbutton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.Dahbbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Dahbbutton.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Dahbbutton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Dahbbutton.Image = ((System.Drawing.Image)(resources.GetObject("Dahbbutton.Image")));
            this.Dahbbutton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Dahbbutton.Location = new System.Drawing.Point(31, 248);
            this.Dahbbutton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Dahbbutton.Name = "Dahbbutton";
            this.Dahbbutton.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.Dahbbutton.Size = new System.Drawing.Size(249, 43);
            this.Dahbbutton.TabIndex = 226;
            this.Dahbbutton.Text = "Dashboard";
            this.Dahbbutton.UseVisualStyleBackColor = false;
            // 
            // btnnotice
            // 
            this.btnnotice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnnotice.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnnotice.FlatAppearance.BorderSize = 0;
            this.btnnotice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnnotice.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnnotice.ForeColor = System.Drawing.Color.White;
            this.btnnotice.Image = ((System.Drawing.Image)(resources.GetObject("btnnotice.Image")));
            this.btnnotice.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnnotice.Location = new System.Drawing.Point(37, 470);
            this.btnnotice.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnnotice.Name = "btnnotice";
            this.btnnotice.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnnotice.Size = new System.Drawing.Size(253, 50);
            this.btnnotice.TabIndex = 225;
            this.btnnotice.Text = "  Notice";
            this.btnnotice.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnnotice.UseVisualStyleBackColor = false;
            this.btnnotice.Click += new System.EventHandler(this.btnnotice_Click);
            // 
            // btnemployeefeedback
            // 
            this.btnemployeefeedback.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnemployeefeedback.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnemployeefeedback.FlatAppearance.BorderSize = 0;
            this.btnemployeefeedback.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnemployeefeedback.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnemployeefeedback.ForeColor = System.Drawing.Color.White;
            this.btnemployeefeedback.Image = ((System.Drawing.Image)(resources.GetObject("btnemployeefeedback.Image")));
            this.btnemployeefeedback.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnemployeefeedback.Location = new System.Drawing.Point(31, 410);
            this.btnemployeefeedback.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnemployeefeedback.Name = "btnemployeefeedback";
            this.btnemployeefeedback.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnemployeefeedback.Size = new System.Drawing.Size(269, 50);
            this.btnemployeefeedback.TabIndex = 224;
            this.btnemployeefeedback.Text = "  Employee Feedback";
            this.btnemployeefeedback.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnemployeefeedback.UseVisualStyleBackColor = false;
            this.btnemployeefeedback.Click += new System.EventHandler(this.btnemployeefeedback_Click);
            // 
            // btnemployeeattentence
            // 
            this.btnemployeeattentence.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnemployeeattentence.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnemployeeattentence.FlatAppearance.BorderSize = 0;
            this.btnemployeeattentence.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnemployeeattentence.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnemployeeattentence.ForeColor = System.Drawing.Color.White;
            this.btnemployeeattentence.Image = ((System.Drawing.Image)(resources.GetObject("btnemployeeattentence.Image")));
            this.btnemployeeattentence.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnemployeeattentence.Location = new System.Drawing.Point(31, 356);
            this.btnemployeeattentence.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnemployeeattentence.Name = "btnemployeeattentence";
            this.btnemployeeattentence.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnemployeeattentence.Size = new System.Drawing.Size(284, 50);
            this.btnemployeeattentence.TabIndex = 223;
            this.btnemployeeattentence.Text = "  Employee Attentence";
            this.btnemployeeattentence.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnemployeeattentence.UseVisualStyleBackColor = false;
            this.btnemployeeattentence.Click += new System.EventHandler(this.btnemployeeattentence_Click);
            // 
            // btnproductinfo
            // 
            this.btnproductinfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnproductinfo.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnproductinfo.FlatAppearance.BorderSize = 0;
            this.btnproductinfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnproductinfo.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnproductinfo.ForeColor = System.Drawing.Color.White;
            this.btnproductinfo.Image = ((System.Drawing.Image)(resources.GetObject("btnproductinfo.Image")));
            this.btnproductinfo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnproductinfo.Location = new System.Drawing.Point(37, 295);
            this.btnproductinfo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnproductinfo.Name = "btnproductinfo";
            this.btnproductinfo.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnproductinfo.Size = new System.Drawing.Size(253, 50);
            this.btnproductinfo.TabIndex = 221;
            this.btnproductinfo.Text = "  Stock details\n";
            this.btnproductinfo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnproductinfo.UseVisualStyleBackColor = false;
            this.btnproductinfo.Click += new System.EventHandler(this.btnproductinfo_Click);
            // 
            // manager_report_check
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1579, 937);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataGridViewSales);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSearchProduct);
            this.Controls.Add(this.cmbSearchCategory);
            this.Controls.Add(this.btnFind);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.dgvCheckHistory);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "manager_report_check";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manager_Dashboard";
            this.Load += new System.EventHandler(this.manager_report_check_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCheckHistory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSales)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvCheckHistory;
        private System.Windows.Forms.TextBox txtSearchProduct;
        private System.Windows.Forms.ComboBox cmbSearchCategory;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridView dataGridViewSales;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lbltime;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btnAdminDashboard;
        private System.Windows.Forms.Button btnlogout;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnmyprofile;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button Dahbbutton;
        private System.Windows.Forms.Button btnnotice;
        private System.Windows.Forms.Button btnemployeefeedback;
        private System.Windows.Forms.Button btnemployeeattentence;
        private System.Windows.Forms.Button btnproductinfo;
    }
}