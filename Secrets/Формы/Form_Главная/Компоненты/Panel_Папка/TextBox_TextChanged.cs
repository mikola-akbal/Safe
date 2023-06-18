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
			Panel_Папка
			{
				private
				void
				TextBox_Имя_TextChanged(object sender, EventArgs e)
				{
					var
					Папка =
					Секреты.Данные.Изменяемые.Найти_Папку(Id_Папки);




					if (Папка == null)
					{
						throw
						new
						Exception($"Папка == null - так быть не должно");
					}




					Папка.Имя = Типы.Строка.Полная_Копия(TextBox_Имя.Text);




					var
					TreeNode_Папки =
					Form_Главная.Единственный_Экземпляр.TreeView_Папки_И_Записи.Найти_TreeNode_Папки(Id_Папки);




					// Может быть не найден из-за фильтра

					if (TreeNode_Папки == null)
					{
						return;
					}




					TreeNode_Папки.Text = TextBox_Имя.Text;
				}




				private
				void
				TextBox_Комментарий_TextChanged(object sender, EventArgs e)
				{
					var
					Папка =
					Секреты.Данные.Изменяемые.Найти_Папку(Id_Папки);




					if (Папка == null)
					{
						throw
						new
						Exception($"Папка == null - так быть не должно");
					}




					Папка.Комментарий = Типы.Строка.Полная_Копия(TextBox_Комментарий.Text);
				}
			}
		}
	}
}
