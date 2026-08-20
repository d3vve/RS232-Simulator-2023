namespace SymulatorRS232
{
    partial class OdbiornikForm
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
            this.OdkodowanyTextBox = new System.Windows.Forms.TextBox();
            this.OdebranyTextBox = new System.Windows.Forms.TextBox();
            this.OdszyfrujButton = new System.Windows.Forms.Button();
            this.CenzuraCheckBox = new System.Windows.Forms.CheckBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // OdkodowanyTextBox
            // 
            this.OdkodowanyTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.OdkodowanyTextBox.Location = new System.Drawing.Point(12, 212);
            this.OdkodowanyTextBox.Multiline = true;
            this.OdkodowanyTextBox.Name = "OdkodowanyTextBox";
            this.OdkodowanyTextBox.ReadOnly = true;
            this.OdkodowanyTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.OdkodowanyTextBox.Size = new System.Drawing.Size(330, 117);
            this.OdkodowanyTextBox.TabIndex = 1;
            this.OdkodowanyTextBox.TextChanged += new System.EventHandler(this.OdkodowanyTextBox_TextChanged);
            // 
            // OdebranyTextBox
            // 
            this.OdebranyTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.OdebranyTextBox.Location = new System.Drawing.Point(12, 33);
            this.OdebranyTextBox.Multiline = true;
            this.OdebranyTextBox.Name = "OdebranyTextBox";
            this.OdebranyTextBox.ReadOnly = true;
            this.OdebranyTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.OdebranyTextBox.Size = new System.Drawing.Size(330, 126);
            this.OdebranyTextBox.TabIndex = 2;
            this.OdebranyTextBox.TextChanged += new System.EventHandler(this.OdebranyTextBox_TextChanged);
            // 
            // OdszyfrujButton
            // 
            this.OdszyfrujButton.Enabled = false;
            this.OdszyfrujButton.Location = new System.Drawing.Point(375, 251);
            this.OdszyfrujButton.Name = "OdszyfrujButton";
            this.OdszyfrujButton.Size = new System.Drawing.Size(115, 45);
            this.OdszyfrujButton.TabIndex = 3;
            this.OdszyfrujButton.Text = "Odszyfruj";
            this.OdszyfrujButton.UseVisualStyleBackColor = true;
            this.OdszyfrujButton.Click += new System.EventHandler(this.KonwertujButton_Click);
            // 
            // CenzuraCheckBox
            // 
            this.CenzuraCheckBox.AutoSize = true;
            this.CenzuraCheckBox.Enabled = false;
            this.CenzuraCheckBox.Location = new System.Drawing.Point(389, 196);
            this.CenzuraCheckBox.Name = "CenzuraCheckBox";
            this.CenzuraCheckBox.Size = new System.Drawing.Size(65, 17);
            this.CenzuraCheckBox.TabIndex = 4;
            this.CenzuraCheckBox.Text = "Cenzura";
            this.CenzuraCheckBox.UseVisualStyleBackColor = true;
            this.CenzuraCheckBox.CheckedChanged += new System.EventHandler(this.CenzuraCheckBox_CheckedChanged);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Odebrana wiadomość";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 196);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(127, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Odkodowana wiadomość";
            // 
            // OdbiornikForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::SymulatorRS232.Properties.Resources.tlo3;
            this.ClientSize = new System.Drawing.Size(524, 379);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.CenzuraCheckBox);
            this.Controls.Add(this.OdszyfrujButton);
            this.Controls.Add(this.OdebranyTextBox);
            this.Controls.Add(this.OdkodowanyTextBox);
            this.Name = "OdbiornikForm";
            this.Text = "Odbiornik";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OdbiornikForm_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox OdkodowanyTextBox;
        public System.Windows.Forms.TextBox OdebranyTextBox;
        private System.Windows.Forms.Button OdszyfrujButton;
        private System.Windows.Forms.CheckBox CenzuraCheckBox;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}