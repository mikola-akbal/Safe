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
							/// <summary>
							/// Находит в TreeView_Строковые_Секреты TreeNode Строкового Секрета и возвращает его.
							/// Возвращает null, если TreeNode Строкового Секрета с таким Id не найден.
							/// TreeView_Строковые_Секреты имеет TreeNode только верхнего уровня.
							/// </summary>
							private
							TreeNode_Строковый_Секрет
							Найти_TreeNode_Строкового_Секрета(Guid Id_Строкового_Секрета)
							{
								foreach (var TreeNode in Nodes)
								{
									if (TreeNode is TreeNode_Строковый_Секрет)
									{
										var
										TreeNode_Строкового_Секрета =
										TreeNode as TreeNode_Строковый_Секрет;




										if (TreeNode_Строкового_Секрета.Id_Строкового_Секрета == Id_Строкового_Секрета)
										{
											return
											TreeNode_Строкового_Секрета;
										}
									}
									else
									{
										throw
										new
										Exception($"TreeNode может быть объектом класса TreeNode_Строковый_Секрет, ничем иным. Тип узла = {TreeNode.GetType().FullName}.");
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
	}
}
