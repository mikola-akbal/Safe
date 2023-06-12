using System;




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
			public
			partial
			class
			TreeView_Папки_И_Записи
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

					Nodes.Add(TreeNode_Корневой_Папки);




					return
					TreeNode_Корневой_Папки;
				}
			}
		}
	}
}
