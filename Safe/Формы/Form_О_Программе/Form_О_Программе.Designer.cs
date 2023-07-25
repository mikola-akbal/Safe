namespace Safe.Формы
{
	partial class Form_О_Программе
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
			Button_OK = new Button();
			PictureBox_Иконка_Приложения = new PictureBox();
			TextBox_О_Программе = new TextBox();
			((System.ComponentModel.ISupportInitialize)PictureBox_Иконка_Приложения).BeginInit();
			SuspendLayout();
			// 
			// Button_OK
			// 
			Button_OK.Location = new Point(11, 123);
			Button_OK.Name = "Button_OK";
			Button_OK.Size = new Size(102, 102);
			Button_OK.TabIndex = 0;
			Button_OK.Text = "OK";
			Button_OK.UseVisualStyleBackColor = true;
			Button_OK.Click += Button_OK_Click;
			// 
			// PictureBox_Иконка_Приложения
			// 
			PictureBox_Иконка_Приложения.Image = Properties.Resources.Картинка_Приложения_100;
			PictureBox_Иконка_Приложения.Location = new Point(12, 12);
			PictureBox_Иконка_Приложения.Name = "PictureBox_Иконка_Приложения";
			PictureBox_Иконка_Приложения.Size = new Size(100, 100);
			PictureBox_Иконка_Приложения.TabIndex = 1;
			PictureBox_Иконка_Приложения.TabStop = false;
			// 
			// TextBox_О_Программе
			// 
			TextBox_О_Программе.Location = new Point(124, 12);
			TextBox_О_Программе.Multiline = true;
			TextBox_О_Программе.Name = "TextBox_О_Программе";
			TextBox_О_Программе.ReadOnly = true;
			TextBox_О_Программе.ScrollBars = ScrollBars.Both;
			TextBox_О_Программе.Size = new Size(408, 212);
			TextBox_О_Программе.TabIndex = 2;
			// 
			// Form_О_Программе
			// 
			AutoScaleDimensions = new SizeF(9F, 17F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(544, 236);
			Controls.Add(TextBox_О_Программе);
			Controls.Add(PictureBox_Иконка_Приложения);
			Controls.Add(Button_OK);
			Font = new Font("Courier New", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Margin = new Padding(4);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "Form_О_Программе";
			ShowInTaskbar = false;
			StartPosition = FormStartPosition.CenterParent;
			Text = "О программе Safe";
			((System.ComponentModel.ISupportInitialize)PictureBox_Иконка_Приложения).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Button Button_OK;
		private PictureBox PictureBox_Иконка_Приложения;
		private TextBox TextBox_О_Программе;
	}
}