namespace Secrets
{
	partial class AboutForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutForm));
			this.LockerPictureBox = new System.Windows.Forms.PictureBox();
			this.OKButton = new System.Windows.Forms.Button();
			this.AboutTextBox = new System.Windows.Forms.TextBox();
			((System.ComponentModel.ISupportInitialize)(this.LockerPictureBox)).BeginInit();
			this.SuspendLayout();
			// 
			// LockerPictureBox
			// 
			this.LockerPictureBox.Image = global::Secrets.PublicResources.ApplicationImage;
			this.LockerPictureBox.Location = new System.Drawing.Point(12, 12);
			this.LockerPictureBox.Name = "LockerPictureBox";
			this.LockerPictureBox.Size = new System.Drawing.Size(64, 64);
			this.LockerPictureBox.TabIndex = 0;
			this.LockerPictureBox.TabStop = false;
			// 
			// OKButton
			// 
			this.OKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.OKButton.Location = new System.Drawing.Point(12, 109);
			this.OKButton.Name = "OKButton";
			this.OKButton.Size = new System.Drawing.Size(64, 64);
			this.OKButton.TabIndex = 3;
			this.OKButton.Text = "OK";
			this.OKButton.UseVisualStyleBackColor = true;
			// 
			// AboutTextBox
			// 
			this.AboutTextBox.Location = new System.Drawing.Point(90, 12);
			this.AboutTextBox.Multiline = true;
			this.AboutTextBox.Name = "AboutTextBox";
			this.AboutTextBox.ReadOnly = true;
			this.AboutTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.AboutTextBox.Size = new System.Drawing.Size(404, 161);
			this.AboutTextBox.TabIndex = 4;
			this.AboutTextBox.Text = "Secrets, EmmiSoft © 2020\r\n\r\nИспользуецца EmmiSoft.Cryptography.SingleUniquePacket" +
    " (SHA2-512 — генерирование хэша пароля, AES-256 Random Delta — шифрование)";
			// 
			// AboutForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(506, 185);
			this.Controls.Add(this.AboutTextBox);
			this.Controls.Add(this.OKButton);
			this.Controls.Add(this.LockerPictureBox);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "AboutForm";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Про Секреты";
			((System.ComponentModel.ISupportInitialize)(this.LockerPictureBox)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.PictureBox LockerPictureBox;
		private System.Windows.Forms.Button OKButton;
		private System.Windows.Forms.TextBox AboutTextBox;
	}
}