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
			TreeView_Файловые_Секреты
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
					Запись_С_Фильтрованными_Файловыми_Секретами =
					Запись.Фильтр_Файловых_Секретов(Form_Главная.Фильтр);




					if (Запись_С_Фильтрованными_Файловыми_Секретами == null)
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




						if (TreeNode is TreeNode_Файловый_Секрет)
						{
							var
							TreeNode_Файлового_Секрета =
							TreeNode as TreeNode_Файловый_Секрет;




							var
							Файловый_Секрет =
							Запись_С_Фильтрованными_Файловыми_Секретами.Найти_Файловый_Секрет(TreeNode_Файлового_Секрета.Id_Файлового_Секрета);




							if (Файловый_Секрет == null)
							{
								Nodes.RemoveAt(Индекс_TreeNode);

								continue;
							}




							TreeNode_Файлового_Секрета.Отобразить();
						}
						else
						{
							throw
							new
							Exception($"TreeNode может быть объектом класса TreeNode_Файловый_Секрет, ничем иным. Тип = {TreeNode.GetType().FullName}.");
						}




						Индекс_TreeNode++;
					}




					// Добавляем новые элементы




					foreach (var Файловый_Секрет in Запись_С_Фильтрованными_Файловыми_Секретами.Файловые_Секреты)
					{
						var
						TreeNode_Файлового_Секрета =
						Найти_TreeNode_Файлового_Секрета(Файловый_Секрет.Id);




						if (TreeNode_Файлового_Секрета == null)
						{
							TreeNode_Файлового_Секрета =
							new TreeNode_Файловый_Секрет(Файловый_Секрет.Id);




							Nodes.Add(TreeNode_Файлового_Секрета);
						}
					}




					Выбрать_TreeNode_Если_Имя_Равно(Имя_Последнего_Явно_Выбранного_Файлового_Секрета);




					ResumeLayout();
				}
			}
		}
	}
}
