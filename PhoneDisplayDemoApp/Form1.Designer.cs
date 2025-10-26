namespace PhoneDisplayDemoApp
{
    partial class Form1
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
            this.btnApple = new System.Windows.Forms.Button();
            this.btnSamsung = new System.Windows.Forms.Button();
            this.btnXiaomi = new System.Windows.Forms.Button();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.textBoxInfo = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // btnApple
            // 
            this.btnApple.Location = new System.Drawing.Point(1093, 121);
            this.btnApple.Name = "btnApple";
            this.btnApple.Size = new System.Drawing.Size(75, 23);
            this.btnApple.TabIndex = 0;
            this.btnApple.Text = "Apple";
            this.btnApple.UseVisualStyleBackColor = true;
            this.btnApple.Click += new System.EventHandler(this.btnApple_Click);
            // 
            // btnSamsung
            // 
            this.btnSamsung.Location = new System.Drawing.Point(1093, 150);
            this.btnSamsung.Name = "btnSamsung";
            this.btnSamsung.Size = new System.Drawing.Size(75, 23);
            this.btnSamsung.TabIndex = 1;
            this.btnSamsung.Text = "Samsung";
            this.btnSamsung.UseVisualStyleBackColor = true;
            this.btnSamsung.Click += new System.EventHandler(this.btnSamsung_Click);
            // 
            // btnXiaomi
            // 
            this.btnXiaomi.Location = new System.Drawing.Point(1093, 179);
            this.btnXiaomi.Name = "btnXiaomi";
            this.btnXiaomi.Size = new System.Drawing.Size(75, 23);
            this.btnXiaomi.TabIndex = 2;
            this.btnXiaomi.Text = "Xiaomi";
            this.btnXiaomi.UseVisualStyleBackColor = true;
            this.btnXiaomi.Click += new System.EventHandler(this.btnXiaomi_Click);
            // 
            // pictureBoxLogo
            // 
            this.pictureBoxLogo.Location = new System.Drawing.Point(350, 81);
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(289, 287);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxLogo.TabIndex = 3;
            this.pictureBoxLogo.TabStop = false;
            // 
            // textBoxInfo
            // 
            this.textBoxInfo.Location = new System.Drawing.Point(697, 152);
            this.textBoxInfo.Multiline = true;
            this.textBoxInfo.Name = "textBoxInfo";
            this.textBoxInfo.ReadOnly = true;
            this.textBoxInfo.Size = new System.Drawing.Size(319, 209);
            this.textBoxInfo.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1417, 648);
            this.Controls.Add(this.textBoxInfo);
            this.Controls.Add(this.pictureBoxLogo);
            this.Controls.Add(this.btnXiaomi);
            this.Controls.Add(this.btnSamsung);
            this.Controls.Add(this.btnApple);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnApple;
        private System.Windows.Forms.Button btnSamsung;
        private System.Windows.Forms.Button btnXiaomi;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.TextBox textBoxInfo;
    }
}

