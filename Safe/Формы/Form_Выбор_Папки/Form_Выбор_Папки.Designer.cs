namespace Safe.Формы
{
	partial class Form_Выбор_Папки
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
			SplitContainer_Фильтр_И_Папки = new SplitContainer();
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения = new SplitContainer();
			TextBox_Фильтр = new TextBox();
			Button_Очистить_Фильтр = new Button();
			TreeView_Папки = new Компоненты.TreeView_Папки();
			Button_Отмена = new Button();
			Button_OK = new Button();
			((System.ComponentModel.ISupportInitialize)SplitContainer_Главный).BeginInit();
			SplitContainer_Главный.Panel1.SuspendLayout();
			SplitContainer_Главный.Panel2.SuspendLayout();
			SplitContainer_Главный.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)SplitContainer_Фильтр_И_Папки).BeginInit();
			SplitContainer_Фильтр_И_Папки.Panel1.SuspendLayout();
			SplitContainer_Фильтр_И_Папки.Panel2.SuspendLayout();
			SplitContainer_Фильтр_И_Папки.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)SplitContainer_Поле_Фильтра_И_Кнопка_Очищения).BeginInit();
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel1.SuspendLayout();
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel2.SuspendLayout();
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.SuspendLayout();
			SuspendLayout();
			// 
			// SplitContainer_Главный
			// 
			SplitContainer_Главный.Dock = DockStyle.Fill;
			SplitContainer_Главный.FixedPanel = FixedPanel.Panel2;
			SplitContainer_Главный.IsSplitterFixed = true;
			SplitContainer_Главный.Location = new Point(0, 0);
			SplitContainer_Главный.Name = "SplitContainer_Главный";
			SplitContainer_Главный.Orientation = Orientation.Horizontal;
			// 
			// SplitContainer_Главный.Panel1
			// 
			SplitContainer_Главный.Panel1.Controls.Add(SplitContainer_Фильтр_И_Папки);
			SplitContainer_Главный.Panel1.Padding = new Padding(5);
			// 
			// SplitContainer_Главный.Panel2
			// 
			SplitContainer_Главный.Panel2.Controls.Add(Button_Отмена);
			SplitContainer_Главный.Panel2.Controls.Add(Button_OK);
			SplitContainer_Главный.Panel2.SizeChanged += SplitContainer_Главный_Panel2_SizeChanged;
			SplitContainer_Главный.Size = new Size(374, 400);
			SplitContainer_Главный.SplitterDistance = 345;
			SplitContainer_Главный.TabIndex = 0;
			// 
			// SplitContainer_Фильтр_И_Папки
			// 
			SplitContainer_Фильтр_И_Папки.Dock = DockStyle.Fill;
			SplitContainer_Фильтр_И_Папки.FixedPanel = FixedPanel.Panel1;
			SplitContainer_Фильтр_И_Папки.IsSplitterFixed = true;
			SplitContainer_Фильтр_И_Папки.Location = new Point(5, 5);
			SplitContainer_Фильтр_И_Папки.Name = "SplitContainer_Фильтр_И_Папки";
			SplitContainer_Фильтр_И_Папки.Orientation = Orientation.Horizontal;
			// 
			// SplitContainer_Фильтр_И_Папки.Panel1
			// 
			SplitContainer_Фильтр_И_Папки.Panel1.Controls.Add(SplitContainer_Поле_Фильтра_И_Кнопка_Очищения);
			// 
			// SplitContainer_Фильтр_И_Папки.Panel2
			// 
			SplitContainer_Фильтр_И_Папки.Panel2.Controls.Add(TreeView_Папки);
			SplitContainer_Фильтр_И_Папки.Size = new Size(364, 335);
			SplitContainer_Фильтр_И_Папки.SplitterDistance = 25;
			SplitContainer_Фильтр_И_Папки.TabIndex = 1;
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
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Size = new Size(364, 25);
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.SplitterDistance = 335;
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.TabIndex = 0;
			// 
			// TextBox_Фильтр
			// 
			TextBox_Фильтр.Dock = DockStyle.Fill;
			TextBox_Фильтр.Location = new Point(0, 0);
			TextBox_Фильтр.Name = "TextBox_Фильтр";
			TextBox_Фильтр.Size = new Size(335, 24);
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
			// TreeView_Папки
			// 
			TreeView_Папки.Dock = DockStyle.Fill;
			TreeView_Папки.ImageIndex = 0;
			TreeView_Папки.Location = new Point(0, 0);
			TreeView_Папки.Name = "TreeView_Папки";
			TreeView_Папки.SelectedImageIndex = 0;
			TreeView_Папки.Size = new Size(364, 306);
			TreeView_Папки.Sorted = true;
			TreeView_Папки.TabIndex = 0;
			TreeView_Папки.BeforeSelect += TreeView_Папки_BeforeSelect;
			// 
			// Button_Отмена
			// 
			Button_Отмена.Location = new Point(202, 3);
			Button_Отмена.Name = "Button_Отмена";
			Button_Отмена.Size = new Size(145, 36);
			Button_Отмена.TabIndex = 1;
			Button_Отмена.Text = "Отмена";
			Button_Отмена.UseVisualStyleBackColor = true;
			Button_Отмена.Click += Button_Отмена_Click;
			// 
			// Button_OK
			// 
			Button_OK.Location = new Point(29, 3);
			Button_OK.Name = "Button_OK";
			Button_OK.Size = new Size(145, 36);
			Button_OK.TabIndex = 0;
			Button_OK.Text = "OK";
			Button_OK.UseVisualStyleBackColor = true;
			Button_OK.Click += Button_OK_Click;
			// 
			// Form_Выбор_Папки
			// 
			AutoScaleDimensions = new SizeF(9F, 17F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(374, 400);
			Controls.Add(SplitContainer_Главный);
			Font = new Font("Courier New", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
			Margin = new Padding(4);
			MinimizeBox = false;
			MinimumSize = new Size(341, 200);
			Name = "Form_Выбор_Папки";
			StartPosition = FormStartPosition.CenterParent;
			Text = "Выберите папку";
			FormClosing += Form_Выбор_Папки_FormClosing;
			Load += Form_Выбор_Папки_Load;
			SplitContainer_Главный.Panel1.ResumeLayout(false);
			SplitContainer_Главный.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)SplitContainer_Главный).EndInit();
			SplitContainer_Главный.ResumeLayout(false);
			SplitContainer_Фильтр_И_Папки.Panel1.ResumeLayout(false);
			SplitContainer_Фильтр_И_Папки.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)SplitContainer_Фильтр_И_Папки).EndInit();
			SplitContainer_Фильтр_И_Папки.ResumeLayout(false);
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel1.ResumeLayout(false);
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel1.PerformLayout();
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)SplitContainer_Поле_Фильтра_И_Кнопка_Очищения).EndInit();
			SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.ResumeLayout(false);
			ResumeLayout(false);
		}

		#endregion

		private SplitContainer SplitContainer_Главный;
		private Button Button_Отмена;
		private Button Button_OK;
		private SplitContainer SplitContainer_Фильтр_И_Папки;
		private SplitContainer SplitContainer_Поле_Фильтра_И_Кнопка_Очищения;
		private TextBox TextBox_Фильтр;
		private Button Button_Очистить_Фильтр;
		private Form_Выбор_Папки.Компоненты.TreeView_Папки TreeView_Папки;
	}
}