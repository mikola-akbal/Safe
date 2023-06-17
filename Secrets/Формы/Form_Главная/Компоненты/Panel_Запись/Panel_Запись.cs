using System;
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
			Panel_Запись : Panel
			{
				/// <summary>
				/// Id Записи
				/// </summary>
				public
				readonly
				Guid
				Id_Записи;




				/// <summary>
				/// Главный TabControl
				/// </summary>
				private
				TabControl
				TabControl_Главный;




				/// <summary>
				/// TabPage "Основное"
				/// </summary>
				private
				TabPage
				TabPage_Основное;




				/// <summary>
				/// TabPage "Строковые секреты"
				/// </summary>
				private
				TabPage
				TabPage_Строковые_Секреты;




				/// <summary>
				/// TabPage "Файловые секреты"
				/// </summary>
				private
				TabPage
				TabPage_Файловые_Секреты;




				/// <summary>
				/// Label "Имя записи"
				/// </summary>
				private
				Label
				Label_Запись_Имя;




				/// <summary>
				/// TextBox с именем Записи
				/// </summary>
				private
				TextBox
				TextBox_Запись_Имя;




				/// <summary>
				/// Label "Комментарий записи"
				/// </summary>
				private
				Label
				Label_Запись_Комментарий;




				/// <summary>
				/// TextBox с комментарием Записи
				/// </summary>
				private
				TextBox
				TextBox_Запись_Комментарий;
			}
		}
	}
}
