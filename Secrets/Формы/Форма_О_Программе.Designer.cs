namespace Секреты
{
	partial class Форма_О_Программе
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
			this.LockerPictureBox = new System.Windows.Forms.PictureBox();
			this.Кнопка_OK = new System.Windows.Forms.Button();
			this.Поле_О_Программе = new System.Windows.Forms.TextBox();
			((System.ComponentModel.ISupportInitialize)(this.LockerPictureBox)).BeginInit();
			this.SuspendLayout();
			// 
			// LockerPictureBox
			// 
			this.LockerPictureBox.Image = global::Секреты.Properties.Resources.ApplicationImage;
			this.LockerPictureBox.Location = new System.Drawing.Point(12, 12);
			this.LockerPictureBox.Name = "LockerPictureBox";
			this.LockerPictureBox.Size = new System.Drawing.Size(64, 64);
			this.LockerPictureBox.TabIndex = 0;
			this.LockerPictureBox.TabStop = false;
			// 
			// Кнопка_OK
			// 
			this.Кнопка_OK.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.Кнопка_OK.Location = new System.Drawing.Point(12, 109);
			this.Кнопка_OK.Name = "Кнопка_OK";
			this.Кнопка_OK.Size = new System.Drawing.Size(64, 64);
			this.Кнопка_OK.TabIndex = 3;
			this.Кнопка_OK.Text = "OK";
			this.Кнопка_OK.UseVisualStyleBackColor = true;
			// 
			// Поле_О_Программе
			// 
			this.Поле_О_Программе.Location = new System.Drawing.Point(90, 12);
			this.Поле_О_Программе.Multiline = true;
			this.Поле_О_Программе.Name = "Поле_О_Программе";
			this.Поле_О_Программе.ReadOnly = true;
			this.Поле_О_Программе.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.Поле_О_Программе.Size = new System.Drawing.Size(404, 161);
			this.Поле_О_Программе.TabIndex = 4;
			this.Поле_О_Программе.Text = "Текст в коде";
			// 
			// Форма_О_Программе
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(506, 185);
			this.Controls.Add(this.Поле_О_Программе);
			this.Controls.Add(this.Кнопка_OK);
			this.Controls.Add(this.LockerPictureBox);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "Форма_О_Программе";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Про Секреты";
			((System.ComponentModel.ISupportInitialize)(this.LockerPictureBox)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.PictureBox LockerPictureBox;
		private System.Windows.Forms.Button Кнопка_OK;
		private System.Windows.Forms.TextBox Поле_О_Программе;
	}
}
