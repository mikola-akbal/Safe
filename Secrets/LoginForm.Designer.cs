namespace Secrets
{
	partial class LoginForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
			this.EnterPasswordLabel = new System.Windows.Forms.Label();
			this.PasswordTextBox = new System.Windows.Forms.TextBox();
			this.EnterButton = new System.Windows.Forms.Button();
			this.CloseButton = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// EnterPasswordLabel
			// 
			this.EnterPasswordLabel.AutoSize = true;
			this.EnterPasswordLabel.Location = new System.Drawing.Point(12, 9);
			this.EnterPasswordLabel.Name = "EnterPasswordLabel";
			this.EnterPasswordLabel.Size = new System.Drawing.Size(143, 17);
			this.EnterPasswordLabel.TabIndex = 0;
			this.EnterPasswordLabel.Text = "Vvedit̆ parol̆:";
			// 
			// PasswordTextBox
			// 
			this.PasswordTextBox.ForeColor = System.Drawing.Color.Navy;
			this.PasswordTextBox.Location = new System.Drawing.Point(12, 29);
			this.PasswordTextBox.Name = "PasswordTextBox";
			this.PasswordTextBox.PasswordChar = '●';
			this.PasswordTextBox.Size = new System.Drawing.Size(236, 24);
			this.PasswordTextBox.TabIndex = 1;
			this.PasswordTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// EnterButton
			// 
			this.EnterButton.Location = new System.Drawing.Point(12, 66);
			this.EnterButton.Name = "EnterButton";
			this.EnterButton.Size = new System.Drawing.Size(112, 32);
			this.EnterButton.TabIndex = 2;
			this.EnterButton.Text = "Uviyti";
			this.EnterButton.UseVisualStyleBackColor = true;
			this.EnterButton.Click += new System.EventHandler(this.EnterButton_Click);
			// 
			// CloseButton
			// 
			this.CloseButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.CloseButton.Location = new System.Drawing.Point(136, 66);
			this.CloseButton.Name = "CloseButton";
			this.CloseButton.Size = new System.Drawing.Size(112, 32);
			this.CloseButton.TabIndex = 3;
			this.CloseButton.Text = "Vidmina";
			this.CloseButton.UseVisualStyleBackColor = true;
			this.CloseButton.Click += new System.EventHandler(this.CloseButton_Click);
			// 
			// LoginForm
			// 
			this.AcceptButton = this.EnterButton;
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.CloseButton;
			this.ClientSize = new System.Drawing.Size(261, 111);
			this.Controls.Add(this.EnterButton);
			this.Controls.Add(this.PasswordTextBox);
			this.Controls.Add(this.EnterPasswordLabel);
			this.Controls.Add(this.CloseButton);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximizeBox = false;
			this.Name = "LoginForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Sekretȋ - vhid";
			this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.LoginForm_FormClosed);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label EnterPasswordLabel;
		private System.Windows.Forms.TextBox PasswordTextBox;
		private System.Windows.Forms.Button EnterButton;
		private System.Windows.Forms.Button CloseButton;
	}
}