using System;
using System.Windows.Forms;




namespace Safe.Формы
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
			/// TabPage "Строковые Секреты"
			/// </summary>
			public
			partial
			class
			TabPage_Строковые_Секреты : TabPage
			{
				/// <summary>
				/// Id Записи
				/// </summary>
				private
				readonly
				Guid
				Id_Записи;




				/// <summary>
				/// SplitContainer "Строковые Секреты"
				/// </summary>
				public
				SplitContainer
				SplitContainer_Строковые_Секреты;




				/// <summary>
				/// TreeView "Строковые Секреты"
				/// </summary>
				public
				TreeView_Строковые_Секреты
				TreeView_Строковые_Секреты;




				/// <summary>
				/// Заголовок TabPage "Строковые Секреты"
				/// </summary>
				private
				const
				string
				Заголовок =
				"Строковые Секреты";
			}
		}
	}
}
