using System;
using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Выбор_Папки
	{
		private
		partial
		class
		Компоненты
		{
			/// <summary>
			/// TreeNode Папки
			/// </summary>
			public
			partial
			class
			TreeNode_Папка : TreeNode
			{
				/// <summary>
				/// Id Папки
				/// </summary>
				public
				Guid
				Id_Папки
				{ get; set; }




				public
				TreeNode_Папка()
				{
					ImageKey = "Папка";

					SelectedImageKey = "Папка";

					StateImageKey = "Папка";
				}
			}
		}
	}
}
