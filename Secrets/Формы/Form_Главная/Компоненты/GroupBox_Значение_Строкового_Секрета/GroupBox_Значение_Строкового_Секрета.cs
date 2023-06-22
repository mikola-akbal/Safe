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
			/// GroupBox "Значение Строкового Секрета"
			/// </summary>
			public
			partial
			class
			GroupBox_Значение_Строкового_Секрета : GroupBox
			{
				/// <summary>
				/// Id Строкового Секрета
				/// </summary>
				public
				readonly
				Guid
				Id_Строкового_Секрета;




				/// <summary>
				/// Button "Копировать"
				/// </summary>
				private
				Button
				Button_Копировать;




				/// <summary>
				/// Button "Генерирование пароля"
				/// </summary>
				private
				Button
				Button_Генерирование_Пароля;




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
