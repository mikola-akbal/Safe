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
				/// Создаёт и добавляет TreeNode Корневой Записи
				/// </summary>
				public
				TreeNode_Запись
				Добавить_TreeNode_Корневой_Записи(Guid Id_Корневой_Записи)
				{
					var
					TreeNode_Корневой_Записи =
					new TreeNode_Запись();




					TreeNode_Корневой_Записи.Id_Записи = Id_Корневой_Записи;

					Nodes.Add(TreeNode_Корневой_Записи);




					return
					TreeNode_Корневой_Записи;
				}
			}
		}
	}
}
