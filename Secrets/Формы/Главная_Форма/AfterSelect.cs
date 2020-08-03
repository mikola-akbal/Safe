using System;
using System.Windows.Forms;

namespace Секреты
{
	public partial class Главная_Форма
	{
		private void Поле_Данных_AfterSelect(object sender, TreeViewEventArgs e)
		{
			var Выбранный_Узел = e.Node;

			if (Выбранный_Узел.Tag is Группа)
			{
				Группа_Полей.Enabled = false;

				Вывести_Поля(null);

				Подсветка_Полей();
			}
			else if (Выбранный_Узел.Tag is Запись)
			{
				Группа_Полей.Enabled = true;

				var Запись = Выбранный_Узел.Tag as Запись;

				Поле_Пароля.PasswordChar = Символ_Пароля;
				Поле_Длины_Пароля.Enabled = false;

				Вывести_Поля(Запись);

				Подсветка_Полей();
			}
			else
			{
				throw new Exception("Выбранный_Узел.Tag может быть только Группой или Записью");
			}
		}
	}
}
