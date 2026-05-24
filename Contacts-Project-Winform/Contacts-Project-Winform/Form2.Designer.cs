namespace Contacts_Project_Winform
{
    partial class Form2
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
            this.laMode = new System.Windows.Forms.Label();
            this.laContactID = new System.Windows.Forms.Label();
            this.laOutID = new System.Windows.Forms.Label();
            this.laFName = new System.Windows.Forms.Label();
            this.laLastName = new System.Windows.Forms.Label();
            this.laEmail = new System.Windows.Forms.Label();
            this.laPhone = new System.Windows.Forms.Label();
            this.laDate = new System.Windows.Forms.Label();
            this.laCountry = new System.Windows.Forms.Label();
            this.laAddress = new System.Windows.Forms.Label();
            this.tPhone = new System.Windows.Forms.TextBox();
            this.tAddress = new System.Windows.Forms.TextBox();
            this.tEmail = new System.Windows.Forms.TextBox();
            this.tLName = new System.Windows.Forms.TextBox();
            this.tFName = new System.Windows.Forms.TextBox();
            this.dateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.comboBox = new System.Windows.Forms.ComboBox();
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.bClose = new System.Windows.Forms.Button();
            this.bSave = new System.Windows.Forms.Button();
            this.lLaSet = new System.Windows.Forms.LinkLabel();
            this.LLaRemove = new System.Windows.Forms.LinkLabel();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // laMode
            // 
            this.laMode.AutoSize = true;
            this.laMode.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold);
            this.laMode.Location = new System.Drawing.Point(305, 28);
            this.laMode.Name = "laMode";
            this.laMode.Size = new System.Drawing.Size(0, 45);
            this.laMode.TabIndex = 0;
            // 
            // laContactID
            // 
            this.laContactID.AutoSize = true;
            this.laContactID.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laContactID.Location = new System.Drawing.Point(19, 99);
            this.laContactID.Name = "laContactID";
            this.laContactID.Size = new System.Drawing.Size(159, 41);
            this.laContactID.TabIndex = 1;
            this.laContactID.Text = "ContactID";
            // 
            // laOutID
            // 
            this.laOutID.AutoSize = true;
            this.laOutID.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laOutID.Location = new System.Drawing.Point(264, 99);
            this.laOutID.Name = "laOutID";
            this.laOutID.Size = new System.Drawing.Size(57, 41);
            this.laOutID.TabIndex = 2;
            this.laOutID.Text = "???";
            // 
            // laFName
            // 
            this.laFName.AutoSize = true;
            this.laFName.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold);
            this.laFName.Location = new System.Drawing.Point(11, 175);
            this.laFName.Name = "laFName";
            this.laFName.Size = new System.Drawing.Size(188, 45);
            this.laFName.TabIndex = 3;
            this.laFName.Text = "First Name";
            // 
            // laLastName
            // 
            this.laLastName.AutoSize = true;
            this.laLastName.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold);
            this.laLastName.Location = new System.Drawing.Point(18, 256);
            this.laLastName.Name = "laLastName";
            this.laLastName.Size = new System.Drawing.Size(184, 45);
            this.laLastName.TabIndex = 4;
            this.laLastName.Text = "Last Name";
            // 
            // laEmail
            // 
            this.laEmail.AutoSize = true;
            this.laEmail.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold);
            this.laEmail.Location = new System.Drawing.Point(28, 337);
            this.laEmail.Name = "laEmail";
            this.laEmail.Size = new System.Drawing.Size(104, 45);
            this.laEmail.TabIndex = 5;
            this.laEmail.Text = "Email";
            // 
            // laPhone
            // 
            this.laPhone.AutoSize = true;
            this.laPhone.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold);
            this.laPhone.Location = new System.Drawing.Point(28, 418);
            this.laPhone.Name = "laPhone";
            this.laPhone.Size = new System.Drawing.Size(118, 45);
            this.laPhone.TabIndex = 6;
            this.laPhone.Text = "Phone";
            // 
            // laDate
            // 
            this.laDate.AutoSize = true;
            this.laDate.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold);
            this.laDate.Location = new System.Drawing.Point(11, 499);
            this.laDate.Name = "laDate";
            this.laDate.Size = new System.Drawing.Size(226, 45);
            this.laDate.TabIndex = 7;
            this.laDate.Text = "Date Of Birth";
            // 
            // laCountry
            // 
            this.laCountry.AutoSize = true;
            this.laCountry.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold);
            this.laCountry.Location = new System.Drawing.Point(27, 580);
            this.laCountry.Name = "laCountry";
            this.laCountry.Size = new System.Drawing.Size(146, 45);
            this.laCountry.TabIndex = 9;
            this.laCountry.Text = "Country";
            // 
            // laAddress
            // 
            this.laAddress.AutoSize = true;
            this.laAddress.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold);
            this.laAddress.Location = new System.Drawing.Point(30, 661);
            this.laAddress.Name = "laAddress";
            this.laAddress.Size = new System.Drawing.Size(144, 45);
            this.laAddress.TabIndex = 10;
            this.laAddress.Text = "Address";
            // 
            // tPhone
            // 
            this.tPhone.Location = new System.Drawing.Point(214, 418);
            this.tPhone.Multiline = true;
            this.tPhone.Name = "tPhone";
            this.tPhone.Size = new System.Drawing.Size(321, 46);
            this.tPhone.TabIndex = 13;
            // 
            // tAddress
            // 
            this.tAddress.Location = new System.Drawing.Point(216, 652);
            this.tAddress.Multiline = true;
            this.tAddress.Name = "tAddress";
            this.tAddress.Size = new System.Drawing.Size(330, 127);
            this.tAddress.TabIndex = 15;
            // 
            // tEmail
            // 
            this.tEmail.Location = new System.Drawing.Point(214, 337);
            this.tEmail.Multiline = true;
            this.tEmail.Name = "tEmail";
            this.tEmail.Size = new System.Drawing.Size(321, 46);
            this.tEmail.TabIndex = 16;
            // 
            // tLName
            // 
            this.tLName.Location = new System.Drawing.Point(214, 256);
            this.tLName.Multiline = true;
            this.tLName.Name = "tLName";
            this.tLName.Size = new System.Drawing.Size(321, 46);
            this.tLName.TabIndex = 17;
            // 
            // tFName
            // 
            this.tFName.Location = new System.Drawing.Point(214, 175);
            this.tFName.Multiline = true;
            this.tFName.Name = "tFName";
            this.tFName.Size = new System.Drawing.Size(321, 46);
            this.tFName.TabIndex = 18;
// 
            // dateTimePicker
            // 
            this.dateTimePicker.CustomFormat = "dddd, dd/MM/yyyy hh:mm tt";
            this.dateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker.Location = new System.Drawing.Point(243, 517);
            this.dateTimePicker.Name = "dateTimePicker";
            this.dateTimePicker.Size = new System.Drawing.Size(291, 22);
            this.dateTimePicker.TabIndex = 19;
            this.dateTimePicker.Value = new System.DateTime(2026, 5, 23, 0, 0, 0, 0);
            this.dateTimePicker.ValueChanged += new System.EventHandler(this.dateTimePicker_ValueChanged);
            // 
            // comboBox
            // 
            this.comboBox.BackColor = System.Drawing.SystemColors.ControlDark;
            this.comboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox.FormattingEnabled = true;
            this.comboBox.Location = new System.Drawing.Point(216, 590);
            this.comboBox.Name = "comboBox";
            this.comboBox.Size = new System.Drawing.Size(330, 24);
            this.comboBox.TabIndex = 20;
            // 
            // pictureBox
            // 
            this.pictureBox.Location = new System.Drawing.Point(590, 160);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(224, 388);
            this.pictureBox.TabIndex = 21;
            this.pictureBox.TabStop = false;
            // 
            // bClose
            // 
            this.bClose.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.bClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bClose.Location = new System.Drawing.Point(216, 802);
            this.bClose.Name = "bClose";
            this.bClose.Size = new System.Drawing.Size(122, 69);
            this.bClose.TabIndex = 24;
            this.bClose.Text = "Close";
            this.bClose.UseVisualStyleBackColor = false;
            this.bClose.Click += new System.EventHandler(this.bClose_Click);
            // 
            // bSave
            // 
            this.bSave.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.bSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.bSave.Location = new System.Drawing.Point(413, 802);
            this.bSave.Name = "bSave";
            this.bSave.Size = new System.Drawing.Size(122, 69);
            this.bSave.TabIndex = 25;
            this.bSave.Text = "Save";
            this.bSave.UseVisualStyleBackColor = false;
            this.bSave.Click += new System.EventHandler(this.bSave_Click);
            // 
            // lLaSet
            // 
            this.lLaSet.AutoSize = true;
            this.lLaSet.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lLaSet.Location = new System.Drawing.Point(595, 115);
            this.lLaSet.Name = "lLaSet";
            this.lLaSet.Size = new System.Drawing.Size(101, 25);
            this.lLaSet.TabIndex = 26;
            this.lLaSet.TabStop = true;
            this.lLaSet.Text = "Set Image";
            this.lLaSet.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LLaSet_LinkClicked);
            // 
            // LLaRemove
            // 
            this.LLaRemove.AutoSize = true;
            this.LLaRemove.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LLaRemove.Location = new System.Drawing.Point(713, 115);
            this.LLaRemove.Name = "LLaRemove";
            this.LLaRemove.Size = new System.Drawing.Size(84, 25);
            this.LLaRemove.TabIndex = 27;
            this.LLaRemove.TabStop = true;
            this.LLaRemove.Text = "Remove";
            this.LLaRemove.Visible = false;
            this.LLaRemove.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LLaReove_LinkClicked);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(859, 896);
            this.Controls.Add(this.LLaRemove);
            this.Controls.Add(this.lLaSet);
            this.Controls.Add(this.bSave);
            this.Controls.Add(this.bClose);
            this.Controls.Add(this.pictureBox);
            this.Controls.Add(this.comboBox);
            this.Controls.Add(this.dateTimePicker);
            this.Controls.Add(this.tFName);
            this.Controls.Add(this.tLName);
            this.Controls.Add(this.tEmail);
            this.Controls.Add(this.tAddress);
            this.Controls.Add(this.tPhone);
            this.Controls.Add(this.laAddress);
            this.Controls.Add(this.laCountry);
            this.Controls.Add(this.laDate);
            this.Controls.Add(this.laPhone);
            this.Controls.Add(this.laEmail);
            this.Controls.Add(this.laLastName);
            this.Controls.Add(this.laFName);
            this.Controls.Add(this.laOutID);
            this.Controls.Add(this.laContactID);
            this.Controls.Add(this.laMode);
            this.Name = "Form2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label laMode;
        private System.Windows.Forms.Label laContactID;
        private System.Windows.Forms.Label laOutID;
        private System.Windows.Forms.Label laFName;
        private System.Windows.Forms.Label laLastName;
        private System.Windows.Forms.Label laEmail;
        private System.Windows.Forms.Label laPhone;
        private System.Windows.Forms.Label laDate;
        private System.Windows.Forms.Label laCountry;
        private System.Windows.Forms.Label laAddress;
        private System.Windows.Forms.TextBox tPhone;
        private System.Windows.Forms.TextBox tAddress;
        private System.Windows.Forms.TextBox tEmail;
        private System.Windows.Forms.TextBox tLName;
        private System.Windows.Forms.TextBox tFName;
        private System.Windows.Forms.DateTimePicker dateTimePicker;
        private System.Windows.Forms.ComboBox comboBox;
        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.Button bClose;
        private System.Windows.Forms.Button bSave;
        private System.Windows.Forms.LinkLabel lLaSet;
        private System.Windows.Forms.LinkLabel LLaRemove;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}