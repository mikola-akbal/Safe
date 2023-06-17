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




					Папка.Имя = TextBox_Имя.Text;




					var
					TreeNode_Папки =
					Form_Главная.TreeView_Папки_И_Записи.Найти_TreeNode_Папки(Id_Папки);




					// Может быть не найден из-за фильтра

					if (TreeNode_Папки == null)
					{
						return;
					}




					TreeNode_Папки.Text = Папка.Имя;

					Form_Главная.TreeView_Папки_И_Записи.Sort();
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




					Папка.Комментарий = TextBox_Комментарий.Text;
				}
			}
		}
	}
}
