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
			/// TabControl "Главный"
			/// </summary>
			public
			partial
			class
			TabControl_Главный : TabControl
			{
				/// <summary>
				/// Id Записи
				/// </summary>
				private
				readonly
				Guid
				Id_Записи;




				/// <summary>
				/// TabPage "Основное"
				/// </summary>
				public
				TabPage_Основное
				TabPage_Основное;




				/// <summary>
				/// TabPage "Строковые секреты"
				/// </summary>
				public
				TabPage_Строковые_Секреты
				TabPage_Строковые_Секреты;




				/// <summary>
				/// TabPage "Файловые секреты"
				/// </summary>
				public
				TabPage_Файловые_Секреты
				TabPage_Файловые_Секреты;
			}
		}
	}
}
