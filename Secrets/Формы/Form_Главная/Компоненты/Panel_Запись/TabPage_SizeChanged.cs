using System;
using System.Drawing;
using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная
	{
		private
		partial
		class
		Компоненты
		{
			public
			partial
			class
			Panel_Запись
			{
				/// <summary>
				/// Обработчик события "SizeChanged"
				/// </summary>
				private
				void
				TabPage_Основное_SizeChanged(object sender, EventArgs e)
				{
					TextBox_Запись_Имя.Width = TabPage_Основное.Width - TextBox_Запись_Имя.Left - 5;

					TextBox_Запись_Комментарий.Width = TabPage_Основное.Width - TextBox_Запись_Комментарий.Left - 5;
				}
			}
		}
	}
}
