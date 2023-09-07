namespace
Safe.Формы
{
	partial class Form_Генерирование_Пароля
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
			Button_Отмена = new Button();
			TextBox_Длина = new TextBox();
			Label_Длина = new Label();
			CheckBox_Большие_Латинские = new CheckBox();
			GroupBox_Алфавит = new GroupBox();
			CheckBox_Обратный_Слэш = new CheckBox();
			CheckBox_Одинарная_Кавычка = new CheckBox();
			CheckBox_Двойная_Кавычка = new CheckBox();
			CheckBox_Числа = new CheckBox();
			CheckBox_Специальные = new CheckBox();
			CheckBox_Маленькие_Латинские = new CheckBox();
			CheckBox_Подчёркивание = new CheckBox();
			GroupBox_Алфавит.SuspendLayout();
			SuspendLayout();
			// 
			// Button_OK
			// 
			Button_OK.Location = new Point(11, 186);
			Button_OK.Name = "Button_OK";
			Button_OK.Size = new Size(117, 36);
			Button_OK.TabIndex = 0;
			Button_OK.Text = "OK";
			Button_OK.UseVisualStyleBackColor = true;
			Button_OK.Click += Button_OK_Click;
			// 
			// Button_Отмена
			// 
			Button_Отмена.Location = new Point(138, 186);
			Button_Отмена.Name = "Button_Отмена";
			Button_Отмена.Size = new Size(117, 36);
			Button_Отмена.TabIndex = 1;
			Button_Отмена.Text = "Отмена";
			Button_Отмена.UseVisualStyleBackColor = true;
			Button_Отмена.Click += Button_Отмена_Click;
			// 
			// TextBox_Длина
			// 
			TextBox_Длина.ForeColor = Color.Green;
			TextBox_Длина.Location = new Point(144, 12);
			TextBox_Длина.Name = "TextBox_Длина";
			TextBox_Длина.Size = new Size(110, 24);
			TextBox_Длина.TabIndex = 2;
			TextBox_Длина.TextAlign = HorizontalAlignment.Center;
			TextBox_Длина.KeyPress += TextBox_Длина_KeyPress;
			// 
			// Label_Длина
			// 
			Label_Длина.AutoSize = true;
			Label_Длина.Location = new Point(13, 15);
			Label_Длина.Name = "Label_Длина";
			Label_Длина.Size = new Size(125, 17);
			Label_Длина.TabIndex = 3;
			Label_Длина.Text = "Длина пароля:";
			// 
			// CheckBox_Большие_Латинские
			// 
			CheckBox_Большие_Латинские.AutoSize = true;
			CheckBox_Большие_Латинские.Location = new Point(13, 23);
			CheckBox_Большие_Латинские.Name = "CheckBox_Большие_Латинские";
			CheckBox_Большие_Латинские.Size = new Size(72, 21);
			CheckBox_Большие_Латинские.TabIndex = 5;
			CheckBox_Большие_Латинские.Text = "A...Z";
			CheckBox_Большие_Латинские.UseVisualStyleBackColor = true;
			CheckBox_Большие_Латинские.Click += CheckBox_Большие_Латинские_Click;
			// 
			// GroupBox_Алфавит
			// 
			GroupBox_Алфавит.Controls.Add(CheckBox_Обратный_Слэш);
			GroupBox_Алфавит.Controls.Add(CheckBox_Одинарная_Кавычка);
			GroupBox_Алфавит.Controls.Add(CheckBox_Двойная_Кавычка);
			GroupBox_Алфавит.Controls.Add(CheckBox_Числа);
			GroupBox_Алфавит.Controls.Add(CheckBox_Специальные);
			GroupBox_Алфавит.Controls.Add(CheckBox_Маленькие_Латинские);
			GroupBox_Алфавит.Controls.Add(CheckBox_Подчёркивание);
			GroupBox_Алфавит.Controls.Add(CheckBox_Большие_Латинские);
			GroupBox_Алфавит.Location = new Point(12, 40);
			GroupBox_Алфавит.Name = "GroupBox_Алфавит";
			GroupBox_Алфавит.Size = new Size(242, 136);
			GroupBox_Алфавит.TabIndex = 6;
			GroupBox_Алфавит.TabStop = false;
			GroupBox_Алфавит.Text = "Алфавит";
			// 
			// CheckBox_Обратный_Слэш
			// 
			CheckBox_Обратный_Слэш.AutoSize = true;
			CheckBox_Обратный_Слэш.Location = new Point(103, 104);
			CheckBox_Обратный_Слэш.Name = "CheckBox_Обратный_Слэш";
			CheckBox_Обратный_Слэш.Size = new Size(36, 21);
			CheckBox_Обратный_Слэш.TabIndex = 13;
			CheckBox_Обратный_Слэш.Text = "\\";
			CheckBox_Обратный_Слэш.UseVisualStyleBackColor = true;
			CheckBox_Обратный_Слэш.Click += CheckBox_Обратный_Слэш_Click;
			// 
			// CheckBox_Одинарная_Кавычка
			// 
			CheckBox_Одинарная_Кавычка.AutoSize = true;
			CheckBox_Одинарная_Кавычка.Location = new Point(103, 77);
			CheckBox_Одинарная_Кавычка.Name = "CheckBox_Одинарная_Кавычка";
			CheckBox_Одинарная_Кавычка.Size = new Size(36, 21);
			CheckBox_Одинарная_Кавычка.TabIndex = 12;
			CheckBox_Одинарная_Кавычка.Text = "'";
			CheckBox_Одинарная_Кавычка.UseVisualStyleBackColor = true;
			CheckBox_Одинарная_Кавычка.Click += CheckBox_Одинарная_Кавычка_Click;
			// 
			// CheckBox_Двойная_Кавычка
			// 
			CheckBox_Двойная_Кавычка.AutoSize = true;
			CheckBox_Двойная_Кавычка.Location = new Point(103, 50);
			CheckBox_Двойная_Кавычка.Name = "CheckBox_Двойная_Кавычка";
			CheckBox_Двойная_Кавычка.Size = new Size(36, 21);
			CheckBox_Двойная_Кавычка.TabIndex = 11;
			CheckBox_Двойная_Кавычка.Text = "\"";
			CheckBox_Двойная_Кавычка.UseVisualStyleBackColor = true;
			CheckBox_Двойная_Кавычка.Click += CheckBox_Двойная_Кавычка_Click;
			// 
			// CheckBox_Числа
			// 
			CheckBox_Числа.AutoSize = true;
			CheckBox_Числа.Location = new Point(13, 77);
			CheckBox_Числа.Name = "CheckBox_Числа";
			CheckBox_Числа.Size = new Size(72, 21);
			CheckBox_Числа.TabIndex = 9;
			CheckBox_Числа.Text = "0...9";
			CheckBox_Числа.UseVisualStyleBackColor = true;
			CheckBox_Числа.Click += CheckBox_Числа_Click;
			// 
			// CheckBox_Специальные
			// 
			CheckBox_Специальные.AutoSize = true;
			CheckBox_Специальные.Location = new Point(103, 23);
			CheckBox_Специальные.Name = "CheckBox_Специальные";
			CheckBox_Специальные.Size = new Size(135, 21);
			CheckBox_Специальные.TabIndex = 8;
			CheckBox_Специальные.Text = "!@#$...&&*()+";
			CheckBox_Специальные.UseVisualStyleBackColor = true;
			CheckBox_Специальные.Click += CheckBox_Специальные_Click;
			// 
			// CheckBox_Маленькие_Латинские
			// 
			CheckBox_Маленькие_Латинские.AutoSize = true;
			CheckBox_Маленькие_Латинские.Location = new Point(13, 50);
			CheckBox_Маленькие_Латинские.Name = "CheckBox_Маленькие_Латинские";
			CheckBox_Маленькие_Латинские.Size = new Size(72, 21);
			CheckBox_Маленькие_Латинские.TabIndex = 7;
			CheckBox_Маленькие_Латинские.Text = "a...z";
			CheckBox_Маленькие_Латинские.UseVisualStyleBackColor = true;
			CheckBox_Маленькие_Латинские.Click += CheckBox_Маленькие_Латинские_Click;
			// 
			// CheckBox_Подчёркивание
			// 
			CheckBox_Подчёркивание.AutoSize = true;
			CheckBox_Подчёркивание.Location = new Point(13, 104);
			CheckBox_Подчёркивание.Name = "CheckBox_Подчёркивание";
			CheckBox_Подчёркивание.Size = new Size(36, 21);
			CheckBox_Подчёркивание.TabIndex = 6;
			CheckBox_Подчёркивание.Text = "_";
			CheckBox_Подчёркивание.UseVisualStyleBackColor = true;
			CheckBox_Подчёркивание.Click += CheckBox_Подчёркивание_Click;
			// 
			// Form_Генерирование_Пароля
			// 
			AutoScaleDimensions = new SizeF(9F, 17F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(266, 233);
			Controls.Add(GroupBox_Алфавит);
			Controls.Add(Label_Длина);
			Controls.Add(TextBox_Длина);
			Controls.Add(Button_Отмена);
			Controls.Add(Button_OK);
			Font = new Font("Courier New", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Margin = new Padding(4);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "Form_Генерирование_Пароля";
			ShowInTaskbar = false;
			StartPosition = FormStartPosition.CenterParent;
			Text = "Генерирование пароля";
			FormClosing += Form_Генерирование_Пароля_FormClosing;
			GroupBox_Алфавит.ResumeLayout(false);
			GroupBox_Алфавит.PerformLayout();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Button Button_OK;
		private Button Button_Отмена;
		private TextBox TextBox_Длина;
		private Label Label_Длина;
		private CheckBox CheckBox_Большие_Латинские;
		private GroupBox GroupBox_Алфавит;
		private CheckBox CheckBox_Числа;
		private CheckBox CheckBox_Специальные;
		private CheckBox CheckBox_Маленькие_Латинские;
		private CheckBox CheckBox_Подчёркивание;
		private CheckBox CheckBox_Обратный_Слэш;
		private CheckBox CheckBox_Одинарная_Кавычка;
		private CheckBox CheckBox_Двойная_Кавычка;
	}
}