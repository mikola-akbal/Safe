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
				public
				void
				Отобразить(Сущности.Данные Данные)
				{
					if (Данные == null)
					{
						throw
						new
						ArgumentNullException($"Данные == null");
					}




					SuspendLayout();




					// Удаляем исчезнувшие элементы и обновляем оставшиеся




					int
					Индекс_Корневого_TreeNode = 0;

					while (true)
					{
						// Дошли до конца

						if (Индекс_Корневого_TreeNode >= Корневые_TreeNode.Count)
						{
							break;
						}




						var
						Корневой_TreeNode =
						Корневые_TreeNode[Индекс_Корневого_TreeNode];




						if (Корневой_TreeNode is TreeNode_Папка)
						{
							var
							TreeNode_Корневой_Папки =
							Корневой_TreeNode as TreeNode_Папка;




							var
							Корневая_Папка =
							Данные.Найти_Корневую_Папку(TreeNode_Корневой_Папки.Id_Папки);




							if (Корневая_Папка == null)
							{
								Корневые_TreeNode.RemoveAt(Индекс_Корневого_TreeNode);

								continue;
							}




							TreeNode_Корневой_Папки.Отобразить(Корневая_Папка);
						}
						else
						{
							throw
							new
							Exception($"Корневой_TreeNode может быть объектом класса TreeNode_Папка, ничем иным. Тип узла = {Корневой_TreeNode.GetType().FullName}.");
						}




						Индекс_Корневого_TreeNode++;
					}




					// Добавляем новые элементы




					foreach (var Корневая_Папка in Данные.Корневые_Папки)
					{
						var
						TreeNode_Корневой_Папки =
						Найти_TreeNode_Корневой_Папки(Корневая_Папка.Id);




						if (TreeNode_Корневой_Папки != null)
						{
							TreeNode_Корневой_Папки.Отобразить(Корневая_Папка);
						}
						else
						{
							TreeNode_Корневой_Папки =
							new TreeNode_Папка(Корневая_Папка.Id);




							TreeNode_Корневой_Папки.Отобразить(Корневая_Папка);




							Корневые_TreeNode.Add(TreeNode_Корневой_Папки);
						}
					}




					ResumeLayout();
				}
			}
		}
	}
}
