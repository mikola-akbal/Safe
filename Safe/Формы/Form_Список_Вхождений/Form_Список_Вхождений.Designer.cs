namespace Safe.Формы
{
	partial class Form_Список_Вхождений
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
			DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
			DataGridView_Список_Вхождений = new DataGridView();
			Column_Строка = new DataGridViewTextBoxColumn();
			Column_Дефис_0 = new DataGridViewTextBoxColumn();
			Column_Количество = new DataGridViewTextBoxColumn();
			Column_Дефис_1 = new DataGridViewTextBoxColumn();
			Column_Частота = new DataGridViewTextBoxColumn();
			((System.ComponentModel.ISupportInitialize)DataGridView_Список_Вхождений).BeginInit();
			SuspendLayout();
			// 
			// DataGridView_Список_Вхождений
			// 
			DataGridView_Список_Вхождений.AllowUserToAddRows = false;
			DataGridView_Список_Вхождений.AllowUserToDeleteRows = false;
			DataGridView_Список_Вхождений.AllowUserToOrderColumns = true;
			DataGridView_Список_Вхождений.AllowUserToResizeColumns = false;
			DataGridView_Список_Вхождений.AllowUserToResizeRows = false;
			DataGridView_Список_Вхождений.BackgroundColor = Color.FromArgb(253, 253, 253);
			DataGridView_Список_Вхождений.CellBorderStyle = DataGridViewCellBorderStyle.None;
			DataGridView_Список_Вхождений.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
			DataGridView_Список_Вхождений.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
			DataGridView_Список_Вхождений.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			DataGridView_Список_Вхождений.ColumnHeadersVisible = false;
			DataGridView_Список_Вхождений.Columns.AddRange(new DataGridViewColumn[] { Column_Строка, Column_Дефис_0, Column_Количество, Column_Дефис_1, Column_Частота });
			dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle1.BackColor = Color.FromArgb(253, 253, 253);
			dataGridViewCellStyle1.Font = new Font("Courier New", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
			dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
			dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(179, 215, 243);
			dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
			dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
			DataGridView_Список_Вхождений.DefaultCellStyle = dataGridViewCellStyle1;
			DataGridView_Список_Вхождений.Dock = DockStyle.Fill;
			DataGridView_Список_Вхождений.EditMode = DataGridViewEditMode.EditProgrammatically;
			DataGridView_Список_Вхождений.EnableHeadersVisualStyles = false;
			DataGridView_Список_Вхождений.GridColor = Color.FromArgb(253, 253, 253);
			DataGridView_Список_Вхождений.Location = new Point(0, 0);
			DataGridView_Список_Вхождений.MultiSelect = false;
			DataGridView_Список_Вхождений.Name = "DataGridView_Список_Вхождений";
			DataGridView_Список_Вхождений.ReadOnly = true;
			DataGridView_Список_Вхождений.RowHeadersVisible = false;
			DataGridView_Список_Вхождений.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
			DataGridView_Список_Вхождений.RowTemplate.Height = 25;
			DataGridView_Список_Вхождений.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			DataGridView_Список_Вхождений.ShowCellErrors = false;
			DataGridView_Список_Вхождений.ShowEditingIcon = false;
			DataGridView_Список_Вхождений.ShowRowErrors = false;
			DataGridView_Список_Вхождений.Size = new Size(197, 212);
			DataGridView_Список_Вхождений.TabIndex = 1;
			DataGridView_Список_Вхождений.CellClick += DataGridView_Список_Вхождений_CellClick;
			DataGridView_Список_Вхождений.CellMouseMove += DataGridView_Список_Вхождений_CellMouseMove;
			// 
			// Column_Строка
			// 
			Column_Строка.HeaderText = "Строка";
			Column_Строка.Name = "Column_Строка";
			Column_Строка.ReadOnly = true;
			Column_Строка.Resizable = DataGridViewTriState.False;
			Column_Строка.SortMode = DataGridViewColumnSortMode.NotSortable;
			Column_Строка.Width = 10;
			// 
			// Column_Дефис_0
			// 
			Column_Дефис_0.HeaderText = "Дефис 0";
			Column_Дефис_0.MaxInputLength = 10;
			Column_Дефис_0.Name = "Column_Дефис_0";
			Column_Дефис_0.ReadOnly = true;
			Column_Дефис_0.Resizable = DataGridViewTriState.False;
			Column_Дефис_0.SortMode = DataGridViewColumnSortMode.NotSortable;
			Column_Дефис_0.Width = 10;
			// 
			// Column_Количество
			// 
			Column_Количество.HeaderText = "Количество";
			Column_Количество.MaxInputLength = 50;
			Column_Количество.Name = "Column_Количество";
			Column_Количество.ReadOnly = true;
			Column_Количество.Resizable = DataGridViewTriState.False;
			Column_Количество.SortMode = DataGridViewColumnSortMode.NotSortable;
			Column_Количество.Width = 10;
			// 
			// Column_Дефис_1
			// 
			Column_Дефис_1.HeaderText = "Дефис 1";
			Column_Дефис_1.MaxInputLength = 10;
			Column_Дефис_1.Name = "Column_Дефис_1";
			Column_Дефис_1.ReadOnly = true;
			Column_Дефис_1.Resizable = DataGridViewTriState.False;
			Column_Дефис_1.SortMode = DataGridViewColumnSortMode.NotSortable;
			Column_Дефис_1.Width = 10;
			// 
			// Column_Частота
			// 
			Column_Частота.HeaderText = "Частота";
			Column_Частота.MaxInputLength = 50;
			Column_Частота.Name = "Column_Частота";
			Column_Частота.ReadOnly = true;
			Column_Частота.Resizable = DataGridViewTriState.False;
			Column_Частота.SortMode = DataGridViewColumnSortMode.NotSortable;
			Column_Частота.Width = 10;
			// 
			// Form_Список_Вхождений
			// 
			AutoScaleDimensions = new SizeF(9F, 17F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(197, 212);
			ControlBox = false;
			Controls.Add(DataGridView_Список_Вхождений);
			Font = new Font("Courier New", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
			FormBorderStyle = FormBorderStyle.None;
			Margin = new Padding(4, 3, 4, 3);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "Form_Список_Вхождений";
			ShowIcon = false;
			ShowInTaskbar = false;
			StartPosition = FormStartPosition.Manual;
			Deactivate += Form_Список_Вхождений_Deactivate;
			((System.ComponentModel.ISupportInitialize)DataGridView_Список_Вхождений).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private DataGridView DataGridView_Список_Вхождений;
		private DataGridViewTextBoxColumn Column_Строка;
		private DataGridViewTextBoxColumn Column_Дефис_0;
		private DataGridViewTextBoxColumn Column_Количество;
		private DataGridViewTextBoxColumn Column_Дефис_1;
		private DataGridViewTextBoxColumn Column_Частота;
	}
}