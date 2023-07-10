using System;
using System.Windows.Forms;




namespace Safe.Формы
{
	/// <summary>
	/// Form "Выбор Папки"
	/// </summary>
	public
	partial
	class
	Form_Выбор_Папки : Form
	{
		/// <summary>
		/// Данные, которые отображает Form "Выбор Папки"
		/// </summary>
		/// 
		/// <remarks>
		/// Всегда не равны null
		/// </remarks>
		private
		Сущности.Данные
		Данные
		{ get; set; } =
		new Сущности.Данные();




		public
		Form_Выбор_Папки()
		{
			InitializeComponent();

			Icon = Properties.Resources.Иконка_Приложения;

			Установить_Положение_Кнопок_OK_И_Отмена();
		}




		private
		void
		Form_Выбор_Папки_Load(object sender, EventArgs e)
		{
			TreeView_Папки.Отобразить(Данные);
		}




		private
		void
		SplitContainer_Главный_Panel2_SizeChanged(object sender, EventArgs e)
		{
			Установить_Положение_Кнопок_OK_И_Отмена();
		}




		private
		void
		Установить_Положение_Кнопок_OK_И_Отмена()
		{
			int
			Ширина_Свободного_Пространства =
			SplitContainer_Главный.Panel2.Width - Button_OK.Width - Button_Отмена.Width;




			int
			Интервал =
			Ширина_Свободного_Пространства / 3;




			SplitContainer_Главный.Panel2.SuspendLayout();




			Button_OK.Left = Интервал;

			Button_Отмена.Left = Button_OK.Right + Интервал;




			SplitContainer_Главный.Panel2.ResumeLayout();
		}
	}
}
