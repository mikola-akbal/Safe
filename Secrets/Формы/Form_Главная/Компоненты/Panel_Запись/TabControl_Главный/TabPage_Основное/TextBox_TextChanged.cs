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
					TabPage_Основное
					{
						private
						void
						TextBox_Имя_TextChanged(object sender, EventArgs e)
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




							Запись.Имя = Типы.Строка.Полная_Копия(TextBox_Имя.Text);




							var
							TreeNode_Записи =
							Form_Главная.Единственный_Экземпляр.TreeView_Папки_И_Записи.Найти_TreeNode_Записи(Id_Записи);




							// Может быть не найден из-за фильтра

							if (TreeNode_Записи == null)
							{
								return;
							}




							TreeNode_Записи.Text = TextBox_Имя.Text;
						}




						private
						void
						TextBox_Комментарий_TextChanged(object sender, EventArgs e)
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




							Запись.Комментарий = Типы.Строка.Полная_Копия(TextBox_Комментарий.Text);
						}
					}
				}
			}
		}
	}
}
