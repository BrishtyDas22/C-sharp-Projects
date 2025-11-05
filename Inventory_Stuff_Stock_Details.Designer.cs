namespace GrocyDeskFinal
{
    partial class Inventory_Stuff_Stock_Details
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Inventory_Stuff_Stock_Details));
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.btnSubmitCheck = new System.Windows.Forms.Button();
            this.dtpCheckedDate = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCheckedBy = new System.Windows.Forms.TextBox();
            this.lblProductName = new System.Windows.Forms.Label();
            this.cmbcategory = new System.Windows.Forms.ComboBox();
            this.txtquantity = new System.Windows.Forms.TextBox();
            this.txtprice = new System.Windows.Forms.TextBox();
            this.txtproductName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbl = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvCheckHistory = new System.Windows.Forms.DataGridView();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lbltime = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.FeedBack = new System.Windows.Forms.Button();
            this.btnmyprofile = new System.Windows.Forms.Button();
            this.btnlogout = new System.Windows.Forms.Button();
            this.btnnotice = new System.Windows.Forms.Button();
            this.btnemployeefeedback = new System.Windows.Forms.Button();
            this.btnemployeeattentence = new System.Windows.Forms.Button();
            this.btnemployeeinfo = new System.Windows.Forms.Button();
            this.btnproductinfo = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCheckHistory)).BeginInit();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvProducts
            // 
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(207)))), ((int)(((byte)(206)))));
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Location = new System.Drawing.Point(593, 145);
            this.dgvProducts.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.RowHeadersWidth = 51;
            this.dgvProducts.RowTemplate.Height = 24;
            this.dgvProducts.Size = new System.Drawing.Size(795, 308);
            this.dgvProducts.TabIndex = 171;
            this.dgvProducts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellContentClick);
            this.dgvProducts.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.dgvProducts_RowPrePaint);
            // 
            // btnSubmitCheck
            // 
            this.btnSubmitCheck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(57)))));
            this.btnSubmitCheck.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmitCheck.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnSubmitCheck.Image = ((System.Drawing.Image)(resources.GetObject("btnSubmitCheck.Image")));
            this.btnSubmitCheck.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSubmitCheck.Location = new System.Drawing.Point(898, 807);
            this.btnSubmitCheck.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSubmitCheck.Name = "btnSubmitCheck";
            this.btnSubmitCheck.Size = new System.Drawing.Size(169, 50);
            this.btnSubmitCheck.TabIndex = 173;
            this.btnSubmitCheck.Text = "Submit";
            this.btnSubmitCheck.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSubmitCheck.UseVisualStyleBackColor = false;
            this.btnSubmitCheck.Click += new System.EventHandler(this.btnSubmitCheck_Click);
            // 
            // dtpCheckedDate
            // 
            this.dtpCheckedDate.Location = new System.Drawing.Point(1181, 565);
            this.dtpCheckedDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpCheckedDate.Name = "dtpCheckedDate";
            this.dtpCheckedDate.Size = new System.Drawing.Size(200, 22);
            this.dtpCheckedDate.TabIndex = 196;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1031, 561);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 24);
            this.label1.TabIndex = 195;
            this.label1.Text = "Date";
            // 
            // txtCheckedBy
            // 
            this.txtCheckedBy.Location = new System.Drawing.Point(817, 565);
            this.txtCheckedBy.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCheckedBy.Name = "txtCheckedBy";
            this.txtCheckedBy.Size = new System.Drawing.Size(169, 22);
            this.txtCheckedBy.TabIndex = 198;
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductName.Location = new System.Drawing.Point(592, 561);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(109, 24);
            this.lblProductName.TabIndex = 197;
            this.lblProductName.Text = "Checked By";
            // 
            // cmbcategory
            // 
            this.cmbcategory.FormattingEnabled = true;
            this.cmbcategory.Items.AddRange(new object[] {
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
            this.cmbcategory.Location = new System.Drawing.Point(817, 521);
            this.cmbcategory.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbcategory.Name = "cmbcategory";
            this.cmbcategory.Size = new System.Drawing.Size(169, 24);
            this.cmbcategory.TabIndex = 206;
            // 
            // txtquantity
            // 
            this.txtquantity.Location = new System.Drawing.Point(1181, 467);
            this.txtquantity.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtquantity.Name = "txtquantity";
            this.txtquantity.Size = new System.Drawing.Size(191, 22);
            this.txtquantity.TabIndex = 205;
            // 
            // txtprice
            // 
            this.txtprice.Location = new System.Drawing.Point(1181, 512);
            this.txtprice.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtprice.Name = "txtprice";
            this.txtprice.Size = new System.Drawing.Size(191, 22);
            this.txtprice.TabIndex = 204;
            // 
            // txtproductName
            // 
            this.txtproductName.Location = new System.Drawing.Point(817, 478);
            this.txtproductName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtproductName.Name = "txtproductName";
            this.txtproductName.Size = new System.Drawing.Size(169, 22);
            this.txtproductName.TabIndex = 203;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(1028, 509);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 24);
            this.label5.TabIndex = 202;
            this.label5.Text = "Price";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(592, 478);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(166, 24);
            this.label2.TabIndex = 201;
            this.label2.Text = "Checked Product :";
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl.Location = new System.Drawing.Point(592, 517);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(89, 24);
            this.lbl.TabIndex = 200;
            this.lbl.Text = "Category";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(1025, 475);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(88, 24);
            this.label3.TabIndex = 199;
            this.label3.Text = "Quantity";
            // 
            // dgvCheckHistory
            // 
            this.dgvCheckHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCheckHistory.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(207)))), ((int)(((byte)(206)))));
            this.dgvCheckHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCheckHistory.Location = new System.Drawing.Point(597, 615);
            this.dgvCheckHistory.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvCheckHistory.Name = "dgvCheckHistory";
            this.dgvCheckHistory.RowHeadersWidth = 51;
            this.dgvCheckHistory.RowTemplate.Height = 24;
            this.dgvCheckHistory.Size = new System.Drawing.Size(795, 170);
            this.dgvCheckHistory.TabIndex = 207;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(170)))));
            this.panel3.Controls.Add(this.lbltime);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Location = new System.Drawing.Point(336, -10);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1243, 103);
            this.panel3.TabIndex = 209;
            // 
            // lbltime
            // 
            this.lbltime.AutoSize = true;
            this.lbltime.Font = new System.Drawing.Font("Britannic Bold", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltime.Location = new System.Drawing.Point(1032, 53);
            this.lbltime.Name = "lbltime";
            this.lbltime.Size = new System.Drawing.Size(132, 31);
            this.lbltime.TabIndex = 3;
            this.lbltime.Text = "00:00:00";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Cooper Black", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(903, 43);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(132, 42);
            this.label4.TabIndex = 2;
            this.label4.Text = "Time :";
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
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.panel2.Controls.Add(this.FeedBack);
            this.panel2.Controls.Add(this.btnmyprofile);
            this.panel2.Controls.Add(this.btnlogout);
            this.panel2.Controls.Add(this.btnnotice);
            this.panel2.Controls.Add(this.btnemployeefeedback);
            this.panel2.Controls.Add(this.btnemployeeattentence);
            this.panel2.Controls.Add(this.btnemployeeinfo);
            this.panel2.Controls.Add(this.btnproductinfo);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Location = new System.Drawing.Point(-5, -8);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(346, 984);
            this.panel2.TabIndex = 214;
            // 
            // FeedBack
            // 
            this.FeedBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.FeedBack.FlatAppearance.BorderSize = 0;
            this.FeedBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.FeedBack.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FeedBack.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.FeedBack.Image = ((System.Drawing.Image)(resources.GetObject("FeedBack.Image")));
            this.FeedBack.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.FeedBack.Location = new System.Drawing.Point(23, 348);
            this.FeedBack.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.FeedBack.Name = "FeedBack";
            this.FeedBack.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.FeedBack.Size = new System.Drawing.Size(269, 43);
            this.FeedBack.TabIndex = 11;
            this.FeedBack.Text = "Product Feedback";
            this.FeedBack.UseVisualStyleBackColor = false;
            this.FeedBack.Click += new System.EventHandler(this.FeedBack_Click);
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
            this.btnlogout.Location = new System.Drawing.Point(19, 889);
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
            this.btnnotice.FlatAppearance.BorderSize = 0;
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
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Cooper Black", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(63, 55);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(240, 32);
            this.label7.TabIndex = 1;
            this.label7.Text = "Inventory Stuff";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Cooper Black", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(13, 23);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(166, 32);
            this.label8.TabIndex = 0;
            this.label8.Text = "WELCOME";
            // 
            // Inventory_Stuff_Stock_Details
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1579, 937);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.dgvCheckHistory);
            this.Controls.Add(this.cmbcategory);
            this.Controls.Add(this.txtquantity);
            this.Controls.Add(this.txtprice);
            this.Controls.Add(this.txtproductName);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbl);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtCheckedBy);
            this.Controls.Add(this.lblProductName);
            this.Controls.Add(this.dtpCheckedDate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSubmitCheck);
            this.Controls.Add(this.dgvProducts);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Inventory_Stuff_Stock_Details";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inventory_Stuff_Stock_Details";
            this.Load += new System.EventHandler(this.Inventory_Stuff_Stock_Details_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCheckHistory)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Button btnSubmitCheck;
        private System.Windows.Forms.DateTimePicker dtpCheckedDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCheckedBy;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.ComboBox cmbcategory;
        private System.Windows.Forms.TextBox txtquantity;
        private System.Windows.Forms.TextBox txtprice;
        private System.Windows.Forms.TextBox txtproductName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvCheckHistory;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lbltime;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button FeedBack;
        private System.Windows.Forms.Button btnmyprofile;
        private System.Windows.Forms.Button btnlogout;
        private System.Windows.Forms.Button btnnotice;
        private System.Windows.Forms.Button btnemployeefeedback;
        private System.Windows.Forms.Button btnemployeeattentence;
        private System.Windows.Forms.Button btnemployeeinfo;
        private System.Windows.Forms.Button btnproductinfo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
    }
}