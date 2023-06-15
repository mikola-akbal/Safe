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
				/// Создаёт и добавляет TreeNode Корневой Папки
				/// </summary>
				private
				TreeNode_Папка
				Добавить_TreeNode_Корневой_Папки(Guid Id_Корневой_Папки)
				{
					var
					TreeNode_Корневой_Папки =
					new TreeNode_Папка();




					TreeNode_Корневой_Папки.Id_Папки = Id_Корневой_Папки;

					TreeNode_Корень.Nodes.Add(TreeNode_Корневой_Папки);




					return
					TreeNode_Корневой_Папки;
				}
			}
		}
	}
}
