namespace
Safe.Формы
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
			TreeView_Папки_И_Записи
			{
				public
				void
				Отобразить()
				{
					var
					Данные_С_Фильтрованными_Корневыми_Папками_И_Записями =
					Safe.Workset.Данные.Изменяемые.Фильтр_Корневых_Папок_И_Записей(Form_Главная.Фильтр);




					SuspendLayout();




					// Удаляем исчезнувшие элементы и обновляем оставшиеся




					int
					Индекс_Корневого_TreeNode = 0;

					while (true)
					{
						// Дошли до конца

						if (Индекс_Корневого_TreeNode >= Nodes.Count)
						{
							break;
						}




						var
						Корневой_TreeNode =
						Nodes[Индекс_Корневого_TreeNode];




						if (Корневой_TreeNode is TreeNode_Папка)
						{
							var
							TreeNode_Корневой_Папки =
							Корневой_TreeNode as TreeNode_Папка;




							var
							Корневая_Папка =
							Данные_С_Фильтрованными_Корневыми_Папками_И_Записями.Найти_Корневую_Папку(TreeNode_Корневой_Папки.Id_Папки);




							if (Корневая_Папка == null)
							{
								Nodes.RemoveAt(Индекс_Корневого_TreeNode);

								continue;
							}




							TreeNode_Корневой_Папки.Отобразить();
						}
						else if (Корневой_TreeNode is TreeNode_Запись)
						{
							var
							TreeNode_Корневой_Записи =
							Корневой_TreeNode as TreeNode_Запись;




							var
							Корневая_Запись =
							Данные_С_Фильтрованными_Корневыми_Папками_И_Записями.Найти_Корневую_Запись(TreeNode_Корневой_Записи.Id_Записи);




							if (Корневая_Запись == null)
							{
								Nodes.RemoveAt(Индекс_Корневого_TreeNode);

								continue;
							}




							TreeNode_Корневой_Записи.Отобразить();
						}
						else
						{
							throw
							new
							Exception($"Корневой_TreeNode может быть объектом класса TreeNode_Папка или TreeNode_Запись, ничем иным. Тип = {Корневой_TreeNode.GetType().FullName}.");
						}




						Индекс_Корневого_TreeNode++;
					}




					// Добавляем новые элементы




					foreach (var Корневая_Папка in Данные_С_Фильтрованными_Корневыми_Папками_И_Записями.Корневые_Папки)
					{
						var
						TreeNode_Корневой_Папки =
						Найти_TreeNode_Корневой_Папки(Корневая_Папка.Id);




						if (TreeNode_Корневой_Папки == null)
						{
							TreeNode_Корневой_Папки =
							new TreeNode_Папка(Корневая_Папка.Id);




							Nodes.Add(TreeNode_Корневой_Папки);
						}
					}




					foreach (var Корневая_Запись in Данные_С_Фильтрованными_Корневыми_Папками_И_Записями.Корневые_Записи)
					{
						var
						TreeNode_Корневой_Записи =
						Найти_TreeNode_Корневой_Записи(Корневая_Запись.Id);




						if (TreeNode_Корневой_Записи == null)
						{
							TreeNode_Корневой_Записи =
							new TreeNode_Запись(Корневая_Запись.Id);




							Nodes.Add(TreeNode_Корневой_Записи);
						}
					}




					Выбрать_TreeNode_Если_Id_Равен(Id_Последнего_Явно_Выбранного_TreeNode);




					ResumeLayout();




					// События потери или изменения выбора в TreeView нет, поэтому здесь

					if (Nodes.Count == 0)
					{
						var
						Form_Главная =
						Формы.Form_Главная.Найти();




						if (Form_Главная != null)
						{
							Form_Главная.SplitContainer_Главный.Panel2.SuspendLayout();

							Form_Главная.SplitContainer_Главный.Panel2.Controls.Clear();

							Form_Главная.SplitContainer_Главный.Panel2.ResumeLayout();
						}
					}
				}
			}
		}
	}
}
