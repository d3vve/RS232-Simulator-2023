namespace SymulatorRS232
{
    partial class NadajnikForm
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
            this.WprowadzonyTextBox = new System.Windows.Forms.TextBox();
            this.ZakodowanyTextBox = new System.Windows.Forms.TextBox();
            this.KonwertujButton = new System.Windows.Forms.Button();
            this.WyslijButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // WprowadzonyTextBox
            // 
            this.WprowadzonyTextBox.Location = new System.Drawing.Point(12, 36);
            this.WprowadzonyTextBox.Multiline = true;
            this.WprowadzonyTextBox.Name = "WprowadzonyTextBox";
            this.WprowadzonyTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.WprowadzonyTextBox.Size = new System.Drawing.Size(330, 117);
            this.WprowadzonyTextBox.TabIndex = 0;
            this.WprowadzonyTextBox.TextChanged += new System.EventHandler(this.WprowadzonyTextBox_TextChanged);
            // 
            // ZakodowanyTextBox
            // 
            this.ZakodowanyTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.ZakodowanyTextBox.Location = new System.Drawing.Point(12, 214);
            this.ZakodowanyTextBox.Multiline = true;
            this.ZakodowanyTextBox.Name = "ZakodowanyTextBox";
            this.ZakodowanyTextBox.ReadOnly = true;
            this.ZakodowanyTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.ZakodowanyTextBox.Size = new System.Drawing.Size(329, 126);
            this.ZakodowanyTextBox.TabIndex = 1;
            this.ZakodowanyTextBox.TextChanged += new System.EventHandler(this.ZakodowanyTextBox_TextChanged);
            // 
            // KonwertujButton
            // 
            this.KonwertujButton.Enabled = false;
            this.KonwertujButton.Location = new System.Drawing.Point(374, 83);
            this.KonwertujButton.Name = "KonwertujButton";
            this.KonwertujButton.Size = new System.Drawing.Size(111, 41);
            this.KonwertujButton.TabIndex = 2;
            this.KonwertujButton.Text = "Konwertuj";
            this.KonwertujButton.UseVisualStyleBackColor = true;
            this.KonwertujButton.Click += new System.EventHandler(this.KonwertujButton_Click);
            // 
            // WyslijButton
            // 
            this.WyslijButton.Enabled = false;
            this.WyslijButton.Location = new System.Drawing.Point(374, 263);
            this.WyslijButton.Name = "WyslijButton";
            this.WyslijButton.Size = new System.Drawing.Size(111, 41);
            this.WyslijButton.TabIndex = 3;
            this.WyslijButton.Text = "Wyślij";
            this.WyslijButton.UseVisualStyleBackColor = true;
            this.WyslijButton.Click += new System.EventHandler(this.WyslijButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Tekst";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 196);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Zakodowany tekst";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // NadajnikForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::SymulatorRS232.Properties.Resources.tlo3;
            this.ClientSize = new System.Drawing.Size(507, 359);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.WyslijButton);
            this.Controls.Add(this.KonwertujButton);
            this.Controls.Add(this.ZakodowanyTextBox);
            this.Controls.Add(this.WprowadzonyTextBox);
            this.Name = "NadajnikForm";
            this.Text = "Nadajnik";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox WprowadzonyTextBox;
        private System.Windows.Forms.TextBox ZakodowanyTextBox;
        private System.Windows.Forms.Button KonwertujButton;
        private System.Windows.Forms.Button WyslijButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

