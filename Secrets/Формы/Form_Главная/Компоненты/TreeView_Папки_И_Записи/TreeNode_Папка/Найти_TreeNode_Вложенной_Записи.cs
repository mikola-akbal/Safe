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
				public
				partial
				class
				TreeNode_Папка
				{
					/// <summary>
					/// Находит в TreeNode Папки TreeNode Вложенной Записи и возвращает его.
					/// Возвращает null, если TreeNode Вложенной Записи с таким Id не найден.
					/// Ищет только среди детей.
					/// </summary>
					private
					TreeNode_Запись
					Найти_TreeNode_Вложенной_Записи(Guid Id_Вложенной_Записи)
					{
						foreach (var Вложенный_TreeNode in Вложенные_TreeNode)
						{
							if (Вложенный_TreeNode is TreeNode_Запись)
							{
								var
								TreeNode_Вложенной_Записи =
								Вложенный_TreeNode as TreeNode_Запись;




								if (TreeNode_Вложенной_Записи.Id_Записи == Id_Вложенной_Записи)
								{
									return
									TreeNode_Вложенной_Записи;
								}
							}
						}




						return
						null;
					}
				}
			}
		}
	}
}
