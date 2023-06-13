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
				/// Добавляет в TreeNode_Папка новую Вложенную Папку
				/// </summary>
				private
				void
				Добавить_Вложенную_Папку()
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
					Вложенная_Папка =
					Папка.Добавить_Вложенную_Папку();




					var
					TreeNode_Вложенной_Папки =
					Добавить_TreeNode_Вложенной_Папки(Вложенная_Папка.Id);




					TreeNode_Вложенной_Папки.Отобразить(Вложенная_Папка);




					TreeView.SelectedNode = TreeNode_Вложенной_Папки;
				}
			}
		}
	}
}
