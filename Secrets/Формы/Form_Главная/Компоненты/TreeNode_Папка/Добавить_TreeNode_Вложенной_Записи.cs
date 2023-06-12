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
			TreeNode_Папка
			{
				/// <summary>
				/// Создаёт и добавляет TreeNode Вложенной Записи
				/// </summary>
				private
				TreeNode_Запись
				Добавить_TreeNode_Вложенной_Записи(Guid Id_Вложенной_Записи)
				{
					var
					TreeNode_Вложенной_Записи =
					new TreeNode_Запись();




					TreeNode_Вложенной_Записи.Id_Записи = Id_Вложенной_Записи;

					Nodes.Add(TreeNode_Вложенной_Записи);




					return
					TreeNode_Вложенной_Записи;
				}
			}
		}
	}
}
