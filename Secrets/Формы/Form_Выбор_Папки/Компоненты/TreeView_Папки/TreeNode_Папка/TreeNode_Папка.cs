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
			public
			partial
			class
			TreeView_Папки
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
					readonly
					Guid
					Id_Папки;




					public
					TreeNode_Папка(Guid Id_Папки)
					{
						this.Id_Папки = Id_Папки;




						ImageKey = "Папка";

						SelectedImageKey = "Папка";

						StateImageKey = "Папка";
					}
				}
			}
		}
	}
}
