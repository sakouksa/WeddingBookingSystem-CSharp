namespace Management_Wedding_System
{
    partial class FormSetUp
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
        [System.Obsolete]
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSetUp));
            this.label1 = new System.Windows.Forms.Label();
            this.TxtName = new System.Windows.Forms.TextBox();
            this.DataGridSetUp = new System.Windows.Forms.DataGridView();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bsSetup = new System.Windows.Forms.BindingSource(this.components);
            this.BtnNew = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridSetUp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsSetup)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "គោគ្ត-នាម";
            // 
            // TxtName
            // 
            this.TxtName.BackColor = System.Drawing.SystemColors.Info;
            this.TxtName.Location = new System.Drawing.Point(123, 46);
            this.TxtName.Name = "TxtName";
            this.TxtName.Size = new System.Drawing.Size(418, 45);
            this.TxtName.TabIndex = 1;
            // 
            // DataGridSetUp
            // 
            this.DataGridSetUp.AllowUserToAddRows = false;
            this.DataGridSetUp.AllowUserToDeleteRows = false;
            this.DataGridSetUp.AutoGenerateColumns = false;
            this.DataGridSetUp.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DataGridSetUp.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.DataGridSetUp.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.DataGridSetUp.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridSetUp.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.Name});
            this.DataGridSetUp.DataSource = this.bsSetup;
            this.DataGridSetUp.Location = new System.Drawing.Point(24, 165);
            this.DataGridSetUp.MultiSelect = false;
            this.DataGridSetUp.Name = "DataGridSetUp";
            this.DataGridSetUp.ReadOnly = true;
            this.DataGridSetUp.RowHeadersWidth = 51;
            this.DataGridSetUp.RowTemplate.Height = 24;
            this.DataGridSetUp.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DataGridSetUp.Size = new System.Drawing.Size(517, 182);
            this.DataGridSetUp.TabIndex = 2;
            // 
            // ID
            // 
            this.ID.DataPropertyName = "DocEntry";
            this.ID.HeaderText = "No.";
            this.ID.MinimumWidth = 6;
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            // 
            // Name
            // 
            this.Name.DataPropertyName = "Name";
            this.Name.HeaderText = "Name";
            this.Name.MinimumWidth = 6;
            this.Name.Name = "Name";
            this.Name.ReadOnly = true;
            // 
            // BtnNew
            // 
            this.BtnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.BtnNew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnNew.ForeColor = System.Drawing.Color.White;
            this.BtnNew.Location = new System.Drawing.Point(420, 101);
            this.BtnNew.Name = "BtnNew";
            this.BtnNew.Size = new System.Drawing.Size(121, 50);
            this.BtnNew.TabIndex = 3;
            this.BtnNew.Text = "បន្ថែមថ្មី";
            this.BtnNew.UseVisualStyleBackColor = false;
            this.BtnNew.Click += new System.EventHandler(this.BtnNew_Click);
            // 
            // FormSetUp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 36F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 359);
            this.Controls.Add(this.BtnNew);
            this.Controls.Add(this.DataGridSetUp);
            this.Controls.Add(this.TxtName);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Khmer OS Battambang", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 7, 4, 7);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            //this.Name = "FormSetUp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormSetUp";
            this.Load += new System.EventHandler(this.FormSetUp_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DataGridSetUp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsSetup)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TxtName;
        private System.Windows.Forms.DataGridView DataGridSetUp;
        private System.Windows.Forms.Button BtnNew;
        private System.Windows.Forms.BindingSource bsSetup;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Name;
    }
}