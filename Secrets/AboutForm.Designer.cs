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
			this.AboutLabel = new System.Windows.Forms.Label();
			this.OKButton = new System.Windows.Forms.Button();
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
			// AboutLabel
			// 
			this.AboutLabel.AutoSize = true;
			this.AboutLabel.Location = new System.Drawing.Point(94, 12);
			this.AboutLabel.Name = "AboutLabel";
			this.AboutLabel.Size = new System.Drawing.Size(314, 85);
			this.AboutLabel.TabIndex = 1;
			this.AboutLabel.Text = "SHA2-512 — generuvannă héṡa parolă\r\n\r\nAES-256 Random Delta — ṡȋfruvannă\r\n\r" +
    "\n© EmmiSoft, 2020";
			// 
			// OKButton
			// 
			this.OKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.OKButton.Location = new System.Drawing.Point(152, 110);
			this.OKButton.Name = "OKButton";
			this.OKButton.Size = new System.Drawing.Size(112, 32);
			this.OKButton.TabIndex = 3;
			this.OKButton.Text = "OK";
			this.OKButton.UseVisualStyleBackColor = true;
			// 
			// AboutForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(424, 154);
			this.Controls.Add(this.OKButton);
			this.Controls.Add(this.AboutLabel);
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
			this.Text = "Pro Sekretȋ";
			((System.ComponentModel.ISupportInitialize)(this.LockerPictureBox)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.PictureBox LockerPictureBox;
		private System.Windows.Forms.Label AboutLabel;
		private System.Windows.Forms.Button OKButton;
	}
}