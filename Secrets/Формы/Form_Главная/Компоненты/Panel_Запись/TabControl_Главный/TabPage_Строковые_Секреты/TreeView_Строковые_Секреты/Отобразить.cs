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
			Panel_Запись
			{
				private
				partial
				class
				TabControl_Главный
				{
					private
					partial
					class
					TabPage_Строковые_Секреты
					{
						private
						partial
						class
						TreeView_Строковые_Секреты
						{
							private
							void
							Отобразить()
							{
								var
								Запись =
								Секреты.Данные.Изменяемые.Найти_Запись(Id_Записи);




								if (Запись == null)
								{
									throw
									new
									Exception($"Запись == null - так быть не должно");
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
										Запись.Найти_Строковый_Секрет(TreeNode_Строкового_Секрета.Id_Строкового_Секрета);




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




								foreach (var Строковый_Секрет in Запись.Строковые_Секреты)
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
							}
						}
					}
				}
			}
		}
	}
}
