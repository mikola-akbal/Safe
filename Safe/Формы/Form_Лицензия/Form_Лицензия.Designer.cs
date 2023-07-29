namespace Safe.Формы
{
	partial class Form_Лицензия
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
			TextBox_Хэш_Компьютера = new TextBox();
			TabControl_Лицензия = new TabControl();
			TabPage_Условия = new TabPage();
			TextBox_Условия = new TextBox();
			TabPage_Хэш_Компьютера = new TabPage();
			Button_Хэш_Компьютера_Скопировать = new Button();
			TabPage_Приобретение = new TabPage();
			Button_Отправить_Письмо = new Button();
			Button_Скопировать_Mailto = new Button();
			TabControl_Лицензия.SuspendLayout();
			TabPage_Условия.SuspendLayout();
			TabPage_Хэш_Компьютера.SuspendLayout();
			TabPage_Приобретение.SuspendLayout();
			SuspendLayout();
			// 
			// TextBox_Хэш_Компьютера
			// 
			TextBox_Хэш_Компьютера.Location = new Point(40, 8);
			TextBox_Хэш_Компьютера.Multiline = true;
			TextBox_Хэш_Компьютера.Name = "TextBox_Хэш_Компьютера";
			TextBox_Хэш_Компьютера.ReadOnly = true;
			TextBox_Хэш_Компьютера.ScrollBars = ScrollBars.Both;
			TextBox_Хэш_Компьютера.Size = new Size(442, 82);
			TextBox_Хэш_Компьютера.TabIndex = 1;
			// 
			// TabControl_Лицензия
			// 
			TabControl_Лицензия.Controls.Add(TabPage_Условия);
			TabControl_Лицензия.Controls.Add(TabPage_Хэш_Компьютера);
			TabControl_Лицензия.Controls.Add(TabPage_Приобретение);
			TabControl_Лицензия.Dock = DockStyle.Fill;
			TabControl_Лицензия.Location = new Point(5, 5);
			TabControl_Лицензия.Name = "TabControl_Лицензия";
			TabControl_Лицензия.SelectedIndex = 0;
			TabControl_Лицензия.Size = new Size(496, 237);
			TabControl_Лицензия.TabIndex = 2;
			// 
			// TabPage_Условия
			// 
			TabPage_Условия.BackColor = SystemColors.Control;
			TabPage_Условия.Controls.Add(TextBox_Условия);
			TabPage_Условия.Location = new Point(4, 26);
			TabPage_Условия.Name = "TabPage_Условия";
			TabPage_Условия.Padding = new Padding(3);
			TabPage_Условия.Size = new Size(488, 207);
			TabPage_Условия.TabIndex = 0;
			TabPage_Условия.Text = "Условия";
			// 
			// TextBox_Условия
			// 
			TextBox_Условия.Location = new Point(6, 6);
			TextBox_Условия.Multiline = true;
			TextBox_Условия.Name = "TextBox_Условия";
			TextBox_Условия.ReadOnly = true;
			TextBox_Условия.ScrollBars = ScrollBars.Both;
			TextBox_Условия.Size = new Size(476, 195);
			TextBox_Условия.TabIndex = 0;
			// 
			// TabPage_Хэш_Компьютера
			// 
			TabPage_Хэш_Компьютера.BackColor = SystemColors.Control;
			TabPage_Хэш_Компьютера.Controls.Add(Button_Хэш_Компьютера_Скопировать);
			TabPage_Хэш_Компьютера.Controls.Add(TextBox_Хэш_Компьютера);
			TabPage_Хэш_Компьютера.Location = new Point(4, 26);
			TabPage_Хэш_Компьютера.Name = "TabPage_Хэш_Компьютера";
			TabPage_Хэш_Компьютера.Padding = new Padding(3);
			TabPage_Хэш_Компьютера.Size = new Size(488, 207);
			TabPage_Хэш_Компьютера.TabIndex = 1;
			TabPage_Хэш_Компьютера.Text = "Хэш компьютера";
			// 
			// Button_Хэш_Компьютера_Скопировать
			// 
			Button_Хэш_Компьютера_Скопировать.Image = Properties.Resources.Копировать_16;
			Button_Хэш_Компьютера_Скопировать.Location = new Point(8, 8);
			Button_Хэш_Компьютера_Скопировать.Name = "Button_Хэш_Компьютера_Скопировать";
			Button_Хэш_Компьютера_Скопировать.Size = new Size(26, 26);
			Button_Хэш_Компьютера_Скопировать.TabIndex = 2;
			Button_Хэш_Компьютера_Скопировать.UseVisualStyleBackColor = true;
			Button_Хэш_Компьютера_Скопировать.Click += Button_Хэш_Компьютера_Скопировать_Click;
			// 
			// TabPage_Приобретение
			// 
			TabPage_Приобретение.BackColor = SystemColors.Control;
			TabPage_Приобретение.Controls.Add(Button_Отправить_Письмо);
			TabPage_Приобретение.Controls.Add(Button_Скопировать_Mailto);
			TabPage_Приобретение.Location = new Point(4, 26);
			TabPage_Приобретение.Name = "TabPage_Приобретение";
			TabPage_Приобретение.Padding = new Padding(3);
			TabPage_Приобретение.Size = new Size(488, 207);
			TabPage_Приобретение.TabIndex = 2;
			TabPage_Приобретение.Text = "Приобретение";
			// 
			// Button_Отправить_Письмо
			// 
			Button_Отправить_Письмо.Location = new Point(120, 45);
			Button_Отправить_Письмо.Name = "Button_Отправить_Письмо";
			Button_Отправить_Письмо.Size = new Size(236, 36);
			Button_Отправить_Письмо.TabIndex = 5;
			Button_Отправить_Письмо.Text = "Отправить письмо";
			Button_Отправить_Письмо.UseVisualStyleBackColor = true;
			Button_Отправить_Письмо.Click += Button_Отправить_Письмо_Click;
			// 
			// Button_Скопировать_Mailto
			// 
			Button_Скопировать_Mailto.Location = new Point(120, 112);
			Button_Скопировать_Mailto.Name = "Button_Скопировать_Mailto";
			Button_Скопировать_Mailto.Size = new Size(236, 40);
			Button_Скопировать_Mailto.TabIndex = 7;
			Button_Скопировать_Mailto.Text = "Скопировать mailto:";
			Button_Скопировать_Mailto.UseVisualStyleBackColor = true;
			Button_Скопировать_Mailto.Click += Button_Скопировать_Mailto_Click;
			// 
			// Form_Лицензия
			// 
			AutoScaleDimensions = new SizeF(9F, 17F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(506, 247);
			Controls.Add(TabControl_Лицензия);
			Font = new Font("Courier New", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Margin = new Padding(4, 3, 4, 3);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "Form_Лицензия";
			Padding = new Padding(5);
			ShowInTaskbar = false;
			StartPosition = FormStartPosition.CenterParent;
			Text = "Лицензия";
			TabControl_Лицензия.ResumeLayout(false);
			TabPage_Условия.ResumeLayout(false);
			TabPage_Условия.PerformLayout();
			TabPage_Хэш_Компьютера.ResumeLayout(false);
			TabPage_Хэш_Компьютера.PerformLayout();
			TabPage_Приобретение.ResumeLayout(false);
			ResumeLayout(false);
		}

		#endregion
		private TextBox TextBox_Хэш_Компьютера;
		private TabControl TabControl_Лицензия;
		private TabPage TabPage_Условия;
		private TabPage TabPage_Хэш_Компьютера;
		private TextBox TextBox_Условия;
		private TabPage TabPage_Приобретение;
		private Button Button_Хэш_Компьютера_Скопировать;
		private Button Button_Скопировать_Mailto;
		private Button Button_Отправить_Письмо;
	}
}
