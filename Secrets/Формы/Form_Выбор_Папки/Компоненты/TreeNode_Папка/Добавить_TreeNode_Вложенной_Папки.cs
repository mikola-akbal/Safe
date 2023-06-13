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
			TreeNode_Папка
			{
				/// <summary>
				/// Создаёт и добавляет TreeNode Вложенной Папки
				/// </summary>
				private
				TreeNode_Папка
				Добавить_TreeNode_Вложенной_Папки(Guid Id_Вложенной_Папки)
				{
					var
					TreeNode_Вложенной_Папки =
					new TreeNode_Папка();




					TreeNode_Вложенной_Папки.Id_Папки = Id_Вложенной_Папки;

					Nodes.Add(TreeNode_Вложенной_Папки);




					return
					TreeNode_Вложенной_Папки;
				}
			}
		}
	}
}
