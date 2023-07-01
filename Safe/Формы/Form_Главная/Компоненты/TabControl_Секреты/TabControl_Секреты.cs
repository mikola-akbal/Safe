using System;
using System.Windows.Forms;




namespace Сейф.Формы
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
			/// TabControl "Секреты"
			/// </summary>
			public
			partial
			class
			TabControl_Секреты : TabControl
			{
				/// <summary>
				/// Id Записи
				/// </summary>
				private
				readonly
				Guid
				Id_Записи;




				/// <summary>
				/// TabPage "Строковые Секреты"
				/// </summary>
				public
				TabPage_Строковые_Секреты
				TabPage_Строковые_Секреты;




				/// <summary>
				/// TabPage "Файловые Секреты"
				/// </summary>
				public
				TabPage_Файловые_Секреты
				TabPage_Файловые_Секреты;
			}
		}
	}
}
