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
			DataGridView_Список_Вхождений = new DataGridView();
			Column_Строка = new DataGridViewTextBoxColumn();
			Column_Количество = new DataGridViewTextBoxColumn();
			Column_Частота = new DataGridViewTextBoxColumn();
			((System.ComponentModel.ISupportInitialize)DataGridView_Список_Вхождений).BeginInit();
			SuspendLayout();
			// 
			// DataGridView_Список_Вхождений
			// 
			DataGridView_Список_Вхождений.BackgroundColor = SystemColors.Window;
			DataGridView_Список_Вхождений.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			DataGridView_Список_Вхождений.ColumnHeadersVisible = false;
			DataGridView_Список_Вхождений.Columns.AddRange(new DataGridViewColumn[] { Column_Строка, Column_Количество, Column_Частота });
			DataGridView_Список_Вхождений.Dock = DockStyle.Fill;
			DataGridView_Список_Вхождений.Location = new Point(0, 0);
			DataGridView_Список_Вхождений.Name = "DataGridView_Список_Вхождений";
			DataGridView_Список_Вхождений.RowHeadersVisible = false;
			DataGridView_Список_Вхождений.RowTemplate.Height = 25;
			DataGridView_Список_Вхождений.ShowCellErrors = false;
			DataGridView_Список_Вхождений.ShowEditingIcon = false;
			DataGridView_Список_Вхождений.ShowRowErrors = false;
			DataGridView_Список_Вхождений.Size = new Size(197, 212);
			DataGridView_Список_Вхождений.TabIndex = 1;
			// 
			// Column_Строка
			// 
			Column_Строка.HeaderText = "Строка";
			Column_Строка.Name = "Column_Строка";
			// 
			// Column_Количество
			// 
			Column_Количество.HeaderText = "Количество";
			Column_Количество.Name = "Column_Количество";
			// 
			// Column_Частота
			// 
			Column_Частота.HeaderText = "Частота";
			Column_Частота.Name = "Column_Частота";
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
			((System.ComponentModel.ISupportInitialize)DataGridView_Список_Вхождений).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private DataGridView DataGridView_Список_Вхождений;
		private DataGridViewTextBoxColumn Column_Строка;
		private DataGridViewTextBoxColumn Column_Количество;
		private DataGridViewTextBoxColumn Column_Частота;
	}
}