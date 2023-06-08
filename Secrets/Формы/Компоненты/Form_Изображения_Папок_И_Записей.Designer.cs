namespace Секреты.Формы
{
	partial
	class
	Form_Изображения_Папок_И_Записей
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Изображения_Папок_И_Записей));
			this.ImageList_Изображения_Папок_И_Записей = new System.Windows.Forms.ImageList(this.components);
			this.label1 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// ImageList_Изображения_Папок_И_Записей
			// 
			this.ImageList_Изображения_Папок_И_Записей.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ImageList_Изображения_Папок_И_Записей.ImageStream")));
			this.ImageList_Изображения_Папок_И_Записей.TransparentColor = System.Drawing.Color.Transparent;
			this.ImageList_Изображения_Папок_И_Записей.Images.SetKeyName(0, "Папка_16.png");
			this.ImageList_Изображения_Папок_И_Записей.Images.SetKeyName(1, "Запись_16.png");
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(26, 26);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(413, 119);
			this.label1.TabIndex = 0;
			this.label1.Text = resources.GetString("label1.Text");
			// 
			// Form_Изображения_Папок_И_Записей
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(462, 177);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.Margin = new System.Windows.Forms.Padding(4);
			this.Name = "Form_Изображения_Папок_И_Записей";
			this.Text = "Form_Изображения_Папок_И_Записей";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.ImageList ImageList_Изображения_Папок_И_Записей;
		private System.Windows.Forms.Label label1;
	}
}