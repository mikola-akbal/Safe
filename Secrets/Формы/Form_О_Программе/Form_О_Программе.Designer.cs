namespace Секреты.Формы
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
			this.Button_OK = new System.Windows.Forms.Button();
			this.PictureBox_Иконка_Приложения = new System.Windows.Forms.PictureBox();
			this.TextBox_О_Программе = new System.Windows.Forms.TextBox();
			((System.ComponentModel.ISupportInitialize)(this.PictureBox_Иконка_Приложения)).BeginInit();
			this.SuspendLayout();
			// 
			// Button_OK
			// 
			this.Button_OK.Location = new System.Drawing.Point(11, 123);
			this.Button_OK.Name = "Button_OK";
			this.Button_OK.Size = new System.Drawing.Size(102, 102);
			this.Button_OK.TabIndex = 0;
			this.Button_OK.Text = "OK";
			this.Button_OK.UseVisualStyleBackColor = true;
			this.Button_OK.Click += new System.EventHandler(this.Button_OK_Click);
			// 
			// PictureBox_Иконка_Приложения
			// 
			this.PictureBox_Иконка_Приложения.Image = global::Секреты.Properties.Resources.Картинка_Приложения_100;
			this.PictureBox_Иконка_Приложения.Location = new System.Drawing.Point(12, 12);
			this.PictureBox_Иконка_Приложения.Name = "PictureBox_Иконка_Приложения";
			this.PictureBox_Иконка_Приложения.Size = new System.Drawing.Size(100, 100);
			this.PictureBox_Иконка_Приложения.TabIndex = 1;
			this.PictureBox_Иконка_Приложения.TabStop = false;
			// 
			// TextBox_О_Программе
			// 
			this.TextBox_О_Программе.Location = new System.Drawing.Point(124, 12);
			this.TextBox_О_Программе.Multiline = true;
			this.TextBox_О_Программе.Name = "TextBox_О_Программе";
			this.TextBox_О_Программе.ReadOnly = true;
			this.TextBox_О_Программе.ScrollBars = System.Windows.Forms.ScrollBars.Both;
			this.TextBox_О_Программе.Size = new System.Drawing.Size(408, 212);
			this.TextBox_О_Программе.TabIndex = 2;
			// 
			// Form_О_Программе
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(544, 236);
			this.Controls.Add(this.TextBox_О_Программе);
			this.Controls.Add(this.PictureBox_Иконка_Приложения);
			this.Controls.Add(this.Button_OK);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "Form_О_Программе";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "О программе Секреты";
			((System.ComponentModel.ISupportInitialize)(this.PictureBox_Иконка_Приложения)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Button Button_OK;
		private System.Windows.Forms.PictureBox PictureBox_Иконка_Приложения;
		private System.Windows.Forms.TextBox TextBox_О_Программе;
	}
}