namespace Whanjuay
{
    partial class ContactPage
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
            this.resetpw = new Guna.UI2.WinForms.Guna2Panel();
            this.SuspendLayout();
            // 
            // resetpw
            // 
            this.resetpw.BackgroundImage = global::Whanjuay.Properties.Resources.K_PRA__1556_x_884_px___1_;
            this.resetpw.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.resetpw.Dock = System.Windows.Forms.DockStyle.Fill;
            this.resetpw.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.resetpw.Location = new System.Drawing.Point(0, 0);
            this.resetpw.Name = "resetpw";
            this.resetpw.Size = new System.Drawing.Size(1264, 681);
            this.resetpw.TabIndex = 1;
            this.resetpw.Paint += new System.Windows.Forms.PaintEventHandler(this.resetpw_Paint);
            // 
            // ContactPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.resetpw);
            this.Name = "ContactPage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ContactPage";
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel resetpw;
    }
}