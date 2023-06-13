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
				/// <summary>
				/// Добавляет в TreeNode_Папка новую Вложенную Запись
				/// </summary>
				private
				void
				Добавить_Вложенную_Запись()
				{
					var
					Папка =
					Секреты.Данные.Изменяемые.Найти_Папку(Id_Папки);




					if (Папка == null)
					{
						throw
						new
						Exception($"Папка == null - так быть не должно. Id_Папки = {Id_Папки}.");
					}




					var
					Вложенная_Запись =
					Папка.Добавить_Вложенную_Запись();




					var
					TreeNode_Вложенной_Записи =
					Добавить_TreeNode_Вложенной_Записи(Вложенная_Запись.Id);




					TreeNode_Вложенной_Записи.Отобразить(Вложенная_Запись);




					TreeView.SelectedNode = TreeNode_Вложенной_Записи;
				}
			}
		}
	}
}
