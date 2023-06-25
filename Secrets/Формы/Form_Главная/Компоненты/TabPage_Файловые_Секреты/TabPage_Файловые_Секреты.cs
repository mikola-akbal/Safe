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
			/// TabPage "Файловые секреты"
			/// </summary>
			public
			partial
			class
			TabPage_Файловые_Секреты : TabPage
			{
				/// <summary>
				/// Id Записи
				/// </summary>
				private
				readonly
				Guid
				Id_Записи;




				/// <summary>
				/// SplitContainer "Файловые Секреты"
				/// </summary>
				public
				SplitContainer
				SplitContainer_Файловые_Секреты;




				/// <summary>
				/// TreeView "Файловые Секреты"
				/// </summary>
				public
				TreeView_Файловые_Секреты
				TreeView_Файловые_Секреты;
			}
		}
	}
}
