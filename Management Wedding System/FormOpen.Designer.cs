namespace Management_Wedding_System
{
    partial class FormOpen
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormOpen));
            this.BtnAddOpen = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.CboType = new System.Windows.Forms.ComboBox();
            this.bsprojectType = new System.Windows.Forms.BindingSource(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.bsProject = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.bsprojectType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsProject)).BeginInit();
            this.SuspendLayout();
            // 
            // BtnAddOpen
            // 
            this.BtnAddOpen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.BtnAddOpen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnAddOpen.ForeColor = System.Drawing.Color.White;
            this.BtnAddOpen.Location = new System.Drawing.Point(409, 184);
            this.BtnAddOpen.Name = "BtnAddOpen";
            this.BtnAddOpen.Size = new System.Drawing.Size(121, 50);
            this.BtnAddOpen.TabIndex = 9;
            this.BtnAddOpen.Text = "បើក";
            this.BtnAddOpen.UseVisualStyleBackColor = false;
            this.BtnAddOpen.Click += new System.EventHandler(this.BtnAddOpen_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(74, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 36);
            this.label2.TabIndex = 7;
            this.label2.Text = "ឈ្មោះ";
            // 
            // CboType
            // 
            this.CboType.BackColor = System.Drawing.SystemColors.Info;
            this.CboType.DataSource = this.bsprojectType;
            this.CboType.DisplayMember = "name";
            this.CboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboType.FormattingEnabled = true;
            this.CboType.Location = new System.Drawing.Point(142, 70);
            this.CboType.Name = "CboType";
            this.CboType.Size = new System.Drawing.Size(388, 44);
            this.CboType.TabIndex = 6;
            this.CboType.ValueMember = "code";
            this.CboType.SelectedIndexChanged += new System.EventHandler(this.CboType_SelectedIndexChanged);
            // 
            // bsprojectType
            // 
            this.bsprojectType.DataSource = typeof(Management_Wedding_System.ClsProjectType);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(67, 73);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 36);
            this.label1.TabIndex = 5;
            this.label1.Text = "ប្រភេទ";
            // 
            // comboBox1
            // 
            this.comboBox1.BackColor = System.Drawing.SystemColors.Info;
            this.comboBox1.DataSource = this.bsProject;
            this.comboBox1.DisplayMember = "Name";
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(142, 120);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(388, 44);
            this.comboBox1.TabIndex = 10;
            this.comboBox1.ValueMember = "DocEntry";
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.ComboBox1_SelectedIndexChanged);
            // 
            // bsProject
            // 
            this.bsProject.DataSource = typeof(Management_Wedding_System.ClsProject);
            // 
            // FormOpen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 36F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(612, 288);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.BtnAddOpen);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.CboType);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Khmer OS Battambang", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 7, 4, 7);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormOpen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormOpen";
            this.Load += new System.EventHandler(this.FormOpen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bsprojectType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsProject)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnAddOpen;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox CboType;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.BindingSource bsprojectType;
        private System.Windows.Forms.BindingSource bsProject;
    }
}