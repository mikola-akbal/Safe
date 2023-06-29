namespace Сейф.Формы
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
			this.components = new System.ComponentModel.Container();
			Сейф.Формы.Form_Выбор_Папки.Компоненты.TreeNode_Корень treeNode_Корень1 = new System.Windows.Forms.TreeNode("Корень");
			this.SplitContainer_Главный = new System.Windows.Forms.SplitContainer();
			this.SplitContainer_Фильтр_И_Папки = new System.Windows.Forms.SplitContainer();
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения = new System.Windows.Forms.SplitContainer();
			this.TextBox_Фильтр = new System.Windows.Forms.TextBox();
			this.Button_Очистить_Фильтр = new System.Windows.Forms.Button();
			this.TreeView_Папки = new Сейф.Формы.Form_Выбор_Папки.Компоненты.TreeView_Папки();
			this.Button_Отмена = new System.Windows.Forms.Button();
			this.Button_OK = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.SplitContainer_Главный)).BeginInit();
			this.SplitContainer_Главный.Panel1.SuspendLayout();
			this.SplitContainer_Главный.Panel2.SuspendLayout();
			this.SplitContainer_Главный.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.SplitContainer_Фильтр_И_Папки)).BeginInit();
			this.SplitContainer_Фильтр_И_Папки.Panel1.SuspendLayout();
			this.SplitContainer_Фильтр_И_Папки.Panel2.SuspendLayout();
			this.SplitContainer_Фильтр_И_Папки.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения)).BeginInit();
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel1.SuspendLayout();
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel2.SuspendLayout();
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.SuspendLayout();
			this.SuspendLayout();
			// 
			// SplitContainer_Главный
			// 
			this.SplitContainer_Главный.Dock = System.Windows.Forms.DockStyle.Fill;
			this.SplitContainer_Главный.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
			this.SplitContainer_Главный.IsSplitterFixed = true;
			this.SplitContainer_Главный.Location = new System.Drawing.Point(0, 0);
			this.SplitContainer_Главный.Name = "SplitContainer_Главный";
			this.SplitContainer_Главный.Orientation = System.Windows.Forms.Orientation.Horizontal;
			// 
			// SplitContainer_Главный.Panel1
			// 
			this.SplitContainer_Главный.Panel1.Controls.Add(this.SplitContainer_Фильтр_И_Папки);
			this.SplitContainer_Главный.Panel1.Padding = new System.Windows.Forms.Padding(5);
			// 
			// SplitContainer_Главный.Panel2
			// 
			this.SplitContainer_Главный.Panel2.Controls.Add(this.Button_Отмена);
			this.SplitContainer_Главный.Panel2.Controls.Add(this.Button_OK);
			this.SplitContainer_Главный.Panel2.SizeChanged += new System.EventHandler(this.SplitContainer_Главный_Panel2_SizeChanged);
			this.SplitContainer_Главный.Size = new System.Drawing.Size(374, 400);
			this.SplitContainer_Главный.SplitterDistance = 345;
			this.SplitContainer_Главный.TabIndex = 0;
			// 
			// SplitContainer_Фильтр_И_Папки
			// 
			this.SplitContainer_Фильтр_И_Папки.Dock = System.Windows.Forms.DockStyle.Fill;
			this.SplitContainer_Фильтр_И_Папки.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
			this.SplitContainer_Фильтр_И_Папки.IsSplitterFixed = true;
			this.SplitContainer_Фильтр_И_Папки.Location = new System.Drawing.Point(5, 5);
			this.SplitContainer_Фильтр_И_Папки.Name = "SplitContainer_Фильтр_И_Папки";
			this.SplitContainer_Фильтр_И_Папки.Orientation = System.Windows.Forms.Orientation.Horizontal;
			// 
			// SplitContainer_Фильтр_И_Папки.Panel1
			// 
			this.SplitContainer_Фильтр_И_Папки.Panel1.Controls.Add(this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения);
			// 
			// SplitContainer_Фильтр_И_Папки.Panel2
			// 
			this.SplitContainer_Фильтр_И_Папки.Panel2.Controls.Add(this.TreeView_Папки);
			this.SplitContainer_Фильтр_И_Папки.Size = new System.Drawing.Size(364, 335);
			this.SplitContainer_Фильтр_И_Папки.SplitterDistance = 25;
			this.SplitContainer_Фильтр_И_Папки.TabIndex = 1;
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
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Size = new System.Drawing.Size(364, 25);
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.SplitterDistance = 335;
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.TabIndex = 0;
			// 
			// TextBox_Фильтр
			// 
			this.TextBox_Фильтр.Dock = System.Windows.Forms.DockStyle.Fill;
			this.TextBox_Фильтр.Location = new System.Drawing.Point(0, 0);
			this.TextBox_Фильтр.Name = "TextBox_Фильтр";
			this.TextBox_Фильтр.Size = new System.Drawing.Size(335, 24);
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
			// TreeView_Папки
			// 
			this.TreeView_Папки.Dock = System.Windows.Forms.DockStyle.Fill;
			this.TreeView_Папки.ImageIndex = 0;
			this.TreeView_Папки.Location = new System.Drawing.Point(0, 0);
			this.TreeView_Папки.Name = "TreeView_Папки";
			treeNode_Корень1.ImageKey = "Корень";
			treeNode_Корень1.Name = "";
			treeNode_Корень1.SelectedImageKey = "Корень";
			treeNode_Корень1.StateImageKey = "Корень";
			treeNode_Корень1.Text = "Корень";
			this.TreeView_Папки.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode_Корень1});
			this.TreeView_Папки.SelectedImageIndex = 0;
			this.TreeView_Папки.Size = new System.Drawing.Size(364, 306);
			this.TreeView_Папки.Sorted = true;
			this.TreeView_Папки.TabIndex = 0;
			// 
			// Button_Отмена
			// 
			this.Button_Отмена.Location = new System.Drawing.Point(202, 3);
			this.Button_Отмена.Name = "Button_Отмена";
			this.Button_Отмена.Size = new System.Drawing.Size(145, 36);
			this.Button_Отмена.TabIndex = 1;
			this.Button_Отмена.Text = "Отмена";
			this.Button_Отмена.UseVisualStyleBackColor = true;
			this.Button_Отмена.Click += new System.EventHandler(this.Button_Отмена_Click);
			// 
			// Button_OK
			// 
			this.Button_OK.Location = new System.Drawing.Point(29, 3);
			this.Button_OK.Name = "Button_OK";
			this.Button_OK.Size = new System.Drawing.Size(145, 36);
			this.Button_OK.TabIndex = 0;
			this.Button_OK.Text = "OK";
			this.Button_OK.UseVisualStyleBackColor = true;
			this.Button_OK.Click += new System.EventHandler(this.Button_OK_Click);
			// 
			// Form_Выбор_Папки
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(374, 400);
			this.Controls.Add(this.SplitContainer_Главный);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MinimumSize = new System.Drawing.Size(341, 200);
			this.Name = "Form_Выбор_Папки";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Выберите папку";
			this.Load += new System.EventHandler(this.Form_Выбор_Папки_Load);
			this.SplitContainer_Главный.Panel1.ResumeLayout(false);
			this.SplitContainer_Главный.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.SplitContainer_Главный)).EndInit();
			this.SplitContainer_Главный.ResumeLayout(false);
			this.SplitContainer_Фильтр_И_Папки.Panel1.ResumeLayout(false);
			this.SplitContainer_Фильтр_И_Папки.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.SplitContainer_Фильтр_И_Папки)).EndInit();
			this.SplitContainer_Фильтр_И_Папки.ResumeLayout(false);
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel1.ResumeLayout(false);
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel1.PerformLayout();
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения)).EndInit();
			this.SplitContainer_Поле_Фильтра_И_Кнопка_Очищения.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.SplitContainer SplitContainer_Главный;
		private System.Windows.Forms.Button Button_Отмена;
		private System.Windows.Forms.Button Button_OK;
		private System.Windows.Forms.SplitContainer SplitContainer_Фильтр_И_Папки;
		private System.Windows.Forms.SplitContainer SplitContainer_Поле_Фильтра_И_Кнопка_Очищения;
		private System.Windows.Forms.TextBox TextBox_Фильтр;
		private System.Windows.Forms.Button Button_Очистить_Фильтр;
		private Form_Выбор_Папки.Компоненты.TreeView_Папки TreeView_Папки;
	}
}