using System;
using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная
	{
		public
		static
		partial
		class
		Компоненты
		{
			/// <summary>
			/// TabPage "Основное"
			/// </summary>
			public
			partial
			class
			TabPage_Основное : TabPage
			{
				/// <summary>
				/// Id Записи
				/// </summary>
				private
				readonly
				Guid
				Id_Записи;




				/// <summary>
				/// Label "Имя записи"
				/// </summary>
				private
				Label
				Label_Имя;




				/// <summary>
				/// TextBox с именем Записи
				/// </summary>
				private
				TextBox
				TextBox_Имя;




				/// <summary>
				/// Label "Комментарий записи"
				/// </summary>
				private
				Label
				Label_Комментарий;




				/// <summary>
				/// TextBox с комментарием Записи
				/// </summary>
				private
				TextBox
				TextBox_Комментарий;
			}
		}
	}
}
