using System;
using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Выбор_Папки : Form
	{
		/// <summary>
		/// Данные, которые отображает Form_Выбор_Папки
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
		}
	}
}
