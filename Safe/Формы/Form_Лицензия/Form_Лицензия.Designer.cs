namespace
Safe.Формы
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
			TabPage_Приобретение = new TabPage();
			Button_Отправить_Письмо = new Button();
			Button_Скопировать_Mailto = new Button();
			TabPage_Действительна = new TabPage();
			Label_Действительна = new Label();
			TabControl_Лицензия.SuspendLayout();
			TabPage_Условия.SuspendLayout();
			TabPage_Хэш_Компьютера.SuspendLayout();
			TabPage_Приобретение.SuspendLayout();
			TabPage_Действительна.SuspendLayout();
			SuspendLayout();
			// 
			// TextBox_Хэш_Компьютера
			// 
			TextBox_Хэш_Компьютера.Dock = DockStyle.Fill;
			TextBox_Хэш_Компьютера.Location = new Point(5, 5);
			TextBox_Хэш_Компьютера.Multiline = true;
			TextBox_Хэш_Компьютера.Name = "TextBox_Хэш_Компьютера";
			TextBox_Хэш_Компьютера.ReadOnly = true;
			TextBox_Хэш_Компьютера.ScrollBars = ScrollBars.Both;
			TextBox_Хэш_Компьютера.Size = new Size(480, 200);
			TextBox_Хэш_Компьютера.TabIndex = 1;
			// 
			// TabControl_Лицензия
			// 
			TabControl_Лицензия.Controls.Add(TabPage_Условия);
			TabControl_Лицензия.Controls.Add(TabPage_Хэш_Компьютера);
			TabControl_Лицензия.Controls.Add(TabPage_Приобретение);
			TabControl_Лицензия.Controls.Add(TabPage_Действительна);
			TabControl_Лицензия.Dock = DockStyle.Fill;
			TabControl_Лицензия.Location = new Point(5, 5);
			TabControl_Лицензия.Name = "TabControl_Лицензия";
			TabControl_Лицензия.SelectedIndex = 0;
			TabControl_Лицензия.Size = new Size(498, 238);
			TabControl_Лицензия.TabIndex = 2;
			// 
			// TabPage_Условия
			// 
			TabPage_Условия.BackColor = SystemColors.Control;
			TabPage_Условия.Controls.Add(TextBox_Условия);
			TabPage_Условия.Location = new Point(4, 26);
			TabPage_Условия.Name = "TabPage_Условия";
			TabPage_Условия.Padding = new Padding(5);
			TabPage_Условия.Size = new Size(490, 208);
			TabPage_Условия.TabIndex = 0;
			TabPage_Условия.Text = "Условия";
			// 
			// TextBox_Условия
			// 
			TextBox_Условия.Dock = DockStyle.Fill;
			TextBox_Условия.Location = new Point(5, 5);
			TextBox_Условия.Multiline = true;
			TextBox_Условия.Name = "TextBox_Условия";
			TextBox_Условия.ReadOnly = true;
			TextBox_Условия.ScrollBars = ScrollBars.Both;
			TextBox_Условия.Size = new Size(480, 198);
			TextBox_Условия.TabIndex = 0;
			// 
			// TabPage_Хэш_Компьютера
			// 
			TabPage_Хэш_Компьютера.BackColor = SystemColors.Control;
			TabPage_Хэш_Компьютера.Controls.Add(TextBox_Хэш_Компьютера);
			TabPage_Хэш_Компьютера.Location = new Point(4, 24);
			TabPage_Хэш_Компьютера.Name = "TabPage_Хэш_Компьютера";
			TabPage_Хэш_Компьютера.Padding = new Padding(5);
			TabPage_Хэш_Компьютера.Size = new Size(490, 210);
			TabPage_Хэш_Компьютера.TabIndex = 1;
			TabPage_Хэш_Компьютера.Text = "Хэш компьютера";
			// 
			// TabPage_Приобретение
			// 
			TabPage_Приобретение.BackColor = SystemColors.Control;
			TabPage_Приобретение.Controls.Add(Button_Отправить_Письмо);
			TabPage_Приобретение.Controls.Add(Button_Скопировать_Mailto);
			TabPage_Приобретение.Location = new Point(4, 24);
			TabPage_Приобретение.Name = "TabPage_Приобретение";
			TabPage_Приобретение.Padding = new Padding(3);
			TabPage_Приобретение.Size = new Size(490, 210);
			TabPage_Приобретение.TabIndex = 2;
			TabPage_Приобретение.Text = "Приобретение";
			// 
			// Button_Отправить_Письмо
			// 
			Button_Отправить_Письмо.Location = new Point(127, 46);
			Button_Отправить_Письмо.Name = "Button_Отправить_Письмо";
			Button_Отправить_Письмо.Size = new Size(236, 36);
			Button_Отправить_Письмо.TabIndex = 5;
			Button_Отправить_Письмо.Text = "Отправить письмо";
			Button_Отправить_Письмо.UseVisualStyleBackColor = true;
			Button_Отправить_Письмо.Click += Button_Отправить_Письмо_Click;
			// 
			// Button_Скопировать_Mailto
			// 
			Button_Скопировать_Mailto.Location = new Point(127, 127);
			Button_Скопировать_Mailto.Name = "Button_Скопировать_Mailto";
			Button_Скопировать_Mailto.Size = new Size(236, 36);
			Button_Скопировать_Mailto.TabIndex = 7;
			Button_Скопировать_Mailto.Text = "Скопировать mailto:";
			Button_Скопировать_Mailto.UseVisualStyleBackColor = true;
			Button_Скопировать_Mailto.Click += Button_Скопировать_Mailto_Click;
			// 
			// TabPage_Действительна
			// 
			TabPage_Действительна.BackColor = SystemColors.Control;
			TabPage_Действительна.Controls.Add(Label_Действительна);
			TabPage_Действительна.Location = new Point(4, 24);
			TabPage_Действительна.Name = "TabPage_Действительна";
			TabPage_Действительна.Padding = new Padding(3);
			TabPage_Действительна.Size = new Size(490, 210);
			TabPage_Действительна.TabIndex = 3;
			TabPage_Действительна.Text = "Действительна";
			// 
			// Label_Действительна
			// 
			Label_Действительна.Location = new Point(6, 93);
			Label_Действительна.Name = "Label_Действительна";
			Label_Действительна.Size = new Size(478, 21);
			Label_Действительна.TabIndex = 0;
			Label_Действительна.Text = "Лицензия для этого компьютера действительна";
			Label_Действительна.TextAlign = ContentAlignment.MiddleCenter;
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
			Padding = new Padding(5, 5, 3, 4);
			ShowInTaskbar = false;
			StartPosition = FormStartPosition.CenterParent;
			Text = "Лицензия";
			FormClosed += Form_Лицензия_FormClosed;
			TabControl_Лицензия.ResumeLayout(false);
			TabPage_Условия.ResumeLayout(false);
			TabPage_Условия.PerformLayout();
			TabPage_Хэш_Компьютера.ResumeLayout(false);
			TabPage_Хэш_Компьютера.PerformLayout();
			TabPage_Приобретение.ResumeLayout(false);
			TabPage_Действительна.ResumeLayout(false);
			ResumeLayout(false);
		}

		#endregion
		private TextBox TextBox_Хэш_Компьютера;
		private TabControl TabControl_Лицензия;
		private TabPage TabPage_Условия;
		private TabPage TabPage_Хэш_Компьютера;
		private TextBox TextBox_Условия;
		private TabPage TabPage_Приобретение;
		private Button Button_Скопировать_Mailto;
		private Button Button_Отправить_Письмо;
		private TabPage TabPage_Действительна;
		private Label Label_Действительна;
	}
}
