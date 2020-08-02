namespace Секреты
{
	partial class Форма_Изменения_Пароля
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Форма_Изменения_Пароля));
			this.PreviousLabel = new System.Windows.Forms.Label();
			this.PreviousTextBox = new System.Windows.Forms.TextBox();
			this.NewLabel = new System.Windows.Forms.Label();
			this.NewTextBox = new System.Windows.Forms.TextBox();
			this.ConfirmLabel = new System.Windows.Forms.Label();
			this.ConfirmTextBox = new System.Windows.Forms.TextBox();
			this.ChangeButton = new System.Windows.Forms.Button();
			this.Кнопка_Закрыть = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// PreviousLabel
			// 
			this.PreviousLabel.AutoSize = true;
			this.PreviousLabel.Location = new System.Drawing.Point(12, 9);
			this.PreviousLabel.Name = "PreviousLabel";
			this.PreviousLabel.Size = new System.Drawing.Size(143, 17);
			this.PreviousLabel.TabIndex = 0;
			this.PreviousLabel.Text = "Текущий пароль:";
			// 
			// PreviousTextBox
			// 
			this.PreviousTextBox.ForeColor = System.Drawing.Color.ForestGreen;
			this.PreviousTextBox.Location = new System.Drawing.Point(12, 29);
			this.PreviousTextBox.Name = "PreviousTextBox";
			this.PreviousTextBox.PasswordChar = '●';
			this.PreviousTextBox.Size = new System.Drawing.Size(246, 24);
			this.PreviousTextBox.TabIndex = 1;
			this.PreviousTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// NewLabel
			// 
			this.NewLabel.AutoSize = true;
			this.NewLabel.Location = new System.Drawing.Point(12, 67);
			this.NewLabel.Name = "NewLabel";
			this.NewLabel.Size = new System.Drawing.Size(125, 17);
			this.NewLabel.TabIndex = 2;
			this.NewLabel.Text = "Новый пароль:";
			// 
			// NewTextBox
			// 
			this.NewTextBox.ForeColor = System.Drawing.Color.Blue;
			this.NewTextBox.Location = new System.Drawing.Point(12, 87);
			this.NewTextBox.Name = "NewTextBox";
			this.NewTextBox.PasswordChar = '●';
			this.NewTextBox.Size = new System.Drawing.Size(246, 24);
			this.NewTextBox.TabIndex = 3;
			this.NewTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// ConfirmLabel
			// 
			this.ConfirmLabel.AutoSize = true;
			this.ConfirmLabel.Location = new System.Drawing.Point(12, 123);
			this.ConfirmLabel.Name = "ConfirmLabel";
			this.ConfirmLabel.Size = new System.Drawing.Size(134, 17);
			this.ConfirmLabel.TabIndex = 4;
			this.ConfirmLabel.Text = "Подтверждение:";
			// 
			// ConfirmTextBox
			// 
			this.ConfirmTextBox.ForeColor = System.Drawing.Color.Blue;
			this.ConfirmTextBox.Location = new System.Drawing.Point(12, 143);
			this.ConfirmTextBox.Name = "ConfirmTextBox";
			this.ConfirmTextBox.PasswordChar = '●';
			this.ConfirmTextBox.Size = new System.Drawing.Size(246, 24);
			this.ConfirmTextBox.TabIndex = 5;
			this.ConfirmTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// ChangeButton
			// 
			this.ChangeButton.Location = new System.Drawing.Point(12, 182);
			this.ChangeButton.Name = "ChangeButton";
			this.ChangeButton.Size = new System.Drawing.Size(115, 32);
			this.ChangeButton.TabIndex = 6;
			this.ChangeButton.Text = "Сменить";
			this.ChangeButton.UseVisualStyleBackColor = true;
			this.ChangeButton.Click += new System.EventHandler(this.ChangeButton_Click);
			// 
			// Кнопка_Закрыть
			// 
			this.Кнопка_Закрыть.Location = new System.Drawing.Point(143, 182);
			this.Кнопка_Закрыть.Name = "Кнопка_Закрыть";
			this.Кнопка_Закрыть.Size = new System.Drawing.Size(115, 32);
			this.Кнопка_Закрыть.TabIndex = 7;
			this.Кнопка_Закрыть.Text = "Отмена";
			this.Кнопка_Закрыть.UseVisualStyleBackColor = true;
			this.Кнопка_Закрыть.Click += new System.EventHandler(this.Кнопка_Закрыть_Click);
			// 
			// Форма_Изменения_Пароля
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(273, 228);
			this.Controls.Add(this.Кнопка_Закрыть);
			this.Controls.Add(this.ChangeButton);
			this.Controls.Add(this.ConfirmTextBox);
			this.Controls.Add(this.ConfirmLabel);
			this.Controls.Add(this.NewTextBox);
			this.Controls.Add(this.NewLabel);
			this.Controls.Add(this.PreviousTextBox);
			this.Controls.Add(this.PreviousLabel);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "Форма_Изменения_Пароля";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Сменить пароль";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label PreviousLabel;
		private System.Windows.Forms.TextBox PreviousTextBox;
		private System.Windows.Forms.Label NewLabel;
		private System.Windows.Forms.TextBox NewTextBox;
		private System.Windows.Forms.Label ConfirmLabel;
		private System.Windows.Forms.TextBox ConfirmTextBox;
		private System.Windows.Forms.Button ChangeButton;
		private System.Windows.Forms.Button Кнопка_Закрыть;
	}
}