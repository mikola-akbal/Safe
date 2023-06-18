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
					TabControl_Главный(Guid Id_Записи)
					{
						this.Id_Записи = Id_Записи;




						TabPage_Основное_ = new TabPage_Основное(Id_Записи);

						TabPage_Строковые_Секреты_ = new TabPage_Строковые_Секреты(Id_Записи);

						TabPage_Файловые_Секреты_ = new TabPage_Файловые_Секреты(Id_Записи);




						SuspendLayout();




						Name = "TabControl_Главный";

						Dock = DockStyle.Fill;

						SelectedIndex = Выбранная_Закладка;

						SelectedIndexChanged += new EventHandler(TabControl_SelectedIndexChanged);

						TabIndex = 0;




						Controls.Add(TabPage_Основное_);

						Controls.Add(TabPage_Строковые_Секреты_);

						Controls.Add(TabPage_Файловые_Секреты_);




						ResumeLayout(false);
					}
				}
			}
		}
	}
}
