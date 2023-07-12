using System;




namespace Safe.Формы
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
					Safe.Данные.Изменяемые.Найти_Запись(Id_Записи);




					if (Запись == null)
					{
						throw
						new
						Exception($"Запись == null - так быть не должно. Id_Записи = {Id_Записи}.");
					}




					var
					Запись_С_Фильтрованными_Строковыми_Секретами =
					Запись.Фильтр_Строковых_Секретов(Form_Главная.Фильтр);




					if (Запись_С_Фильтрованными_Строковыми_Секретами == null)
					{
						SuspendLayout();

						Nodes.Clear();

						ResumeLayout();




						return;
					}




					SuspendLayout();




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
							Запись_С_Фильтрованными_Строковыми_Секретами.Найти_Строковый_Секрет(TreeNode_Строкового_Секрета.Id_Строкового_Секрета);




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
							Exception($"TreeNode может быть объектом класса TreeNode_Строковый_Секрет, ничем иным. Тип = {TreeNode.GetType().FullName}.");
						}




						Индекс_TreeNode++;
					}




					// Добавляем новые элементы




					foreach (var Строковый_Секрет in Запись_С_Фильтрованными_Строковыми_Секретами.Строковые_Секреты)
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




					Выбрать_TreeNode_Если_Имя_Равно(Имя_Последнего_Явно_Выбранного_Строкового_Секрета);




					ResumeLayout();
				}
			}
		}
	}
}
