namespace Safe.Формы
{
	partial class Form_TOTP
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
			Button_Скопировать_И_Закрыть = new Button();
			TextBox_TOTP = new TextBox();
			SuspendLayout();
			// 
			// Button_Скопировать_И_Закрыть
			// 
			Button_Скопировать_И_Закрыть.Image = Properties.Resources.Копировать_16;
			Button_Скопировать_И_Закрыть.Location = new Point(11, 63);
			Button_Скопировать_И_Закрыть.Name = "Button_Скопировать_И_Закрыть";
			Button_Скопировать_И_Закрыть.Size = new Size(147, 36);
			Button_Скопировать_И_Закрыть.TabIndex = 1;
			Button_Скопировать_И_Закрыть.UseVisualStyleBackColor = true;
			Button_Скопировать_И_Закрыть.Click += Button_Скопировать_И_Закрыть_Click;
			// 
			// TextBox_TOTP
			// 
			TextBox_TOTP.Font = new Font("Courier New", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
			TextBox_TOTP.Location = new Point(12, 12);
			TextBox_TOTP.Name = "TextBox_TOTP";
			TextBox_TOTP.PasswordChar = '●';
			TextBox_TOTP.ReadOnly = true;
			TextBox_TOTP.Size = new Size(145, 40);
			TextBox_TOTP.TabIndex = 2;
			TextBox_TOTP.TextAlign = HorizontalAlignment.Center;
			// 
			// Form_TOTP
			// 
			AutoScaleDimensions = new SizeF(9F, 17F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(169, 110);
			Controls.Add(TextBox_TOTP);
			Controls.Add(Button_Скопировать_И_Закрыть);
			Font = new Font("Courier New", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Margin = new Padding(4, 3, 4, 3);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "Form_TOTP";
			StartPosition = FormStartPosition.CenterParent;
			Text = "TOTP";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Button Button_Скопировать_И_Закрыть;
		private TextBox TextBox_TOTP;
	}
}