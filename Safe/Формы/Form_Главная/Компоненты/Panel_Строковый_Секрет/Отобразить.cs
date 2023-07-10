using System;
using System.Windows.Forms;




namespace Safe.Формы
{
	public
	partial
	class
	Form_Главная
	{
		public
		static
		partial
		class
		Компоненты
		{
			public
			partial
			class
			Panel_Строковый_Секрет
			{
				public
				void
				Отобразить()
				{
					var
					Строковый_Секрет =
					Safe.Данные.Изменяемые.Найти_Строковый_Секрет(Id_Строкового_Секрета);




					if (Строковый_Секрет == null)
					{
						throw
						new
						Exception($"Строковый_Секрет == null - так быть не должно. Id_Строкового_Секрета = {Id_Строкового_Секрета}.");
					}




					bool
					Строковый_Секрет_Соответствует_Фильтру =
					Строковый_Секрет.Соответствует_Фильтру(Form_Главная.Фильтр);




					if (Строковый_Секрет_Соответствует_Фильтру == false)
					{
						// Panel_Строковый_Секрет ещё не добавлена в форму
						// Этот вызов Отобразить() производится конструктором

						if (Parent == null)
						{
							return;
						}




						if ((Parent is SplitterPanel) == false)
						{
							throw
							new
							Exception($"Родителем Panel_Строковый_Секрет должна быть SplitterPanel. Тип = {Parent.GetType().FullName}.");
						}




						var
						SplitterPanel =
						Parent as SplitterPanel;




						SplitterPanel.SuspendLayout();

						SplitterPanel.Controls.Clear();

						SplitterPanel.ResumeLayout();




						return;
					}




					Отображение = true;




					SuspendLayout();




					TextBox_Имя.Text = Строковый_Секрет.Имя.Полная_Копия();

					TextBox_Значение.Text = Строковый_Секрет.Значение.Полная_Копия();

					TextBox_Комментарий.Text = Строковый_Секрет.Комментарий.Полная_Копия();




					if (Строковый_Секрет.Генерирование_Пароля != null)
					{
						Button_Генерирование_Пароля.Image = Properties.Resources.Зелёные_Нули_И_Единицы_16;




						var
						Контекстное_Меню =
						new ContextMenuStrip();




						var
						Пункт_Меню_Удалить_Генерирование_Пароля =
						new ToolStripMenuItem();

						Пункт_Меню_Удалить_Генерирование_Пароля.Text = $"Удалить генерирование пароля";

						Пункт_Меню_Удалить_Генерирование_Пароля.Image = Properties.Resources.Удалить_16;

						Пункт_Меню_Удалить_Генерирование_Пароля.Click += delegate (object sender, EventArgs e) { Удалить_Генерирование_Пароля(); };

						Контекстное_Меню.Items.Add(Пункт_Меню_Удалить_Генерирование_Пароля);




						Button_Генерирование_Пароля.ContextMenuStrip =
						Контекстное_Меню;
					}
					else
					{
						Button_Генерирование_Пароля.Image = Properties.Resources.Серые_Нули_И_Единицы_16;

						Button_Генерирование_Пароля.ContextMenuStrip = null;
					}




					ResumeLayout();




					Отображение = false;
				}




				/// <summary>
				/// Флаг, показывающий, что изменения производятся функцией Отобразить()
				/// </summary>
				private
				bool
				Отображение = false;
			}
		}
	}
}
