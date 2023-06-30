namespace Сейф.Формы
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
			this.components = new System.ComponentModel.Container();
			this.SplitContainer_Главный = new System.Windows.Forms.SplitContainer();
			this.SplitContainer_Фильтр_И_Папки_Записи = new System.Windows.Forms.SplitContainer();
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения = new System.Windows.Forms.SplitContainer();
			this.TextBox_Фильтр = new System.Windows.Forms.TextBox();
			this.Button_Очистить_Фильтр = new System.Windows.Forms.Button();
			this.TreeView_Папки_И_Записи = new Сейф.Формы.Form_Главная.Компоненты.TreeView_Папки_И_Записи();
			this.ContextMenuStrip_Папки_И_Записи = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.ToolStripMenuItem_Добавить_Корневую_Папку_2 = new System.Windows.Forms.ToolStripMenuItem();
			this.ToolStripMenuItem_Добавить_Корневую_Запись_2 = new System.Windows.Forms.ToolStripMenuItem();
			this.MenuStrip_Главное = new System.Windows.Forms.MenuStrip();
			this.ToolStripMenuItem_Файл = new System.Windows.Forms.ToolStripMenuItem();
			this.ToolStripMenuItem_Сохранить = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
			this.ToolStripMenuItem_Отменить_Изменения = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
			this.ToolStripMenuItem_Закрыть = new System.Windows.Forms.ToolStripMenuItem();
			this.ToolStripMenuItem_Данные = new System.Windows.Forms.ToolStripMenuItem();
			this.ToolStripMenuItem_Добавить_Корневую_Папку = new System.Windows.Forms.ToolStripMenuItem();
			this.ToolStripMenuItem_Добавить_Корневую_Запись = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
			this.ToolStripMenuItem_Свойства = new System.Windows.Forms.ToolStripMenuItem();
			this.ToolStripMenuItem_Пароль = new System.Windows.Forms.ToolStripMenuItem();
			this.ToolStripMenuItem_Изменить_Пароль = new System.Windows.Forms.ToolStripMenuItem();
			this.ToolStripMenuItem_Справка = new System.Windows.Forms.ToolStripMenuItem();
			this.ToolStripMenuItem_О_Программе = new System.Windows.Forms.ToolStripMenuItem();
			((System.ComponentModel.ISupportInitialize)(this.SplitContainer_Главный)).BeginInit();
			this.SplitContainer_Главный.Panel1.SuspendLayout();
			this.SplitContainer_Главный.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.SplitContainer_Фильтр_И_Папки_Записи)).BeginInit();
			this.SplitContainer_Фильтр_И_Папки_Записи.Panel1.SuspendLayout();
			this.SplitContainer_Фильтр_И_Папки_Записи.Panel2.SuspendLayout();
			this.SplitContainer_Фильтр_И_Папки_Записи.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения)).BeginInit();
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel1.SuspendLayout();
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel2.SuspendLayout();
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.SuspendLayout();
			this.ContextMenuStrip_Папки_И_Записи.SuspendLayout();
			this.MenuStrip_Главное.SuspendLayout();
			this.SuspendLayout();
			// 
			// SplitContainer_Главный
			// 
			this.SplitContainer_Главный.Dock = System.Windows.Forms.DockStyle.Fill;
			this.SplitContainer_Главный.Location = new System.Drawing.Point(0, 24);
			this.SplitContainer_Главный.Name = "SplitContainer_Главный";
			// 
			// SplitContainer_Главный.Panel1
			// 
			this.SplitContainer_Главный.Panel1.Controls.Add(this.SplitContainer_Фильтр_И_Папки_Записи);
			this.SplitContainer_Главный.Panel1.Padding = new System.Windows.Forms.Padding(5);
			this.SplitContainer_Главный.Size = new System.Drawing.Size(740, 466);
			this.SplitContainer_Главный.SplitterDistance = 253;
			this.SplitContainer_Главный.TabIndex = 0;
			// 
			// SplitContainer_Фильтр_И_Папки_Записи
			// 
			this.SplitContainer_Фильтр_И_Папки_Записи.Dock = System.Windows.Forms.DockStyle.Fill;
			this.SplitContainer_Фильтр_И_Папки_Записи.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
			this.SplitContainer_Фильтр_И_Папки_Записи.IsSplitterFixed = true;
			this.SplitContainer_Фильтр_И_Папки_Записи.Location = new System.Drawing.Point(5, 5);
			this.SplitContainer_Фильтр_И_Папки_Записи.Name = "SplitContainer_Фильтр_И_Папки_Записи";
			this.SplitContainer_Фильтр_И_Папки_Записи.Orientation = System.Windows.Forms.Orientation.Horizontal;
			// 
			// SplitContainer_Фильтр_И_Папки_Записи.Panel1
			// 
			this.SplitContainer_Фильтр_И_Папки_Записи.Panel1.Controls.Add(this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения);
			// 
			// SplitContainer_Фильтр_И_Папки_Записи.Panel2
			// 
			this.SplitContainer_Фильтр_И_Папки_Записи.Panel2.Controls.Add(this.TreeView_Папки_И_Записи);
			this.SplitContainer_Фильтр_И_Папки_Записи.Size = new System.Drawing.Size(243, 456);
			this.SplitContainer_Фильтр_И_Папки_Записи.SplitterDistance = 25;
			this.SplitContainer_Фильтр_И_Папки_Записи.TabIndex = 0;
			// 
			// SplitContainer_Поле_Фильтра_И_Кнопка_Очищения
			// 
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Dock = System.Windows.Forms.DockStyle.Fill;
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.IsSplitterFixed = true;
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Location = new System.Drawing.Point(0, 0);
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Name = "SplitContainer_Поле_Фильтра_И_Кнопка_Очищения";
			// 
			// SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel1
			// 
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel1.Controls.Add(this.TextBox_Фильтр);
			// 
			// SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel2
			// 
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel2.Controls.Add(this.Button_Очистить_Фильтр);
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Size = new System.Drawing.Size(243, 25);
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.SplitterDistance = 214;
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.TabIndex = 0;
			// 
			// TextBox_Фильтр
			// 
			this.TextBox_Фильтр.Dock = System.Windows.Forms.DockStyle.Fill;
			this.TextBox_Фильтр.Location = new System.Drawing.Point(0, 0);
			this.TextBox_Фильтр.Name = "TextBox_Фильтр";
			this.TextBox_Фильтр.Size = new System.Drawing.Size(214, 24);
			this.TextBox_Фильтр.TabIndex = 0;
			this.TextBox_Фильтр.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.TextBox_Фильтр.TextChanged += new System.EventHandler(this.TextBox_Фильтр_TextChanged);
			// 
			// Button_Очистить_Фильтр
			// 
			this.Button_Очистить_Фильтр.Image = global::Сейф.Properties.Resources.Очистить_Фильтр_16;
			this.Button_Очистить_Фильтр.Location = new System.Drawing.Point(0, -1);
			this.Button_Очистить_Фильтр.Name = "Button_Очистить_Фильтр";
			this.Button_Очистить_Фильтр.Size = new System.Drawing.Size(26, 26);
			this.Button_Очистить_Фильтр.TabIndex = 0;
			this.Button_Очистить_Фильтр.UseVisualStyleBackColor = true;
			this.Button_Очистить_Фильтр.Click += new System.EventHandler(this.Button_Очистить_Фильтр_Click);
			// 
			// TreeView_Папки_И_Записи
			// 
			this.TreeView_Папки_И_Записи.ContextMenuStrip = this.ContextMenuStrip_Папки_И_Записи;
			this.TreeView_Папки_И_Записи.Dock = System.Windows.Forms.DockStyle.Fill;
			this.TreeView_Папки_И_Записи.ImageIndex = 0;
			this.TreeView_Папки_И_Записи.Location = new System.Drawing.Point(0, 0);
			this.TreeView_Папки_И_Записи.Name = "TreeView_Папки_И_Записи";
			this.TreeView_Папки_И_Записи.SelectedImageIndex = 0;
			this.TreeView_Папки_И_Записи.Size = new System.Drawing.Size(243, 427);
			this.TreeView_Папки_И_Записи.Sorted = true;
			this.TreeView_Папки_И_Записи.TabIndex = 0;
			// 
			// ContextMenuStrip_Папки_И_Записи
			// 
			this.ContextMenuStrip_Папки_И_Записи.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuItem_Добавить_Корневую_Папку_2,
            this.ToolStripMenuItem_Добавить_Корневую_Запись_2});
			this.ContextMenuStrip_Папки_И_Записи.Name = "ContextMenuStrip_Папки_И_Записи";
			this.ContextMenuStrip_Папки_И_Записи.Size = new System.Drawing.Size(227, 48);
			// 
			// ToolStripMenuItem_Добавить_Корневую_Папку_2
			// 
			this.ToolStripMenuItem_Добавить_Корневую_Папку_2.Image = global::Сейф.Properties.Resources.Папка_16;
			this.ToolStripMenuItem_Добавить_Корневую_Папку_2.Name = "ToolStripMenuItem_Добавить_Корневую_Папку_2";
			this.ToolStripMenuItem_Добавить_Корневую_Папку_2.Size = new System.Drawing.Size(226, 22);
			this.ToolStripMenuItem_Добавить_Корневую_Папку_2.Text = "Добавить корневую Папку";
			this.ToolStripMenuItem_Добавить_Корневую_Папку_2.Click += new System.EventHandler(this.ToolStripMenuItem_Добавить_Корневую_Папку_2_Click);
			// 
			// ToolStripMenuItem_Добавить_Корневую_Запись_2
			// 
			this.ToolStripMenuItem_Добавить_Корневую_Запись_2.Image = global::Сейф.Properties.Resources.Запись_16;
			this.ToolStripMenuItem_Добавить_Корневую_Запись_2.Name = "ToolStripMenuItem_Добавить_Корневую_Запись_2";
			this.ToolStripMenuItem_Добавить_Корневую_Запись_2.Size = new System.Drawing.Size(226, 22);
			this.ToolStripMenuItem_Добавить_Корневую_Запись_2.Text = "Добавить корневую Запись";
			this.ToolStripMenuItem_Добавить_Корневую_Запись_2.Click += new System.EventHandler(this.ToolStripMenuItem_Добавить_Корневую_Запись_2_Click);
			// 
			// MenuStrip_Главное
			// 
			this.MenuStrip_Главное.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuItem_Файл,
            this.ToolStripMenuItem_Данные,
            this.ToolStripMenuItem_Пароль,
            this.ToolStripMenuItem_Справка});
			this.MenuStrip_Главное.Location = new System.Drawing.Point(0, 0);
			this.MenuStrip_Главное.Name = "MenuStrip_Главное";
			this.MenuStrip_Главное.Size = new System.Drawing.Size(740, 24);
			this.MenuStrip_Главное.TabIndex = 1;
			this.MenuStrip_Главное.Text = "menuStrip1";
			// 
			// ToolStripMenuItem_Файл
			// 
			this.ToolStripMenuItem_Файл.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuItem_Сохранить,
            this.toolStripMenuItem1,
            this.ToolStripMenuItem_Отменить_Изменения,
            this.toolStripMenuItem3,
            this.ToolStripMenuItem_Закрыть});
			this.ToolStripMenuItem_Файл.Name = "ToolStripMenuItem_Файл";
			this.ToolStripMenuItem_Файл.Size = new System.Drawing.Size(48, 20);
			this.ToolStripMenuItem_Файл.Text = "Файл";
			// 
			// ToolStripMenuItem_Сохранить
			// 
			this.ToolStripMenuItem_Сохранить.Image = global::Сейф.Properties.Resources.Сохранить_16;
			this.ToolStripMenuItem_Сохранить.Name = "ToolStripMenuItem_Сохранить";
			this.ToolStripMenuItem_Сохранить.Size = new System.Drawing.Size(191, 22);
			this.ToolStripMenuItem_Сохранить.Text = "Сохранить";
			this.ToolStripMenuItem_Сохранить.Click += new System.EventHandler(this.ToolStripMenuItem_Сохранить_Click);
			// 
			// toolStripMenuItem1
			// 
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new System.Drawing.Size(188, 6);
			// 
			// ToolStripMenuItem_Отменить_Изменения
			// 
			this.ToolStripMenuItem_Отменить_Изменения.Image = global::Сейф.Properties.Resources.Отменить_Изменения_16;
			this.ToolStripMenuItem_Отменить_Изменения.Name = "ToolStripMenuItem_Отменить_Изменения";
			this.ToolStripMenuItem_Отменить_Изменения.Size = new System.Drawing.Size(191, 22);
			this.ToolStripMenuItem_Отменить_Изменения.Text = "Отменить изменения";
			this.ToolStripMenuItem_Отменить_Изменения.Click += new System.EventHandler(this.ToolStripMenuItem_Отменить_Изменения_Click);
			// 
			// toolStripMenuItem3
			// 
			this.toolStripMenuItem3.Name = "toolStripMenuItem3";
			this.toolStripMenuItem3.Size = new System.Drawing.Size(188, 6);
			// 
			// ToolStripMenuItem_Закрыть
			// 
			this.ToolStripMenuItem_Закрыть.Name = "ToolStripMenuItem_Закрыть";
			this.ToolStripMenuItem_Закрыть.Size = new System.Drawing.Size(191, 22);
			this.ToolStripMenuItem_Закрыть.Text = "Закрыть";
			this.ToolStripMenuItem_Закрыть.Click += new System.EventHandler(this.ToolStripMenuItem_Закрыть_Click);
			// 
			// ToolStripMenuItem_Данные
			// 
			this.ToolStripMenuItem_Данные.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuItem_Добавить_Корневую_Папку,
            this.ToolStripMenuItem_Добавить_Корневую_Запись,
            this.toolStripMenuItem2,
            this.ToolStripMenuItem_Свойства});
			this.ToolStripMenuItem_Данные.Name = "ToolStripMenuItem_Данные";
			this.ToolStripMenuItem_Данные.Size = new System.Drawing.Size(62, 20);
			this.ToolStripMenuItem_Данные.Text = "Данные";
			// 
			// ToolStripMenuItem_Добавить_Корневую_Папку
			// 
			this.ToolStripMenuItem_Добавить_Корневую_Папку.Image = global::Сейф.Properties.Resources.Папка_16;
			this.ToolStripMenuItem_Добавить_Корневую_Папку.Name = "ToolStripMenuItem_Добавить_Корневую_Папку";
			this.ToolStripMenuItem_Добавить_Корневую_Папку.Size = new System.Drawing.Size(226, 22);
			this.ToolStripMenuItem_Добавить_Корневую_Папку.Text = "Добавить корневую Папку";
			this.ToolStripMenuItem_Добавить_Корневую_Папку.Click += new System.EventHandler(this.ToolStripMenuItem_Добавить_Корневую_Папку_Click);
			// 
			// ToolStripMenuItem_Добавить_Корневую_Запись
			// 
			this.ToolStripMenuItem_Добавить_Корневую_Запись.Image = global::Сейф.Properties.Resources.Запись_16;
			this.ToolStripMenuItem_Добавить_Корневую_Запись.Name = "ToolStripMenuItem_Добавить_Корневую_Запись";
			this.ToolStripMenuItem_Добавить_Корневую_Запись.Size = new System.Drawing.Size(226, 22);
			this.ToolStripMenuItem_Добавить_Корневую_Запись.Text = "Добавить корневую Запись";
			this.ToolStripMenuItem_Добавить_Корневую_Запись.Click += new System.EventHandler(this.ToolStripMenuItem_Добавить_Корневую_Запись_Click);
			// 
			// toolStripMenuItem2
			// 
			this.toolStripMenuItem2.Name = "toolStripMenuItem2";
			this.toolStripMenuItem2.Size = new System.Drawing.Size(223, 6);
			// 
			// ToolStripMenuItem_Свойства
			// 
			this.ToolStripMenuItem_Свойства.Image = global::Сейф.Properties.Resources.Свойства_16;
			this.ToolStripMenuItem_Свойства.Name = "ToolStripMenuItem_Свойства";
			this.ToolStripMenuItem_Свойства.Size = new System.Drawing.Size(226, 22);
			this.ToolStripMenuItem_Свойства.Text = "Свойства";
			this.ToolStripMenuItem_Свойства.Click += new System.EventHandler(this.ToolStripMenuItem_Свойства_Click);
			// 
			// ToolStripMenuItem_Пароль
			// 
			this.ToolStripMenuItem_Пароль.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuItem_Изменить_Пароль});
			this.ToolStripMenuItem_Пароль.Name = "ToolStripMenuItem_Пароль";
			this.ToolStripMenuItem_Пароль.Size = new System.Drawing.Size(61, 20);
			this.ToolStripMenuItem_Пароль.Text = "Пароль";
			// 
			// ToolStripMenuItem_Изменить_Пароль
			// 
			this.ToolStripMenuItem_Изменить_Пароль.Name = "ToolStripMenuItem_Изменить_Пароль";
			this.ToolStripMenuItem_Изменить_Пароль.Size = new System.Drawing.Size(171, 22);
			this.ToolStripMenuItem_Изменить_Пароль.Text = "Изменить пароль";
			this.ToolStripMenuItem_Изменить_Пароль.Click += new System.EventHandler(this.ToolStripMenuItem_Изменить_Пароль_Click);
			// 
			// ToolStripMenuItem_Справка
			// 
			this.ToolStripMenuItem_Справка.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuItem_О_Программе});
			this.ToolStripMenuItem_Справка.Name = "ToolStripMenuItem_Справка";
			this.ToolStripMenuItem_Справка.Size = new System.Drawing.Size(65, 20);
			this.ToolStripMenuItem_Справка.Text = "Справка";
			// 
			// ToolStripMenuItem_О_Программе
			// 
			this.ToolStripMenuItem_О_Программе.Image = global::Сейф.Properties.Resources.Помощь_16;
			this.ToolStripMenuItem_О_Программе.Name = "ToolStripMenuItem_О_Программе";
			this.ToolStripMenuItem_О_Программе.Size = new System.Drawing.Size(149, 22);
			this.ToolStripMenuItem_О_Программе.Text = "О программе";
			this.ToolStripMenuItem_О_Программе.Click += new System.EventHandler(this.ToolStripMenuItem_О_Программе_Click);
			// 
			// Form_Главная
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(740, 490);
			this.Controls.Add(this.SplitContainer_Главный);
			this.Controls.Add(this.MenuStrip_Главное);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.MainMenuStrip = this.MenuStrip_Главное;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.Name = "Form_Главная";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Сейф";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form_FormClosing);
			this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form_FormClosed);
			this.SplitContainer_Главный.Panel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.SplitContainer_Главный)).EndInit();
			this.SplitContainer_Главный.ResumeLayout(false);
			this.SplitContainer_Фильтр_И_Папки_Записи.Panel1.ResumeLayout(false);
			this.SplitContainer_Фильтр_И_Папки_Записи.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.SplitContainer_Фильтр_И_Папки_Записи)).EndInit();
			this.SplitContainer_Фильтр_И_Папки_Записи.ResumeLayout(false);
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel1.ResumeLayout(false);
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel1.PerformLayout();
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения)).EndInit();
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.ResumeLayout(false);
			this.ContextMenuStrip_Папки_И_Записи.ResumeLayout(false);
			this.MenuStrip_Главное.ResumeLayout(false);
			this.MenuStrip_Главное.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.SplitContainer SplitContainer_Главный;
		private System.Windows.Forms.MenuStrip MenuStrip_Главное;
		private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem_Файл;
		private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem_Данные;
		private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem_Справка;
		private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem_О_Программе;
		private System.Windows.Forms.SplitContainer SplitContainer_Фильтр_И_Папки_Записи;
		private System.Windows.Forms.SplitContainer SplitContainer_Поле_Фильтра_И_Кнопка_Очищения;
		private System.Windows.Forms.TextBox TextBox_Фильтр;
		private System.Windows.Forms.Button Button_Очистить_Фильтр;
		private Form_Главная.Компоненты.TreeView_Папки_И_Записи TreeView_Папки_И_Записи;
		private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem_Добавить_Корневую_Папку;
		private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem_Добавить_Корневую_Запись;
		private System.Windows.Forms.ContextMenuStrip ContextMenuStrip_Папки_И_Записи;
		private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem_Добавить_Корневую_Папку_2;
		private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem_Добавить_Корневую_Запись_2;
		private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem_Сохранить;
		private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
		private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem_Закрыть;
		private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
		private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem_Свойства;
		private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem_Пароль;
		private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem_Изменить_Пароль;
		private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem_Отменить_Изменения;
		private System.Windows.Forms.ToolStripSeparator toolStripMenuItem3;
	}
}