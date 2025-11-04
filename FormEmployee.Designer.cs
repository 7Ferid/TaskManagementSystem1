namespace TaskManagementSystem1
{
    partial class FormEmployee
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
            this.lblAd = new System.Windows.Forms.Label();
            this.lstTapshiriqlar = new System.Windows.Forms.ListBox();
            this.txtNetice = new System.Windows.Forms.TextBox();
            this.btnNeticeYaz = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(354, 29);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(81, 16);
            this.lblAd.TabIndex = 0;
            this.lblAd.Text = "ISCI PANELI";
            // 
            // lstTapshiriqlar
            // 
            this.lstTapshiriqlar.FormattingEnabled = true;
            this.lstTapshiriqlar.ItemHeight = 16;
            this.lstTapshiriqlar.Location = new System.Drawing.Point(357, 74);
            this.lstTapshiriqlar.Name = "lstTapshiriqlar";
            this.lstTapshiriqlar.Size = new System.Drawing.Size(120, 84);
            this.lstTapshiriqlar.TabIndex = 1;
            // 
            // txtNetice
            // 
            this.txtNetice.Location = new System.Drawing.Point(357, 184);
            this.txtNetice.Multiline = true;
            this.txtNetice.Name = "txtNetice";
            this.txtNetice.Size = new System.Drawing.Size(100, 22);
            this.txtNetice.TabIndex = 2;
            // 
            // btnNeticeYaz
            // 
            this.btnNeticeYaz.Location = new System.Drawing.Point(378, 236);
            this.btnNeticeYaz.Name = "btnNeticeYaz";
            this.btnNeticeYaz.Size = new System.Drawing.Size(75, 23);
            this.btnNeticeYaz.TabIndex = 3;
            this.btnNeticeYaz.Text = "neticeni gonder";
            this.btnNeticeYaz.UseVisualStyleBackColor = true;
            // 
            // FormEmployee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnNeticeYaz);
            this.Controls.Add(this.txtNetice);
            this.Controls.Add(this.lstTapshiriqlar);
            this.Controls.Add(this.lblAd);
            this.Name = "FormEmployee";
            this.Text = "FormEmployee";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.ListBox lstTapshiriqlar;
        private System.Windows.Forms.TextBox txtNetice;
        private System.Windows.Forms.Button btnNeticeYaz;
    }
}