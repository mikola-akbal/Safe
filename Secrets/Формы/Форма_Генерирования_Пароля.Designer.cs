namespace Secrets
{
	partial class Форма_Генерирования_Пароля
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Форма_Генерирования_Пароля));
			this.OKButton = new System.Windows.Forms.Button();
			this.CloseButton = new System.Windows.Forms.Button();
			this.LengthTextBox = new System.Windows.Forms.TextBox();
			this.LengthLabel = new System.Windows.Forms.Label();
			this.SymbolsLabel = new System.Windows.Forms.Label();
			this.LatinUpperCheckBox = new System.Windows.Forms.CheckBox();
			this.SymbolsGroupBox = new System.Windows.Forms.GroupBox();
			this.PasswordTextBox = new System.Windows.Forms.TextBox();
			this.NumbersCheckBox = new System.Windows.Forms.CheckBox();
			this.SpecialCheckBox = new System.Windows.Forms.CheckBox();
			this.LatinLowerCheckBox = new System.Windows.Forms.CheckBox();
			this.UnderlineCheckBox = new System.Windows.Forms.CheckBox();
			this.DoubleQuoteCheckBox = new System.Windows.Forms.CheckBox();
			this.SingleQuoteCheckBox = new System.Windows.Forms.CheckBox();
			this.BackSlashCheckBox = new System.Windows.Forms.CheckBox();
			this.SymbolsGroupBox.SuspendLayout();
			this.SuspendLayout();
			// 
			// OKButton
			// 
			this.OKButton.Location = new System.Drawing.Point(14, 191);
			this.OKButton.Name = "OKButton";
			this.OKButton.Size = new System.Drawing.Size(117, 30);
			this.OKButton.TabIndex = 0;
			this.OKButton.Text = "OK";
			this.OKButton.UseVisualStyleBackColor = true;
			this.OKButton.Click += new System.EventHandler(this.OKButton_Click);
			// 
			// CloseButton
			// 
			this.CloseButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.CloseButton.Location = new System.Drawing.Point(144, 191);
			this.CloseButton.Name = "CloseButton";
			this.CloseButton.Size = new System.Drawing.Size(117, 30);
			this.CloseButton.TabIndex = 1;
			this.CloseButton.Text = "Отмена";
			this.CloseButton.UseVisualStyleBackColor = true;
			// 
			// LengthTextBox
			// 
			this.LengthTextBox.ForeColor = System.Drawing.Color.Green;
			this.LengthTextBox.Location = new System.Drawing.Point(80, 12);
			this.LengthTextBox.Name = "LengthTextBox";
			this.LengthTextBox.Size = new System.Drawing.Size(94, 24);
			this.LengthTextBox.TabIndex = 2;
			this.LengthTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.LengthTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.LengthTextBox_KeyPress);
			// 
			// LengthLabel
			// 
			this.LengthLabel.AutoSize = true;
			this.LengthLabel.Location = new System.Drawing.Point(12, 15);
			this.LengthLabel.Name = "LengthLabel";
			this.LengthLabel.Size = new System.Drawing.Size(62, 17);
			this.LengthLabel.TabIndex = 3;
			this.LengthLabel.Text = "Длина:";
			// 
			// SymbolsLabel
			// 
			this.SymbolsLabel.AutoSize = true;
			this.SymbolsLabel.Location = new System.Drawing.Point(180, 15);
			this.SymbolsLabel.Name = "SymbolsLabel";
			this.SymbolsLabel.Size = new System.Drawing.Size(80, 17);
			this.SymbolsLabel.TabIndex = 4;
			this.SymbolsLabel.Text = "символов";
			// 
			// LatinUpperCheckBox
			// 
			this.LatinUpperCheckBox.AutoSize = true;
			this.LatinUpperCheckBox.Location = new System.Drawing.Point(14, 23);
			this.LatinUpperCheckBox.Name = "LatinUpperCheckBox";
			this.LatinUpperCheckBox.Size = new System.Drawing.Size(72, 21);
			this.LatinUpperCheckBox.TabIndex = 5;
			this.LatinUpperCheckBox.Text = "A...Z";
			this.LatinUpperCheckBox.UseVisualStyleBackColor = true;
			// 
			// SymbolsGroupBox
			// 
			this.SymbolsGroupBox.Controls.Add(this.BackSlashCheckBox);
			this.SymbolsGroupBox.Controls.Add(this.SingleQuoteCheckBox);
			this.SymbolsGroupBox.Controls.Add(this.DoubleQuoteCheckBox);
			this.SymbolsGroupBox.Controls.Add(this.PasswordTextBox);
			this.SymbolsGroupBox.Controls.Add(this.NumbersCheckBox);
			this.SymbolsGroupBox.Controls.Add(this.SpecialCheckBox);
			this.SymbolsGroupBox.Controls.Add(this.LatinLowerCheckBox);
			this.SymbolsGroupBox.Controls.Add(this.UnderlineCheckBox);
			this.SymbolsGroupBox.Controls.Add(this.LatinUpperCheckBox);
			this.SymbolsGroupBox.Location = new System.Drawing.Point(15, 42);
			this.SymbolsGroupBox.Name = "SymbolsGroupBox";
			this.SymbolsGroupBox.Size = new System.Drawing.Size(245, 136);
			this.SymbolsGroupBox.TabIndex = 6;
			this.SymbolsGroupBox.TabStop = false;
			this.SymbolsGroupBox.Text = "Символы";
			// 
			// PasswordTextBox
			// 
			this.PasswordTextBox.Location = new System.Drawing.Point(168, 61);
			this.PasswordTextBox.Name = "PasswordTextBox";
			this.PasswordTextBox.ReadOnly = true;
			this.PasswordTextBox.Size = new System.Drawing.Size(140, 24);
			this.PasswordTextBox.TabIndex = 10;
			this.PasswordTextBox.Text = "Скрытый пароль";
			this.PasswordTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.PasswordTextBox.Visible = false;
			// 
			// NumbersCheckBox
			// 
			this.NumbersCheckBox.AutoSize = true;
			this.NumbersCheckBox.Location = new System.Drawing.Point(14, 77);
			this.NumbersCheckBox.Name = "NumbersCheckBox";
			this.NumbersCheckBox.Size = new System.Drawing.Size(72, 21);
			this.NumbersCheckBox.TabIndex = 9;
			this.NumbersCheckBox.Text = "0...9";
			this.NumbersCheckBox.UseVisualStyleBackColor = true;
			// 
			// SpecialCheckBox
			// 
			this.SpecialCheckBox.AutoSize = true;
			this.SpecialCheckBox.Location = new System.Drawing.Point(104, 23);
			this.SpecialCheckBox.Name = "SpecialCheckBox";
			this.SpecialCheckBox.Size = new System.Drawing.Size(135, 21);
			this.SpecialCheckBox.TabIndex = 8;
			this.SpecialCheckBox.Text = "!@#$...&&*()+";
			this.SpecialCheckBox.UseVisualStyleBackColor = true;
			// 
			// LatinLowerCheckBox
			// 
			this.LatinLowerCheckBox.AutoSize = true;
			this.LatinLowerCheckBox.Location = new System.Drawing.Point(14, 50);
			this.LatinLowerCheckBox.Name = "LatinLowerCheckBox";
			this.LatinLowerCheckBox.Size = new System.Drawing.Size(72, 21);
			this.LatinLowerCheckBox.TabIndex = 7;
			this.LatinLowerCheckBox.Text = "a...z";
			this.LatinLowerCheckBox.UseVisualStyleBackColor = true;
			// 
			// UnderlineCheckBox
			// 
			this.UnderlineCheckBox.AutoSize = true;
			this.UnderlineCheckBox.Location = new System.Drawing.Point(14, 104);
			this.UnderlineCheckBox.Name = "UnderlineCheckBox";
			this.UnderlineCheckBox.Size = new System.Drawing.Size(36, 21);
			this.UnderlineCheckBox.TabIndex = 6;
			this.UnderlineCheckBox.Text = "_";
			this.UnderlineCheckBox.UseVisualStyleBackColor = true;
			// 
			// DoubleQuoteCheckBox
			// 
			this.DoubleQuoteCheckBox.AutoSize = true;
			this.DoubleQuoteCheckBox.Location = new System.Drawing.Point(104, 50);
			this.DoubleQuoteCheckBox.Name = "DoubleQuoteCheckBox";
			this.DoubleQuoteCheckBox.Size = new System.Drawing.Size(36, 21);
			this.DoubleQuoteCheckBox.TabIndex = 11;
			this.DoubleQuoteCheckBox.Text = "\"";
			this.DoubleQuoteCheckBox.UseVisualStyleBackColor = true;
			// 
			// SingleQuoteCheckBox
			// 
			this.SingleQuoteCheckBox.AutoSize = true;
			this.SingleQuoteCheckBox.Location = new System.Drawing.Point(104, 77);
			this.SingleQuoteCheckBox.Name = "SingleQuoteCheckBox";
			this.SingleQuoteCheckBox.Size = new System.Drawing.Size(36, 21);
			this.SingleQuoteCheckBox.TabIndex = 12;
			this.SingleQuoteCheckBox.Text = "\'";
			this.SingleQuoteCheckBox.UseVisualStyleBackColor = true;
			// 
			// BackSlashCheckBox
			// 
			this.BackSlashCheckBox.AutoSize = true;
			this.BackSlashCheckBox.Location = new System.Drawing.Point(104, 104);
			this.BackSlashCheckBox.Name = "BackSlashCheckBox";
			this.BackSlashCheckBox.Size = new System.Drawing.Size(36, 21);
			this.BackSlashCheckBox.TabIndex = 13;
			this.BackSlashCheckBox.Text = "\\";
			this.BackSlashCheckBox.UseVisualStyleBackColor = true;
			// 
			// Форма_Генерирования_Пароля
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(275, 235);
			this.Controls.Add(this.SymbolsGroupBox);
			this.Controls.Add(this.SymbolsLabel);
			this.Controls.Add(this.LengthLabel);
			this.Controls.Add(this.LengthTextBox);
			this.Controls.Add(this.CloseButton);
			this.Controls.Add(this.OKButton);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "Форма_Генерирования_Пароля";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Генерирование пароля";
			this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Форма_Генерирования_Пароля_FormClosed);
			this.Load += new System.EventHandler(this.Форма_Генерирования_Пароля_Load);
			this.SymbolsGroupBox.ResumeLayout(false);
			this.SymbolsGroupBox.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Button OKButton;
		private System.Windows.Forms.Button CloseButton;
		private System.Windows.Forms.TextBox LengthTextBox;
		private System.Windows.Forms.Label LengthLabel;
		private System.Windows.Forms.Label SymbolsLabel;
		private System.Windows.Forms.CheckBox LatinUpperCheckBox;
		private System.Windows.Forms.GroupBox SymbolsGroupBox;
		private System.Windows.Forms.CheckBox NumbersCheckBox;
		private System.Windows.Forms.CheckBox SpecialCheckBox;
		private System.Windows.Forms.CheckBox LatinLowerCheckBox;
		private System.Windows.Forms.CheckBox UnderlineCheckBox;
		public System.Windows.Forms.TextBox PasswordTextBox;
		private System.Windows.Forms.CheckBox BackSlashCheckBox;
		private System.Windows.Forms.CheckBox SingleQuoteCheckBox;
		private System.Windows.Forms.CheckBox DoubleQuoteCheckBox;
	}
}