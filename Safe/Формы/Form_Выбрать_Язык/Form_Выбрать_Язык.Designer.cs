namespace Safe.Формы
{
	partial class Form_Выбрать_Язык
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
			Button_Сохранить = new Button();
			Button_Отмена = new Button();
			ComboBox_Языки = new ComboBox();
			pictureBox1 = new PictureBox();
			((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
			SuspendLayout();
			// 
			// Button_Сохранить
			// 
			Button_Сохранить.Location = new Point(94, 48);
			Button_Сохранить.Name = "Button_Сохранить";
			Button_Сохранить.Size = new Size(150, 36);
			Button_Сохранить.TabIndex = 3;
			Button_Сохранить.Text = "Save";
			Button_Сохранить.UseVisualStyleBackColor = true;
			Button_Сохранить.Click += Button_Сохранить_Click;
			// 
			// Button_Отмена
			// 
			Button_Отмена.Location = new Point(254, 48);
			Button_Отмена.Name = "Button_Отмена";
			Button_Отмена.Size = new Size(150, 36);
			Button_Отмена.TabIndex = 4;
			Button_Отмена.Text = "Cancel";
			Button_Отмена.UseVisualStyleBackColor = true;
			Button_Отмена.Click += Button_Отмена_Click;
			// 
			// ComboBox_Языки
			// 
			ComboBox_Языки.DropDownStyle = ComboBoxStyle.DropDownList;
			ComboBox_Языки.FormattingEnabled = true;
			ComboBox_Языки.Location = new Point(95, 12);
			ComboBox_Языки.Name = "ComboBox_Языки";
			ComboBox_Языки.Size = new Size(308, 25);
			ComboBox_Языки.TabIndex = 5;
			// 
			// pictureBox1
			// 
			pictureBox1.Image = Properties.Resources.Language_71;
			pictureBox1.Location = new Point(12, 12);
			pictureBox1.Name = "pictureBox1";
			pictureBox1.Size = new Size(71, 71);
			pictureBox1.TabIndex = 6;
			pictureBox1.TabStop = false;
			// 
			// Form_Выбрать_Язык
			// 
			AutoScaleDimensions = new SizeF(9F, 17F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(415, 95);
			Controls.Add(pictureBox1);
			Controls.Add(ComboBox_Языки);
			Controls.Add(Button_Отмена);
			Controls.Add(Button_Сохранить);
			Font = new Font("Courier New", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Margin = new Padding(4, 3, 4, 3);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "Form_Выбрать_Язык";
			StartPosition = FormStartPosition.CenterParent;
			Text = "Language";
			((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private Button Button_Сохранить;
		private Button Button_Отмена;
		private ComboBox ComboBox_Языки;
		private PictureBox pictureBox1;
	}
}