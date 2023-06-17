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
				public
				void
				Отобразить(Сущности.Папка Папка)
				{
					if (Папка == null)
					{
						throw
						new
						ArgumentNullException($"Папка == null");
					}




					Text = Папка.Имя;

					Установить_Контекстное_Меню(Папка);




					// Удаляем исчезнувшие элементы и обновляем оставшиеся




					int
					Индекс_Вложенного_TreeNode = 0;

					while (true)
					{
						// Дошли до конца

						if (Индекс_Вложенного_TreeNode >= Вложенные_TreeNode.Count)
						{
							break;
						}




						var
						Вложенный_TreeNode =
						Вложенные_TreeNode[Индекс_Вложенного_TreeNode];




						if (Вложенный_TreeNode is TreeNode_Папка)
						{
							var
							TreeNode_Вложенной_Папки =
							Вложенный_TreeNode as TreeNode_Папка;




							var
							Вложенная_Папка =
							Папка.Найти_Вложенную_Папку(TreeNode_Вложенной_Папки.Id_Папки);




							if (Вложенная_Папка == null)
							{
								Вложенные_TreeNode.RemoveAt(Индекс_Вложенного_TreeNode);

								continue;
							}




							TreeNode_Вложенной_Папки.Отобразить(Вложенная_Папка);
						}
						else if (Вложенный_TreeNode is TreeNode_Запись)
						{
							var
							TreeNode_Вложенной_Записи =
							Вложенный_TreeNode as TreeNode_Запись;




							var
							Вложенная_Запись =
							Папка.Найти_Вложенную_Запись(TreeNode_Вложенной_Записи.Id_Записи);




							if (Вложенная_Запись == null)
							{
								Вложенные_TreeNode.RemoveAt(Индекс_Вложенного_TreeNode);

								continue;
							}




							TreeNode_Вложенной_Записи.Отобразить(Вложенная_Запись);
						}
						else
						{
							throw
							new
							Exception($"Вложенный_TreeNode может быть объектом класса TreeNode_Папка или TreeNode_Запись, ничем иным. Тип узла = {Вложенный_TreeNode.GetType().FullName}.");
						}




						Индекс_Вложенного_TreeNode++;
					}




					// Добавляем новые элементы




					foreach (var Вложенная_Папка in Папка.Вложенные_Папки)
					{
						var
						TreeNode_Вложенной_Папки =
						Найти_TreeNode_Вложенной_Папки(Вложенная_Папка.Id);




						if (TreeNode_Вложенной_Папки != null)
						{
							TreeNode_Вложенной_Папки.Отобразить(Вложенная_Папка);
						}
						else
						{
							TreeNode_Вложенной_Папки =
							new TreeNode_Папка(Вложенная_Папка.Id);




							TreeNode_Вложенной_Папки.Отобразить(Вложенная_Папка);




							Вложенные_TreeNode.Add(TreeNode_Вложенной_Папки);
						}
					}




					foreach (var Вложенная_Запись in Папка.Вложенные_Записи)
					{
						var
						TreeNode_Вложенной_Записи =
						Найти_TreeNode_Вложенной_Записи(Вложенная_Запись.Id);




						if (TreeNode_Вложенной_Записи != null)
						{
							TreeNode_Вложенной_Записи.Отобразить(Вложенная_Запись);
						}
						else
						{
							TreeNode_Вложенной_Записи =
							new TreeNode_Запись(Вложенная_Запись.Id);




							TreeNode_Вложенной_Записи.Отобразить(Вложенная_Запись);




							Вложенные_TreeNode.Add(TreeNode_Вложенной_Записи);
						}
					}
				}
			}
		}
	}
}
