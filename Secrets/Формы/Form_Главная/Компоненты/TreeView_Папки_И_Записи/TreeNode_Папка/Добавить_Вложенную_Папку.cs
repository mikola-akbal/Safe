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
					/// Добавляет новую Вложенную Папку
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
						new Папка();




						Вложенная_Папка.Id =
						Секреты.Данные.Изменяемые.Новый_Id();

						Вложенная_Папка.Имя = "Новая вложенная папка";




						Папка.Вложенные_Папки.Add(Вложенная_Папка);




						var
						TreeNode_Вложенной_Папки =
						new TreeNode_Папка(Вложенная_Папка.Id);




						TreeNode_Вложенной_Папки.Отобразить(Вложенная_Папка);




						TreeView_Папки_И_Записи.SuspendLayout();




						Вложенные_TreeNode.Add(TreeNode_Вложенной_Папки);

						TreeView.SelectedNode = TreeNode_Вложенной_Папки;




						TreeView_Папки_И_Записи.ResumeLayout();
					}
				}
			}
		}
	}
}
