using System;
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
				partial
				class
				TabControl_Главный
				{
					public
					partial
					class
					TabPage_Строковые_Секреты
					{
						private
						partial
						class
						Panel_Строковый_Секрет
						{
							private
							void
							TextBox_Имя_TextChanged(object sender, EventArgs e)
							{
								var
								Строковый_Секрет =
								Секреты.Данные.Изменяемые.Найти_Строковый_Секрет(Id_Строкового_Секрета);




								if (Строковый_Секрет == null)
								{
									throw
									new
									Exception($"Строковый_Секрет == null - так быть не должно. Id_Строкового_Секрета = {Id_Строкового_Секрета}.");
								}




								Строковый_Секрет.Имя = Типы.Строка.Полная_Копия(TextBox_Имя.Text);




								var
								TreeView_Строковые_Секреты =
								TabPage_Строковые_Секреты.TreeView_Строковые_Секреты.Найти();




								if (TreeView_Строковые_Секреты == null)
								{
									return;
								}




								TreeView_Строковые_Секреты.Отобразить();
							}




							private
							void
							TextBox_Значение_TextChanged(object sender, EventArgs e)
							{
								var
								Строковый_Секрет =
								Секреты.Данные.Изменяемые.Найти_Строковый_Секрет(Id_Строкового_Секрета);




								if (Строковый_Секрет == null)
								{
									throw
									new
									Exception($"Строковый_Секрет == null - так быть не должно. Id_Строкового_Секрета = {Id_Строкового_Секрета}.");
								}




								Строковый_Секрет.Значение = Типы.Строка.Полная_Копия(TextBox_Значение.Text);
							}




							private
							void
							TextBox_Комментарий_TextChanged(object sender, EventArgs e)
							{
								var
								Строковый_Секрет =
								Секреты.Данные.Изменяемые.Найти_Строковый_Секрет(Id_Строкового_Секрета);




								if (Строковый_Секрет == null)
								{
									throw
									new
									Exception($"Строковый_Секрет == null - так быть не должно. Id_Строкового_Секрета = {Id_Строкового_Секрета}.");
								}




								Строковый_Секрет.Комментарий = Типы.Строка.Полная_Копия(TextBox_Комментарий.Text);
							}
						}
					}
				}
			}
		}
	}
}
