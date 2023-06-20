using System;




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
				/// TreeNode Корня
				/// </summary>
				public
				class
				TreeNode_Корень : TreeNode_Папка
				{
					public
					TreeNode_Корень() : base(Guid.Empty)
					{
						ImageKey = "Корень";

						SelectedImageKey = "Корень";

						StateImageKey = "Корень";
					}
				}
			}
		}
	}
}
