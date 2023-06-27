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
			TreeView_Папки_И_Записи
			{
				public
				void
				Отобразить()
				{
					var
					Form_Главная =
					Сейф.Формы.Form_Главная.Найти();




					if (Form_Главная == null)
					{
						return;
					}




					string
					Фильтр =
					Form_Главная.TextBox_Фильтр.Text;




					var
					Фильтрованные_Данные =
					Сейф.Данные.Изменяемые.Фильтр(Фильтр);




					Отобразить(Фильтрованные_Данные);
				}




				private
				void
				Отобразить(Сущности.Данные Фильтрованные_Данные)
				{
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
							Фильтрованные_Данные.Найти_Корневую_Папку(TreeNode_Корневой_Папки.Id_Папки);




							if (Корневая_Папка == null)
							{
								Корневые_TreeNode.RemoveAt(Индекс_Корневого_TreeNode);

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
							Фильтрованные_Данные.Найти_Корневую_Запись(TreeNode_Корневой_Записи.Id_Записи);




							if (Корневая_Запись == null)
							{
								Корневые_TreeNode.RemoveAt(Индекс_Корневого_TreeNode);

								continue;
							}




							TreeNode_Корневой_Записи.Отобразить();
						}
						else
						{
							throw
							new
							Exception($"Корневой_TreeNode может быть объектом класса TreeNode_Папка или TreeNode_Запись, ничем иным. Тип узла = {Корневой_TreeNode.GetType().FullName}.");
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




							TreeNode_Корневой_Папки.Отобразить();




							Корневые_TreeNode.Add(TreeNode_Корневой_Папки);
						}
					}




					foreach (var Корневая_Запись in Фильтрованные_Данные.Корневые_Записи)
					{
						var
						TreeNode_Корневой_Записи =
						Найти_TreeNode_Корневой_Записи(Корневая_Запись.Id);




						if (TreeNode_Корневой_Записи == null)
						{
							TreeNode_Корневой_Записи =
							new TreeNode_Запись(Корневая_Запись.Id);




							TreeNode_Корневой_Записи.Отобразить();




							Корневые_TreeNode.Add(TreeNode_Корневой_Записи);
						}
					}




					ResumeLayout();
				}
			}
		}
	}
}
