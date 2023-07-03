using System;




namespace Сейф.Формы
{
	public
	partial
	class
	Form_Главная
	{
		public
		static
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
				/// Выбирает TreeNode, если Id равен указанному.
				/// Ищет во всём дереве TreeNode.
				/// Возвращает true, если TreeNode найден и выбран.
				/// Возвращает false, если TreeNode не найден.
				/// </summary>
				public
				bool
				Выбрать_TreeNode_Если_Id_Равен(Guid Id)
				{
					if (Id_Папки == Id)
					{
						TreeView.SelectedNode =
						this;




						return
						true;
					}




					foreach (var TreeNode in Nodes)
					{
						if (TreeNode is TreeNode_Папка)
						{
							var
							TreeNode_Папки =
							TreeNode as TreeNode_Папка;




							if (TreeNode_Папки.Id_Папки == Id)
							{
								TreeView.SelectedNode =
								TreeNode_Папки;




								return
								true;
							}




							bool
							Результат_Выбора_Вложенного =
							TreeNode_Папки.Выбрать_TreeNode_Если_Id_Равен(Id);




							if (Результат_Выбора_Вложенного == true)
							{
								return
								true;
							}
						}
						else if (TreeNode is TreeNode_Запись)
						{
							var
							TreeNode_Записи =
							TreeNode as TreeNode_Запись;




							if (TreeNode_Записи.Id_Записи == Id)
							{
								TreeView.SelectedNode =
								TreeNode_Записи;




								return
								true;
							}
						}
						else
						{
							throw
							new
							Exception($"TreeNode может быть объектом класса TreeNode_Папка или TreeNode_Запись, ничем иным. Тип = {TreeNode.GetType().FullName}.");
						}
					}




					return
					false;
				}
			}
		}
	}
}
