using System;
using Секреты.Сущности;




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
			TreeView_Папки_И_Записи
			{
				public
				partial
				class
				TreeNode_Папка
				{
					/// <summary>
					/// Добавляет новую Вложенную Запись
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
						new Запись();




						Вложенная_Запись.Id =
						Секреты.Данные.Изменяемые.Новый_Id();

						Вложенная_Запись.Имя = "Новая вложенная запись";




						Папка.Вложенные_Записи.Add(Вложенная_Запись);




						var
						TreeNode_Вложенной_Записи =
						new TreeNode_Запись(Вложенная_Запись.Id);




						TreeNode_Вложенной_Записи.Отобразить(Вложенная_Запись);




						TreeView_Папки_И_Записи.SuspendLayout();




						Вложенные_TreeNode.Add(TreeNode_Вложенной_Записи);

						TreeView.SelectedNode = TreeNode_Вложенной_Записи;




						TreeView_Папки_И_Записи.ResumeLayout();
					}
				}
			}
		}
	}
}
