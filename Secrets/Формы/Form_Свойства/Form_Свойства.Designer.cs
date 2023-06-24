namespace Секреты.Формы
{
	partial class Form_Свойства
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
			this.Button_OK = new System.Windows.Forms.Button();
			this.DataGridView_Свойства = new System.Windows.Forms.DataGridView();
			this.Column_Метрика = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column_Значение = new System.Windows.Forms.DataGridViewTextBoxColumn();
			((System.ComponentModel.ISupportInitialize)(this.DataGridView_Свойства)).BeginInit();
			this.SuspendLayout();
			// 
			// Button_OK
			// 
			this.Button_OK.Location = new System.Drawing.Point(195, 277);
			this.Button_OK.Name = "Button_OK";
			this.Button_OK.Size = new System.Drawing.Size(142, 36);
			this.Button_OK.TabIndex = 0;
			this.Button_OK.Text = "OK";
			this.Button_OK.UseVisualStyleBackColor = true;
			this.Button_OK.Click += new System.EventHandler(this.Button_OK_Click);
			// 
			// DataGridView_Свойства
			// 
			this.DataGridView_Свойства.AllowUserToAddRows = false;
			this.DataGridView_Свойства.AllowUserToDeleteRows = false;
			this.DataGridView_Свойства.AllowUserToResizeRows = false;
			this.DataGridView_Свойства.BackgroundColor = System.Drawing.SystemColors.Window;
			this.DataGridView_Свойства.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DataGridView_Свойства.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column_Метрика,
            this.Column_Значение});
			this.DataGridView_Свойства.GridColor = System.Drawing.Color.LightGreen;
			this.DataGridView_Свойства.Location = new System.Drawing.Point(12, 12);
			this.DataGridView_Свойства.Name = "DataGridView_Свойства";
			this.DataGridView_Свойства.ReadOnly = true;
			this.DataGridView_Свойства.RowHeadersVisible = false;
			this.DataGridView_Свойства.Size = new System.Drawing.Size(525, 247);
			this.DataGridView_Свойства.TabIndex = 3;
			// 
			// Column_Метрика
			// 
			this.Column_Метрика.HeaderText = "Метрика";
			this.Column_Метрика.Name = "Column_Метрика";
			this.Column_Метрика.ReadOnly = true;
			this.Column_Метрика.Width = 300;
			// 
			// Column_Значение
			// 
			this.Column_Значение.HeaderText = "Значение";
			this.Column_Значение.Name = "Column_Значение";
			this.Column_Значение.ReadOnly = true;
			this.Column_Значение.Width = 200;
			// 
			// Form_Свойства
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(553, 331);
			this.Controls.Add(this.DataGridView_Свойства);
			this.Controls.Add(this.Button_OK);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "Form_Свойства";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Свойства";
			((System.ComponentModel.ISupportInitialize)(this.DataGridView_Свойства)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button Button_OK;
		private System.Windows.Forms.DataGridView DataGridView_Свойства;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column_Метрика;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column_Значение;
	}
}