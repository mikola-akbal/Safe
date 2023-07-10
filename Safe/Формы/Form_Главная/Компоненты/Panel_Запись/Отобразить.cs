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
			Panel_Запись
			{
				public
				void
				Отобразить()
				{
					var
					Запись =
					Safe.Данные.Изменяемые.Найти_Запись(Id_Записи);




					if (Запись == null)
					{
						throw
						new
						Exception($"Запись == null - так быть не должно. Id_Записи = {Id_Записи}.");
					}




					bool
					Запись_Соответствует_Фильтру =
					Запись.Соответствует_Фильтру(Form_Главная.Фильтр);




					if (Запись_Соответствует_Фильтру == false)
					{
						// Panel_Запись ещё не добавлена в форму
						// Этот вызов Отобразить() производится конструктором

						if (Parent == null)
						{
							return;
						}




						if ((Parent is SplitterPanel) == false)
						{
							throw
							new
							Exception($"Родителем Panel_Запись должна быть SplitterPanel. Тип = {Parent.GetType().FullName}.");
						}




						var
						SplitterPanel =
						Parent as SplitterPanel;




						SplitterPanel.SuspendLayout();

						SplitterPanel.Controls.Clear();

						SplitterPanel.ResumeLayout();




						return;
					}




					SuspendLayout();

					TextBox_Имя.Text = Запись.Имя.Полная_Копия();

					TextBox_Комментарий.Text = Запись.Комментарий.Полная_Копия();

					ResumeLayout();
				}
			}
		}
	}
}
