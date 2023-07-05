namespace Сейф.Формы
{
	partial class Form_Сообщение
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
			this.Button_Отмена = new System.Windows.Forms.Button();
			this.Button_Да = new System.Windows.Forms.Button();
			this.Button_Нет = new System.Windows.Forms.Button();
			this.Label_Текст = new System.Windows.Forms.Label();
			this.PictureBox_Первый = new System.Windows.Forms.PictureBox();
			this.PictureBox_Второй = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)(this.PictureBox_Первый)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.PictureBox_Второй)).BeginInit();
			this.SuspendLayout();
			// 
			// Button_OK
			// 
			this.Button_OK.Location = new System.Drawing.Point(12, 109);
			this.Button_OK.Name = "Button_OK";
			this.Button_OK.Size = new System.Drawing.Size(140, 36);
			this.Button_OK.TabIndex = 0;
			this.Button_OK.Text = "OK";
			this.Button_OK.UseVisualStyleBackColor = true;
			this.Button_OK.Visible = false;
			// 
			// Button_Отмена
			// 
			this.Button_Отмена.Location = new System.Drawing.Point(304, 163);
			this.Button_Отмена.Name = "Button_Отмена";
			this.Button_Отмена.Size = new System.Drawing.Size(140, 36);
			this.Button_Отмена.TabIndex = 1;
			this.Button_Отмена.Text = "Отмена";
			this.Button_Отмена.UseVisualStyleBackColor = true;
			this.Button_Отмена.Visible = false;
			// 
			// Button_Да
			// 
			this.Button_Да.Location = new System.Drawing.Point(12, 163);
			this.Button_Да.Name = "Button_Да";
			this.Button_Да.Size = new System.Drawing.Size(140, 36);
			this.Button_Да.TabIndex = 2;
			this.Button_Да.Text = "Да";
			this.Button_Да.UseVisualStyleBackColor = true;
			this.Button_Да.Visible = false;
			// 
			// Button_Нет
			// 
			this.Button_Нет.Location = new System.Drawing.Point(158, 163);
			this.Button_Нет.Name = "Button_Нет";
			this.Button_Нет.Size = new System.Drawing.Size(140, 36);
			this.Button_Нет.TabIndex = 3;
			this.Button_Нет.Text = "Нет";
			this.Button_Нет.UseVisualStyleBackColor = true;
			this.Button_Нет.Visible = false;
			// 
			// Label_Текст
			// 
			this.Label_Текст.AutoSize = true;
			this.Label_Текст.Location = new System.Drawing.Point(155, 32);
			this.Label_Текст.Name = "Label_Текст";
			this.Label_Текст.Size = new System.Drawing.Size(89, 17);
			this.Label_Текст.TabIndex = 4;
			this.Label_Текст.Text = "Сообщение";
			// 
			// PictureBox_Первый
			// 
			this.PictureBox_Первый.Location = new System.Drawing.Point(12, 12);
			this.PictureBox_Первый.Name = "PictureBox_Первый";
			this.PictureBox_Первый.Size = new System.Drawing.Size(58, 58);
			this.PictureBox_Первый.TabIndex = 5;
			this.PictureBox_Первый.TabStop = false;
			this.PictureBox_Первый.Visible = false;
			// 
			// PictureBox_Второй
			// 
			this.PictureBox_Второй.Location = new System.Drawing.Point(76, 12);
			this.PictureBox_Второй.Name = "PictureBox_Второй";
			this.PictureBox_Второй.Size = new System.Drawing.Size(58, 58);
			this.PictureBox_Второй.TabIndex = 6;
			this.PictureBox_Второй.TabStop = false;
			this.PictureBox_Второй.Visible = false;
			// 
			// Form_Сообщение
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(470, 225);
			this.Controls.Add(this.PictureBox_Второй);
			this.Controls.Add(this.PictureBox_Первый);
			this.Controls.Add(this.Label_Текст);
			this.Controls.Add(this.Button_Нет);
			this.Controls.Add(this.Button_Да);
			this.Controls.Add(this.Button_Отмена);
			this.Controls.Add(this.Button_OK);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "Form_Сообщение";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Сообщение";
			((System.ComponentModel.ISupportInitialize)(this.PictureBox_Первый)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.PictureBox_Второй)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Button Button_OK;
		private System.Windows.Forms.Button Button_Отмена;
		private System.Windows.Forms.Button Button_Да;
		private System.Windows.Forms.Button Button_Нет;
		private System.Windows.Forms.Label Label_Текст;
		private System.Windows.Forms.PictureBox PictureBox_Первый;
		private System.Windows.Forms.PictureBox PictureBox_Второй;
	}
}