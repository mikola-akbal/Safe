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
					/// Находит в TreeNode Папки TreeNode Папки и возвращает его.
					/// Ищёт во всём дереве папки.
					/// Возвращает null, если TreeNode Папки с таким Id не найден.
					/// </summary>
					public
					TreeNode_Папка
					Найти_TreeNode_Папки(Guid Id_Папки)
					{
						foreach (var Вложенный_TreeNode in Вложенные_TreeNode)
						{
							if (Вложенный_TreeNode is TreeNode_Папка)
							{
								var
								TreeNode_Вложенной_Папки =
								Вложенный_TreeNode as TreeNode_Папка;




								if (TreeNode_Вложенной_Папки.Id_Папки == Id_Папки)
								{
									return
									TreeNode_Вложенной_Папки;
								}




								var
								TreeNode_Папки =
								TreeNode_Вложенной_Папки.Найти_TreeNode_Папки(Id_Папки);




								if (TreeNode_Папки != null)
								{
									return
									TreeNode_Папки;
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
