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
				/// Button "Имя->Выбор"
				/// </summary>
				private
				Button
				Button_Имя_Выбор;




				/// <summary>
				/// Label "Значение строкового секрета"
				/// </summary>
				private
				Label
				Label_Значение;




				/// <summary>
				/// Button "Копировать"
				/// </summary>
				private
				Button
				Button_Копировать;




				/// <summary>
				/// Button "Значение->Выбор"
				/// </summary>
				private
				Button
				Button_Значение_Выбор;




				/// <summary>
				/// TextBox со значением Строкового Секрета
				/// </summary>
				private
				TextBox
				TextBox_Значение;




				/// <summary>
				/// Button "Видимость"
				/// </summary>
				private
				Button
				Button_Видимость;




				/// <summary>
				/// Button "Генерирование пароля"
				/// </summary>
				private
				Button
				Button_Генерирование_Пароля;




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




				/// <summary>
				/// Char скрытого символа
				/// </summary>
				private
				const
				Char
				Char_Скрытый_Символ =
				'●';
			}
		}
	}
}
