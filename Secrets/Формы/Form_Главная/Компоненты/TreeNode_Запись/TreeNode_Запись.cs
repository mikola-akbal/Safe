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
			/// TreeNode Записи
			/// </summary>
			public
			partial
			class
			TreeNode_Запись : TreeNode
			{
				/// <summary>
				/// Id Записи
				/// </summary>
				public
				readonly
				Guid
				Id_Записи;




				public
				TreeNode_Запись(Guid Id_Записи)
				{
					this.Id_Записи = Id_Записи;




					ImageKey = "Запись";

					SelectedImageKey = "Запись";

					StateImageKey = "Запись";
				}
			}
		}
	}
}
