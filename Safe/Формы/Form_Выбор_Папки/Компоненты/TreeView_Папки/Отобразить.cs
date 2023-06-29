using System;




namespace Сейф.Формы
{
	public
	partial
	class
	Form_Выбор_Папки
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
			TreeView_Папки
			{
				public
				void
				Отобразить(Сущности.Данные Фильтрованные_Данные)
				{
					if (Фильтрованные_Данные == null)
					{
						throw
						new
						ArgumentNullException($"Фильтрованные_Данные == null");
					}




					SuspendLayout();




					// Удаляем исчезнувшие элементы и обновляем оставшиеся




					int
					Индекс_Корневого_TreeNode = 0;

					while (true)
					{
						// Дошли до конца

						if (Индекс_Корневого_TreeNode >= TreeNode_Корень.Nodes.Count)
						{
							break;
						}




						var
						Корневой_TreeNode =
						TreeNode_Корень.Nodes[Индекс_Корневого_TreeNode];




						if (Корневой_TreeNode is TreeNode_Папка)
						{
							var
							TreeNode_Корневой_Папки =
							Корневой_TreeNode as TreeNode_Папка;




							var
							Корневая_Папка =
							Фильтрованные_Данные.Найти_Корневую_Папку(TreeNode_Корневой_Папки.Id_Папки);




							if (Корневая_Папка == null)
							{
								TreeNode_Корень.Nodes.RemoveAt(Индекс_Корневого_TreeNode);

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




					foreach (var Корневая_Папка in Фильтрованные_Данные.Корневые_Папки)
					{
						var
						TreeNode_Корневой_Папки =
						Найти_TreeNode_Корневой_Папки(Корневая_Папка.Id);




						if (TreeNode_Корневой_Папки == null)
						{
							TreeNode_Корневой_Папки =
							new TreeNode_Папка(Корневая_Папка.Id);




							TreeNode_Корневой_Папки.Отобразить(Корневая_Папка);




							TreeNode_Корень.Nodes.Add(TreeNode_Корневой_Папки);
						}
					}




					ResumeLayout();
				}
			}
		}
	}
}
