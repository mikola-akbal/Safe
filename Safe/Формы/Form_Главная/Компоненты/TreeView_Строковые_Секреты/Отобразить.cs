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
			TreeView_Строковые_Секреты
			{
				public
				void
				Отобразить()
				{
					var
					Запись =
					Сейф.Данные.Изменяемые.Найти_Запись(Id_Записи);




					if (Запись == null)
					{
						throw
						new
						Exception($"Запись == null - так быть не должно. Id_Записи = {Id_Записи}.");
					}




					var
					Фильтрованная_Запись =
					Запись.Фильтр(Form_Главная.Фильтр);




					if (Фильтрованная_Запись == null)
					{
						Nodes.Clear();

						return;
					}




					// Удаляем исчезнувшие элементы и обновляем оставшиеся




					int
					Индекс_TreeNode = 0;

					while (true)
					{
						// Дошли до конца

						if (Индекс_TreeNode >= Nodes.Count)
						{
							break;
						}




						var
						TreeNode =
						Nodes[Индекс_TreeNode];




						if (TreeNode is TreeNode_Строковый_Секрет)
						{
							var
							TreeNode_Строкового_Секрета =
							TreeNode as TreeNode_Строковый_Секрет;




							var
							Строковый_Секрет =
							Фильтрованная_Запись.Найти_Строковый_Секрет(TreeNode_Строкового_Секрета.Id_Строкового_Секрета);




							if (Строковый_Секрет == null)
							{
								Nodes.RemoveAt(Индекс_TreeNode);

								continue;
							}




							TreeNode_Строкового_Секрета.Отобразить();
						}
						else
						{
							throw
							new
							Exception($"TreeNode может быть объектом класса TreeNode_Строковый_Секрет, ничем иным. Тип узла = {TreeNode.GetType().FullName}.");
						}




						Индекс_TreeNode++;
					}




					// Добавляем новые элементы




					foreach (var Строковый_Секрет in Фильтрованная_Запись.Строковые_Секреты)
					{
						var
						TreeNode_Строкового_Секрета =
						Найти_TreeNode_Строкового_Секрета(Строковый_Секрет.Id);




						if (TreeNode_Строкового_Секрета == null)
						{
							TreeNode_Строкового_Секрета =
							new TreeNode_Строковый_Секрет(Строковый_Секрет.Id);




							Nodes.Add(TreeNode_Строкового_Секрета);
						}
					}




					// Если выбранного TreeNode нет, выбираем TreeNode с именем как у последнего выбранного

					if (SelectedNode == null)
					{
						foreach (var TreeNode in Nodes)
						{
							if (TreeNode is TreeNode_Строковый_Секрет)
							{
								var
								TreeNode_Строкового_Секрета =
								TreeNode as TreeNode_Строковый_Секрет;




								int
								Результат_Сравнения =
								string.Compare
								(
									strA:			TreeNode_Строкового_Секрета.Text,
									strB:			Имя_Последнего_Выбранного_Строкового_Секрета,
									ignoreCase:		true
								);




								if (Результат_Сравнения == 0)
								{
									SelectedNode = TreeNode_Строкового_Секрета;

									break;
								}
							}
							else
							{
								throw
								new
								Exception($"TreeNode может быть объектом класса TreeNode_Строковый_Секрет, ничем иным. Тип узла = {TreeNode.GetType().FullName}.");
							}
						}
					}
				}
			}
		}
	}
}
