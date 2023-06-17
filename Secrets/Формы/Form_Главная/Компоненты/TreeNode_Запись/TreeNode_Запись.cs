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
				Guid
				Id_Записи
				{ get; set; }




				public
				TreeNode_Запись()
				{
					ImageKey = "Запись";

					SelectedImageKey = "Запись";

					StateImageKey = "Запись";
				}
			}
		}
	}
}
