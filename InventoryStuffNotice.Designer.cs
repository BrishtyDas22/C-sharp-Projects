namespace GrocyDeskFinal
{
    partial class InventoryStuffNotice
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InventoryStuffNotice));
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvNotices = new System.Windows.Forms.DataGridView();
            this.rtbMessage = new System.Windows.Forms.RichTextBox();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpDatePosted = new System.Windows.Forms.DateTimePicker();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.lblNotification = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtPostedBy = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lbltime = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.btnmyprofile = new System.Windows.Forms.Button();
            this.btnlogout = new System.Windows.Forms.Button();
            this.btnnotice = new System.Windows.Forms.Button();
            this.btnemployeefeedback = new System.Windows.Forms.Button();
            this.btnemployeeattentence = new System.Windows.Forms.Button();
            this.btnemployeeinfo = new System.Windows.Forms.Button();
            this.btnproductinfo = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotices)).BeginInit();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(630, 400);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 24);
            this.label3.TabIndex = 85;
            this.label3.Text = "Message:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(630, 275);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 24);
            this.label2.TabIndex = 84;
            this.label2.Text = "Tiltle:";
            // 
            // dgvNotices
            // 
            this.dgvNotices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNotices.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(207)))), ((int)(((byte)(206)))));
            this.dgvNotices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNotices.Location = new System.Drawing.Point(620, 522);
            this.dgvNotices.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvNotices.Name = "dgvNotices";
            this.dgvNotices.RowHeadersWidth = 51;
            this.dgvNotices.RowTemplate.Height = 24;
            this.dgvNotices.Size = new System.Drawing.Size(674, 253);
            this.dgvNotices.TabIndex = 88;
            this.dgvNotices.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // rtbMessage
            // 
            this.rtbMessage.Location = new System.Drawing.Point(745, 403);
            this.rtbMessage.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rtbMessage.Name = "rtbMessage";
            this.rtbMessage.Size = new System.Drawing.Size(549, 96);
            this.rtbMessage.TabIndex = 98;
            this.rtbMessage.Text = "";
            this.rtbMessage.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(745, 275);
            this.txtTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(190, 22);
            this.txtTitle.TabIndex = 97;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(630, 318);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(101, 24);
            this.label5.TabIndex = 86;
            this.label5.Text = "Posted By:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(630, 359);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 24);
            this.label4.TabIndex = 87;
            this.label4.Text = "Date:";
            // 
            // dtpDatePosted
            // 
            this.dtpDatePosted.Location = new System.Drawing.Point(745, 361);
            this.dtpDatePosted.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpDatePosted.Name = "dtpDatePosted";
            this.dtpDatePosted.Size = new System.Drawing.Size(190, 22);
            this.dtpDatePosted.TabIndex = 100;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(57)))));
            this.btnSearch.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnSearch.Image = ((System.Drawing.Image)(resources.GetObject("btnSearch.Image")));
            this.btnSearch.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSearch.Location = new System.Drawing.Point(973, 222);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(132, 37);
            this.btnSearch.TabIndex = 116;
            this.btnSearch.Text = "Search";
            this.btnSearch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(57)))));
            this.btnRefresh.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnRefresh.Image = ((System.Drawing.Image)(resources.GetObject("btnRefresh.Image")));
            this.btnRefresh.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnRefresh.Location = new System.Drawing.Point(1129, 223);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(165, 37);
            this.btnRefresh.TabIndex = 115;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(745, 232);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(190, 22);
            this.txtSearch.TabIndex = 114;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(630, 232);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(69, 24);
            this.label7.TabIndex = 113;
            this.label7.Text = "Search";
            // 
            // lblNotification
            // 
            this.lblNotification.AutoSize = true;
            this.lblNotification.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotification.Location = new System.Drawing.Point(1068, 175);
            this.lblNotification.Name = "lblNotification";
            this.lblNotification.Size = new System.Drawing.Size(154, 24);
            this.lblNotification.TabIndex = 111;
            this.lblNotification.Text = "New Notices [ 0 ]";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Cooper Black", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(825, 134);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(239, 35);
            this.label9.TabIndex = 109;
            this.label9.Text = "Notice Details:";
            // 
            // txtPostedBy
            // 
            this.txtPostedBy.Location = new System.Drawing.Point(745, 321);
            this.txtPostedBy.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPostedBy.Name = "txtPostedBy";
            this.txtPostedBy.Size = new System.Drawing.Size(190, 22);
            this.txtPostedBy.TabIndex = 117;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(170)))));
            this.panel3.Controls.Add(this.lbltime);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.label10);
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Location = new System.Drawing.Point(335, 0);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1293, 106);
            this.panel3.TabIndex = 119;
            // 
            // lbltime
            // 
            this.lbltime.AutoSize = true;
            this.lbltime.Font = new System.Drawing.Font("Britannic Bold", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltime.Location = new System.Drawing.Point(1032, 43);
            this.lbltime.Name = "lbltime";
            this.lbltime.Size = new System.Drawing.Size(132, 31);
            this.lbltime.TabIndex = 3;
            this.lbltime.Text = "00:00:00";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Cooper Black", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(894, 33);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(132, 42);
            this.label8.TabIndex = 2;
            this.label8.Text = "Time :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Cooper Black", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(93, 32);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(226, 42);
            this.label10.TabIndex = 1;
            this.label10.Text = "GrocyDesk";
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
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(57)))));
            this.button1.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.Location = new System.Drawing.Point(905, 797);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(132, 37);
            this.button1.TabIndex = 120;
            this.button1.Text = "Sent";
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.panel2.Controls.Add(this.button2);
            this.panel2.Controls.Add(this.btnmyprofile);
            this.panel2.Controls.Add(this.btnlogout);
            this.panel2.Controls.Add(this.btnnotice);
            this.panel2.Controls.Add(this.btnemployeefeedback);
            this.panel2.Controls.Add(this.btnemployeeattentence);
            this.panel2.Controls.Add(this.btnemployeeinfo);
            this.panel2.Controls.Add(this.btnproductinfo);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Location = new System.Drawing.Point(-2, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(335, 995);
            this.panel2.TabIndex = 217;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(23, 348);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button2.Name = "button2";
            this.button2.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.button2.Size = new System.Drawing.Size(269, 43);
            this.button2.TabIndex = 11;
            this.button2.Text = "Product Feedback";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnmyprofile
            // 
            this.btnmyprofile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnmyprofile.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnmyprofile.FlatAppearance.BorderSize = 0;
            this.btnmyprofile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnmyprofile.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmyprofile.ForeColor = System.Drawing.Color.White;
            this.btnmyprofile.Image = ((System.Drawing.Image)(resources.GetObject("btnmyprofile.Image")));
            this.btnmyprofile.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnmyprofile.Location = new System.Drawing.Point(19, 593);
            this.btnmyprofile.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnmyprofile.Name = "btnmyprofile";
            this.btnmyprofile.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnmyprofile.Size = new System.Drawing.Size(253, 50);
            this.btnmyprofile.TabIndex = 9;
            this.btnmyprofile.Text = "  My Profile";
            this.btnmyprofile.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnmyprofile.UseVisualStyleBackColor = false;
            this.btnmyprofile.Click += new System.EventHandler(this.btnmyprofile_Click);
            // 
            // btnlogout
            // 
            this.btnlogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnlogout.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnlogout.FlatAppearance.BorderSize = 0;
            this.btnlogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnlogout.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlogout.ForeColor = System.Drawing.Color.White;
            this.btnlogout.Image = ((System.Drawing.Image)(resources.GetObject("btnlogout.Image")));
            this.btnlogout.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnlogout.Location = new System.Drawing.Point(23, 861);
            this.btnlogout.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnlogout.Size = new System.Drawing.Size(253, 50);
            this.btnlogout.TabIndex = 8;
            this.btnlogout.Text = "  LogOut";
            this.btnlogout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnlogout.UseVisualStyleBackColor = false;
            this.btnlogout.Click += new System.EventHandler(this.btnlogout_Click);
            // 
            // btnnotice
            // 
            this.btnnotice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnnotice.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnnotice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnnotice.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnnotice.ForeColor = System.Drawing.Color.White;
            this.btnnotice.Image = ((System.Drawing.Image)(resources.GetObject("btnnotice.Image")));
            this.btnnotice.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnnotice.Location = new System.Drawing.Point(13, 539);
            this.btnnotice.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnnotice.Name = "btnnotice";
            this.btnnotice.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnnotice.Size = new System.Drawing.Size(253, 50);
            this.btnnotice.TabIndex = 7;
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
            this.btnemployeefeedback.Location = new System.Drawing.Point(23, 404);
            this.btnemployeefeedback.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnemployeefeedback.Name = "btnemployeefeedback";
            this.btnemployeefeedback.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnemployeefeedback.Size = new System.Drawing.Size(269, 50);
            this.btnemployeefeedback.TabIndex = 6;
            this.btnemployeefeedback.Text = "   Feedback";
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
            this.btnemployeeattentence.Location = new System.Drawing.Point(23, 473);
            this.btnemployeeattentence.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnemployeeattentence.Name = "btnemployeeattentence";
            this.btnemployeeattentence.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnemployeeattentence.Size = new System.Drawing.Size(284, 50);
            this.btnemployeeattentence.TabIndex = 5;
            this.btnemployeeattentence.Text = "  Attentence";
            this.btnemployeeattentence.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnemployeeattentence.UseVisualStyleBackColor = false;
            this.btnemployeeattentence.Click += new System.EventHandler(this.btnemployeeattentence_Click);
            // 
            // btnemployeeinfo
            // 
            this.btnemployeeinfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.btnemployeeinfo.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnemployeeinfo.FlatAppearance.BorderSize = 0;
            this.btnemployeeinfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnemployeeinfo.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnemployeeinfo.ForeColor = System.Drawing.Color.White;
            this.btnemployeeinfo.Image = ((System.Drawing.Image)(resources.GetObject("btnemployeeinfo.Image")));
            this.btnemployeeinfo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnemployeeinfo.Location = new System.Drawing.Point(19, 230);
            this.btnemployeeinfo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnemployeeinfo.Name = "btnemployeeinfo";
            this.btnemployeeinfo.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnemployeeinfo.Size = new System.Drawing.Size(253, 50);
            this.btnemployeeinfo.TabIndex = 4;
            this.btnemployeeinfo.Text = "  Stock Details";
            this.btnemployeeinfo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnemployeeinfo.UseVisualStyleBackColor = false;
            this.btnemployeeinfo.Click += new System.EventHandler(this.btnemployeeinfo_Click);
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
            this.btnproductinfo.Location = new System.Drawing.Point(23, 289);
            this.btnproductinfo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnproductinfo.Name = "btnproductinfo";
            this.btnproductinfo.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnproductinfo.Size = new System.Drawing.Size(253, 50);
            this.btnproductinfo.TabIndex = 3;
            this.btnproductinfo.Text = "  Request Product ";
            this.btnproductinfo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnproductinfo.UseVisualStyleBackColor = false;
            this.btnproductinfo.Click += new System.EventHandler(this.btnproductinfo_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Cooper Black", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(63, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(240, 32);
            this.label1.TabIndex = 1;
            this.label1.Text = "Inventory Stuff";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Cooper Black", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(13, 23);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(166, 32);
            this.label6.TabIndex = 0;
            this.label6.Text = "WELCOME";
            // 
            // InventoryStuffNotice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1579, 937);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.txtPostedBy);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.lblNotification);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.dtpDatePosted);
            this.Controls.Add(this.rtbMessage);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.dgvNotices);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "InventoryStuffNotice";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "InventoryStuffNotice";
            this.Load += new System.EventHandler(this.InventoryStuffNotice_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotices)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvNotices;
        private System.Windows.Forms.RichTextBox rtbMessage;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpDatePosted;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblNotification;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtPostedBy;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lbltime;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnmyprofile;
        private System.Windows.Forms.Button btnlogout;
        private System.Windows.Forms.Button btnnotice;
        private System.Windows.Forms.Button btnemployeefeedback;
        private System.Windows.Forms.Button btnemployeeattentence;
        private System.Windows.Forms.Button btnemployeeinfo;
        private System.Windows.Forms.Button btnproductinfo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
    }
}