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
			/// <summary>
			/// Panel "Строковый Секрет"
			/// </summary>
			public
			partial
			class
			Panel_Строковый_Секрет : Panel
			{
				/// <summary>
				/// Id Строкового Секрета
				/// </summary>
				public
				readonly
				Guid
				Id_Строкового_Секрета;




				/// <summary>
				/// Label "Имя строкового секрета"
				/// </summary>
				private
				Label
				Label_Имя;




				/// <summary>
				/// TextBox с именем Строкового Секрета
				/// </summary>
				private
				TextBox
				TextBox_Имя;




				/// <summary>
				/// Label "Значение строкового секрета"
				/// </summary>
				private
				Label
				Label_Значение;




				/// <summary>
				/// TextBox со значением Строкового Секрета
				/// </summary>
				private
				TextBox
				TextBox_Значение;




				/// <summary>
				/// Button "Копировать"
				/// </summary>
				private
				Button
				Button_Копировать;




				/// <summary>
				/// Label "Комментарий"
				/// </summary>
				private
				Label
				Label_Комментарий;




				/// <summary>
				/// TextBox с комментарием Строкового Секрета
				/// </summary>
				private
				TextBox
				TextBox_Комментарий;
			}
		}
	}
}
