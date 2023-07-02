using System;
using System.Windows.Forms;




namespace Сейф.Формы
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
					Сейф.Данные.Изменяемые.Найти_Запись(Id_Записи);




					if (Запись == null)
					{
						throw
						new
						Exception($"Запись == null - так быть не должно. Id_Записи = {Id_Записи}.");
					}




					var
					Фильтрованная_Запись =
					Запись.Фильтр(Form_Главная.Фильтр);




					if (Фильтрованная_Запись == null)
					{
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




					TextBox_Имя.Text = Запись.Имя.Полная_Копия();

					TextBox_Комментарий.Text = Запись.Комментарий.Полная_Копия();
				}
			}
		}
	}
}
