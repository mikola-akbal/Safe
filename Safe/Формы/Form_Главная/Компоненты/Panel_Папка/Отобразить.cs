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
			Panel_Папка
			{
				public
				void
				Отобразить()
				{
					var
					Папка =
					Safe.Данные.Изменяемые.Найти_Папку(Id_Папки);




					if (Папка == null)
					{
						throw
						new
						Exception($"Папка == null - так быть не должно. Id_Папки = {Id_Папки}.");
					}




					bool
					Папка_Соответствует_Фильтру =
					Папка.Соответствует_Фильтру(Form_Главная.Фильтр);




					if (Папка_Соответствует_Фильтру == false)
					{
						// Panel_Папка ещё не добавлена в форму
						// Этот вызов Отобразить() производится конструктором

						if (Parent == null)
						{
							return;
						}




						if ((Parent is SplitterPanel) == false)
						{
							throw
							new
							Exception($"Родителем Panel_Папка должна быть SplitterPanel. Тип = {Parent.GetType().FullName}.");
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

					TextBox_Имя.Text = Папка.Имя.Полная_Копия();

					TextBox_Комментарий.Text = Папка.Комментарий.Полная_Копия();

					ResumeLayout();
				}
			}
		}
	}
}
