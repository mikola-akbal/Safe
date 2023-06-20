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
					/// Находит в TreeNode Папки TreeNode Вложенной Папки и возвращает его.
					/// Возвращает null, если TreeNode Вложенной Папки с таким Id не найден.
					/// Ищет только среди детей.
					/// </summary>
					private
					TreeNode_Папка
					Найти_TreeNode_Вложенной_Папки(Guid Id_Вложенной_Папки)
					{
						foreach (var Вложенный_TreeNode in Вложенные_TreeNode)
						{
							if (Вложенный_TreeNode is TreeNode_Папка)
							{
								var
								TreeNode_Вложенной_Папки =
								Вложенный_TreeNode as TreeNode_Папка;




								if (TreeNode_Вложенной_Папки.Id_Папки == Id_Вложенной_Папки)
								{
									return
									TreeNode_Вложенной_Папки;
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
