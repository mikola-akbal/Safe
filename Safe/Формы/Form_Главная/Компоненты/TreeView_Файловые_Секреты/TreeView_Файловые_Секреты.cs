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
			/// TreeView "Файловые Секреты"
			/// </summary>
			public
			partial
			class
			TreeView_Файловые_Секреты : TreeView
			{
				/// <summary>
				/// Id Записи
				/// </summary>
				public
				readonly
				Guid
				Id_Записи;
			}
		}
	}
}
