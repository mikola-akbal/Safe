namespace Safe.Формы
{
	partial class Form_Главная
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
			components = new System.ComponentModel.Container();
			SplitContainer_Главный = new SplitContainer();
			SplitContainer_Фильтр_И_Папки_Записи = new SplitContainer();
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения = new SplitContainer();
			TextBox_Фильтр = new TextBox();
			Button_Очистить_Фильтр = new Button();
			TreeView_Папки_И_Записи = new Компоненты.TreeView_Папки_И_Записи();
			ContextMenuStrip_Папки_И_Записи = new ContextMenuStrip(components);
			ToolStripMenuItem_Добавить_Корневую_Папку_2 = new ToolStripMenuItem();
			ToolStripMenuItem_Добавить_Корневую_Запись_2 = new ToolStripMenuItem();
			MenuStrip_Главное = new MenuStrip();
			ToolStripMenuItem_Файл = new ToolStripMenuItem();
			ToolStripMenuItem_Сохранить = new ToolStripMenuItem();
			toolStripMenuItem1 = new ToolStripSeparator();
			ToolStripMenuItem_Отменить_Изменения = new ToolStripMenuItem();
			toolStripMenuItem3 = new ToolStripSeparator();
			ToolStripMenuItem_Закрыть = new ToolStripMenuItem();
			ToolStripMenuItem_Данные = new ToolStripMenuItem();
			ToolStripMenuItem_Добавить_Корневую_Папку = new ToolStripMenuItem();
			ToolStripMenuItem_Добавить_Корневую_Запись = new ToolStripMenuItem();
			toolStripMenuItem2 = new ToolStripSeparator();
			ToolStripMenuItem_Свойства = new ToolStripMenuItem();
			ToolStripMenuItem_Пароль = new ToolStripMenuItem();
			ToolStripMenuItem_Изменить_Пароль = new ToolStripMenuItem();
			ToolStripMenuItem_Справка = new ToolStripMenuItem();
			ToolStripMenuItem_Лицензия = new ToolStripMenuItem();
			toolStripMenuItem4 = new ToolStripSeparator();
			ToolStripMenuItem_О_Программе = new ToolStripMenuItem();
			((System.ComponentModel.ISupportInitialize)SplitContainer_Главный).BeginInit();
			SplitContainer_Главный.Panel1.SuspendLayout();
			SplitContainer_Главный.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)SplitContainer_Фильтр_И_Папки_Записи).BeginInit();
			SplitContainer_Фильтр_И_Папки_Записи.Panel1.SuspendLayout();
			SplitContainer_Фильтр_И_Папки_Записи.Panel2.SuspendLayout();
			SplitContainer_Фильтр_И_Папки_Записи.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)SplitContainer_Поле_Фильтра_И_Кнопка_Очищения).BeginInit();
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel1.SuspendLayout();
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel2.SuspendLayout();
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.SuspendLayout();
			ContextMenuStrip_Папки_И_Записи.SuspendLayout();
			MenuStrip_Главное.SuspendLayout();
			SuspendLayout();
			// 
			// SplitContainer_Главный
			// 
			SplitContainer_Главный.Dock = DockStyle.Fill;
			SplitContainer_Главный.Location = new Point(0, 24);
			SplitContainer_Главный.Name = "SplitContainer_Главный";
			// 
			// SplitContainer_Главный.Panel1
			// 
			SplitContainer_Главный.Panel1.Controls.Add(SplitContainer_Фильтр_И_Папки_Записи);
			SplitContainer_Главный.Panel1.Padding = new Padding(5);
			SplitContainer_Главный.Size = new Size(740, 466);
			SplitContainer_Главный.SplitterDistance = 253;
			SplitContainer_Главный.TabIndex = 0;
			// 
			// SplitContainer_Фильтр_И_Папки_Записи
			// 
			SplitContainer_Фильтр_И_Папки_Записи.Dock = DockStyle.Fill;
			SplitContainer_Фильтр_И_Папки_Записи.FixedPanel = FixedPanel.Panel1;
			SplitContainer_Фильтр_И_Папки_Записи.IsSplitterFixed = true;
			SplitContainer_Фильтр_И_Папки_Записи.Location = new Point(5, 5);
			SplitContainer_Фильтр_И_Папки_Записи.Name = "SplitContainer_Фильтр_И_Папки_Записи";
			SplitContainer_Фильтр_И_Папки_Записи.Orientation = Orientation.Horizontal;
			// 
			// SplitContainer_Фильтр_И_Папки_Записи.Panel1
			// 
			SplitContainer_Фильтр_И_Папки_Записи.Panel1.Controls.Add(SplitContainer_Поле_Фильтра_И_Кнопка_Очищения);
			// 
			// SplitContainer_Фильтр_И_Папки_Записи.Panel2
			// 
			SplitContainer_Фильтр_И_Папки_Записи.Panel2.Controls.Add(TreeView_Папки_И_Записи);
			SplitContainer_Фильтр_И_Папки_Записи.Size = new Size(243, 456);
			SplitContainer_Фильтр_И_Папки_Записи.SplitterDistance = 25;
			SplitContainer_Фильтр_И_Папки_Записи.TabIndex = 0;
			// 
			// SplitContainer_Поле_Фильтра_И_Кнопка_Очищения
			// 
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Dock = DockStyle.Fill;
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.FixedPanel = FixedPanel.Panel2;
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.IsSplitterFixed = true;
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Location = new Point(0, 0);
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Name = "SplitContainer_Поле_Фильтра_И_Кнопка_Очищения";
			// 
			// SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel1
			// 
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel1.Controls.Add(TextBox_Фильтр);
			// 
			// SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel2
			// 
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel2.Controls.Add(Button_Очистить_Фильтр);
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Size = new Size(243, 25);
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.SplitterDistance = 214;
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.TabIndex = 0;
			// 
			// TextBox_Фильтр
			// 
			TextBox_Фильтр.Dock = DockStyle.Fill;
			TextBox_Фильтр.Location = new Point(0, 0);
			TextBox_Фильтр.Name = "TextBox_Фильтр";
			TextBox_Фильтр.Size = new Size(214, 24);
			TextBox_Фильтр.TabIndex = 0;
			TextBox_Фильтр.TextAlign = HorizontalAlignment.Center;
			TextBox_Фильтр.TextChanged += TextBox_Фильтр_TextChanged;
			TextBox_Фильтр.KeyPress += TextBox_Фильтр_KeyPress;
			// 
			// Button_Очистить_Фильтр
			// 
			Button_Очистить_Фильтр.Image = Properties.Resources.Очистить_Фильтр_16;
			Button_Очистить_Фильтр.Location = new Point(0, -1);
			Button_Очистить_Фильтр.Name = "Button_Очистить_Фильтр";
			Button_Очистить_Фильтр.Size = new Size(26, 26);
			Button_Очистить_Фильтр.TabIndex = 0;
			Button_Очистить_Фильтр.UseVisualStyleBackColor = true;
			Button_Очистить_Фильтр.Click += Button_Очистить_Фильтр_Click;
			// 
			// TreeView_Папки_И_Записи
			// 
			TreeView_Папки_И_Записи.ContextMenuStrip = ContextMenuStrip_Папки_И_Записи;
			TreeView_Папки_И_Записи.Dock = DockStyle.Fill;
			TreeView_Папки_И_Записи.ImageIndex = 0;
			TreeView_Папки_И_Записи.Location = new Point(0, 0);
			TreeView_Папки_И_Записи.Name = "TreeView_Папки_И_Записи";
			TreeView_Папки_И_Записи.SelectedImageIndex = 0;
			TreeView_Папки_И_Записи.Size = new Size(243, 427);
			TreeView_Папки_И_Записи.Sorted = true;
			TreeView_Папки_И_Записи.TabIndex = 0;
			// 
			// ContextMenuStrip_Папки_И_Записи
			// 
			ContextMenuStrip_Папки_И_Записи.Items.AddRange(new ToolStripItem[] { ToolStripMenuItem_Добавить_Корневую_Папку_2, ToolStripMenuItem_Добавить_Корневую_Запись_2 });
			ContextMenuStrip_Папки_И_Записи.Name = "ContextMenuStrip_Папки_И_Записи";
			ContextMenuStrip_Папки_И_Записи.Size = new Size(227, 48);
			// 
			// ToolStripMenuItem_Добавить_Корневую_Папку_2
			// 
			ToolStripMenuItem_Добавить_Корневую_Папку_2.Image = Properties.Resources.Папка_16;
			ToolStripMenuItem_Добавить_Корневую_Папку_2.Name = "ToolStripMenuItem_Добавить_Корневую_Папку_2";
			ToolStripMenuItem_Добавить_Корневую_Папку_2.Size = new Size(226, 22);
			ToolStripMenuItem_Добавить_Корневую_Папку_2.Text = "Добавить корневую Папку";
			ToolStripMenuItem_Добавить_Корневую_Папку_2.Click += ToolStripMenuItem_Добавить_Корневую_Папку_2_Click;
			// 
			// ToolStripMenuItem_Добавить_Корневую_Запись_2
			// 
			ToolStripMenuItem_Добавить_Корневую_Запись_2.Image = Properties.Resources.Запись_16;
			ToolStripMenuItem_Добавить_Корневую_Запись_2.Name = "ToolStripMenuItem_Добавить_Корневую_Запись_2";
			ToolStripMenuItem_Добавить_Корневую_Запись_2.Size = new Size(226, 22);
			ToolStripMenuItem_Добавить_Корневую_Запись_2.Text = "Добавить корневую Запись";
			ToolStripMenuItem_Добавить_Корневую_Запись_2.Click += ToolStripMenuItem_Добавить_Корневую_Запись_2_Click;
			// 
			// MenuStrip_Главное
			// 
			MenuStrip_Главное.Items.AddRange(new ToolStripItem[] { ToolStripMenuItem_Файл, ToolStripMenuItem_Данные, ToolStripMenuItem_Пароль, ToolStripMenuItem_Справка });
			MenuStrip_Главное.Location = new Point(0, 0);
			MenuStrip_Главное.Name = "MenuStrip_Главное";
			MenuStrip_Главное.Size = new Size(740, 24);
			MenuStrip_Главное.TabIndex = 1;
			MenuStrip_Главное.Text = "menuStrip1";
			// 
			// ToolStripMenuItem_Файл
			// 
			ToolStripMenuItem_Файл.DropDownItems.AddRange(new ToolStripItem[] { ToolStripMenuItem_Сохранить, toolStripMenuItem1, ToolStripMenuItem_Отменить_Изменения, toolStripMenuItem3, ToolStripMenuItem_Закрыть });
			ToolStripMenuItem_Файл.Name = "ToolStripMenuItem_Файл";
			ToolStripMenuItem_Файл.Size = new Size(48, 20);
			ToolStripMenuItem_Файл.Text = "Файл";
			// 
			// ToolStripMenuItem_Сохранить
			// 
			ToolStripMenuItem_Сохранить.Image = Properties.Resources.Сохранить_16;
			ToolStripMenuItem_Сохранить.Name = "ToolStripMenuItem_Сохранить";
			ToolStripMenuItem_Сохранить.Size = new Size(191, 22);
			ToolStripMenuItem_Сохранить.Text = "Сохранить";
			ToolStripMenuItem_Сохранить.Click += ToolStripMenuItem_Сохранить_Click;
			// 
			// toolStripMenuItem1
			// 
			toolStripMenuItem1.Name = "toolStripMenuItem1";
			toolStripMenuItem1.Size = new Size(188, 6);
			// 
			// ToolStripMenuItem_Отменить_Изменения
			// 
			ToolStripMenuItem_Отменить_Изменения.Image = Properties.Resources.Отменить_Изменения_16;
			ToolStripMenuItem_Отменить_Изменения.Name = "ToolStripMenuItem_Отменить_Изменения";
			ToolStripMenuItem_Отменить_Изменения.Size = new Size(191, 22);
			ToolStripMenuItem_Отменить_Изменения.Text = "Отменить изменения";
			ToolStripMenuItem_Отменить_Изменения.Click += ToolStripMenuItem_Отменить_Изменения_Click;
			// 
			// toolStripMenuItem3
			// 
			toolStripMenuItem3.Name = "toolStripMenuItem3";
			toolStripMenuItem3.Size = new Size(188, 6);
			// 
			// ToolStripMenuItem_Закрыть
			// 
			ToolStripMenuItem_Закрыть.Name = "ToolStripMenuItem_Закрыть";
			ToolStripMenuItem_Закрыть.Size = new Size(191, 22);
			ToolStripMenuItem_Закрыть.Text = "Закрыть";
			ToolStripMenuItem_Закрыть.Click += ToolStripMenuItem_Закрыть_Click;
			// 
			// ToolStripMenuItem_Данные
			// 
			ToolStripMenuItem_Данные.DropDownItems.AddRange(new ToolStripItem[] { ToolStripMenuItem_Добавить_Корневую_Папку, ToolStripMenuItem_Добавить_Корневую_Запись, toolStripMenuItem2, ToolStripMenuItem_Свойства });
			ToolStripMenuItem_Данные.Name = "ToolStripMenuItem_Данные";
			ToolStripMenuItem_Данные.Size = new Size(62, 20);
			ToolStripMenuItem_Данные.Text = "Данные";
			// 
			// ToolStripMenuItem_Добавить_Корневую_Папку
			// 
			ToolStripMenuItem_Добавить_Корневую_Папку.Image = Properties.Resources.Папка_16;
			ToolStripMenuItem_Добавить_Корневую_Папку.Name = "ToolStripMenuItem_Добавить_Корневую_Папку";
			ToolStripMenuItem_Добавить_Корневую_Папку.Size = new Size(226, 22);
			ToolStripMenuItem_Добавить_Корневую_Папку.Text = "Добавить корневую Папку";
			ToolStripMenuItem_Добавить_Корневую_Папку.Click += ToolStripMenuItem_Добавить_Корневую_Папку_Click;
			// 
			// ToolStripMenuItem_Добавить_Корневую_Запись
			// 
			ToolStripMenuItem_Добавить_Корневую_Запись.Image = Properties.Resources.Запись_16;
			ToolStripMenuItem_Добавить_Корневую_Запись.Name = "ToolStripMenuItem_Добавить_Корневую_Запись";
			ToolStripMenuItem_Добавить_Корневую_Запись.Size = new Size(226, 22);
			ToolStripMenuItem_Добавить_Корневую_Запись.Text = "Добавить корневую Запись";
			ToolStripMenuItem_Добавить_Корневую_Запись.Click += ToolStripMenuItem_Добавить_Корневую_Запись_Click;
			// 
			// toolStripMenuItem2
			// 
			toolStripMenuItem2.Name = "toolStripMenuItem2";
			toolStripMenuItem2.Size = new Size(223, 6);
			// 
			// ToolStripMenuItem_Свойства
			// 
			ToolStripMenuItem_Свойства.Image = Properties.Resources.Свойства_16;
			ToolStripMenuItem_Свойства.Name = "ToolStripMenuItem_Свойства";
			ToolStripMenuItem_Свойства.Size = new Size(226, 22);
			ToolStripMenuItem_Свойства.Text = "Свойства";
			ToolStripMenuItem_Свойства.Click += ToolStripMenuItem_Свойства_Click;
			// 
			// ToolStripMenuItem_Пароль
			// 
			ToolStripMenuItem_Пароль.DropDownItems.AddRange(new ToolStripItem[] { ToolStripMenuItem_Изменить_Пароль });
			ToolStripMenuItem_Пароль.Name = "ToolStripMenuItem_Пароль";
			ToolStripMenuItem_Пароль.Size = new Size(61, 20);
			ToolStripMenuItem_Пароль.Text = "Пароль";
			// 
			// ToolStripMenuItem_Изменить_Пароль
			// 
			ToolStripMenuItem_Изменить_Пароль.Name = "ToolStripMenuItem_Изменить_Пароль";
			ToolStripMenuItem_Изменить_Пароль.Size = new Size(171, 22);
			ToolStripMenuItem_Изменить_Пароль.Text = "Изменить пароль";
			ToolStripMenuItem_Изменить_Пароль.Click += ToolStripMenuItem_Изменить_Пароль_Click;
			// 
			// ToolStripMenuItem_Справка
			// 
			ToolStripMenuItem_Справка.DropDownItems.AddRange(new ToolStripItem[] { ToolStripMenuItem_Лицензия, toolStripMenuItem4, ToolStripMenuItem_О_Программе });
			ToolStripMenuItem_Справка.Name = "ToolStripMenuItem_Справка";
			ToolStripMenuItem_Справка.Size = new Size(65, 20);
			ToolStripMenuItem_Справка.Text = "Справка";
			// 
			// ToolStripMenuItem_Лицензия
			// 
			ToolStripMenuItem_Лицензия.Image = Properties.Resources.Лицензия_16;
			ToolStripMenuItem_Лицензия.Name = "ToolStripMenuItem_Лицензия";
			ToolStripMenuItem_Лицензия.Size = new Size(180, 22);
			ToolStripMenuItem_Лицензия.Text = "Лицензия";
			ToolStripMenuItem_Лицензия.Click += ToolStripMenuItem_Лицензия_Click;
			// 
			// toolStripMenuItem4
			// 
			toolStripMenuItem4.Name = "toolStripMenuItem4";
			toolStripMenuItem4.Size = new Size(177, 6);
			// 
			// ToolStripMenuItem_О_Программе
			// 
			ToolStripMenuItem_О_Программе.Image = Properties.Resources.Помощь_16;
			ToolStripMenuItem_О_Программе.Name = "ToolStripMenuItem_О_Программе";
			ToolStripMenuItem_О_Программе.Size = new Size(180, 22);
			ToolStripMenuItem_О_Программе.Text = "О программе";
			ToolStripMenuItem_О_Программе.Click += ToolStripMenuItem_О_Программе_Click;
			// 
			// Form_Главная
			// 
			AutoScaleDimensions = new SizeF(9F, 17F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(740, 490);
			Controls.Add(SplitContainer_Главный);
			Controls.Add(MenuStrip_Главное);
			Font = new Font("Courier New", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
			MainMenuStrip = MenuStrip_Главное;
			Margin = new Padding(4);
			Name = "Form_Главная";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Safe";
			FormClosing += Form_FormClosing;
			FormClosed += Form_FormClosed;
			SplitContainer_Главный.Panel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)SplitContainer_Главный).EndInit();
			SplitContainer_Главный.ResumeLayout(false);
			SplitContainer_Фильтр_И_Папки_Записи.Panel1.ResumeLayout(false);
			SplitContainer_Фильтр_И_Папки_Записи.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)SplitContainer_Фильтр_И_Папки_Записи).EndInit();
			SplitContainer_Фильтр_И_Папки_Записи.ResumeLayout(false);
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel1.ResumeLayout(false);
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel1.PerformLayout();
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)SplitContainer_Поле_Фильтра_И_Кнопка_Очищения).EndInit();
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.ResumeLayout(false);
			ContextMenuStrip_Папки_И_Записи.ResumeLayout(false);
			MenuStrip_Главное.ResumeLayout(false);
			MenuStrip_Главное.PerformLayout();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private SplitContainer SplitContainer_Главный;
		private MenuStrip MenuStrip_Главное;
		private ToolStripMenuItem ToolStripMenuItem_Файл;
		private ToolStripMenuItem ToolStripMenuItem_Данные;
		private ToolStripMenuItem ToolStripMenuItem_Справка;
		private ToolStripMenuItem ToolStripMenuItem_О_Программе;
		private SplitContainer SplitContainer_Фильтр_И_Папки_Записи;
		private SplitContainer SplitContainer_Поле_Фильтра_И_Кнопка_Очищения;
		private TextBox TextBox_Фильтр;
		private Button Button_Очистить_Фильтр;
		private Form_Главная.Компоненты.TreeView_Папки_И_Записи TreeView_Папки_И_Записи;
		private ToolStripMenuItem ToolStripMenuItem_Добавить_Корневую_Папку;
		private ToolStripMenuItem ToolStripMenuItem_Добавить_Корневую_Запись;
		private ContextMenuStrip ContextMenuStrip_Папки_И_Записи;
		private ToolStripMenuItem ToolStripMenuItem_Добавить_Корневую_Папку_2;
		private ToolStripMenuItem ToolStripMenuItem_Добавить_Корневую_Запись_2;
		private ToolStripMenuItem ToolStripMenuItem_Сохранить;
		private ToolStripSeparator toolStripMenuItem1;
		private ToolStripMenuItem ToolStripMenuItem_Закрыть;
		private ToolStripSeparator toolStripMenuItem2;
		private ToolStripMenuItem ToolStripMenuItem_Свойства;
		private ToolStripMenuItem ToolStripMenuItem_Пароль;
		private ToolStripMenuItem ToolStripMenuItem_Изменить_Пароль;
		private ToolStripMenuItem ToolStripMenuItem_Отменить_Изменения;
		private ToolStripSeparator toolStripMenuItem3;
		private ToolStripMenuItem ToolStripMenuItem_Лицензия;
		private ToolStripSeparator toolStripMenuItem4;
	}
}