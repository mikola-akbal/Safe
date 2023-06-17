using System;
using System.Drawing;
using System.Windows.Forms;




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
				void
				TextBox_Запись_Имя_TextChanged(object sender, EventArgs e)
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




					Запись.Имя = TextBox_Запись_Имя.Text;




					var
					TreeNode_Записи =
					Form_Главная.TreeView_Папки_И_Записи.Найти_TreeNode_Записи(Id_Записи);




					// Может быть не найден из-за фильтра

					if (TreeNode_Записи == null)
					{
						return;
					}




					TreeNode_Записи.Text = Запись.Имя;

					Form_Главная.TreeView_Папки_И_Записи.Sort();
				}




				private
				void
				TextBox_Запись_Комментарий_TextChanged(object sender, EventArgs e)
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




					Запись.Комментарий = TextBox_Запись_Комментарий.Text;
				}
			}
		}
	}
}
