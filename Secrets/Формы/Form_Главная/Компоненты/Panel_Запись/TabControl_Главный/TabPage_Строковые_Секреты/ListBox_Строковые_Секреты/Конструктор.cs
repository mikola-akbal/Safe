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
					private
					partial
					class
					TabPage_Строковые_Секреты
					{
						private
						partial
						class
						ListBox_Строковые_Секреты
						{
							public
							ListBox_Строковые_Секреты(Guid Id_Записи)
							{
								this.Id_Записи = Id_Записи;




								SuspendLayout();




								Отобразить();




								Name = "ListBox_Строковые_Секреты";

								DisplayMember = "Имя";

								Dock = DockStyle.Fill;

								SelectedIndexChanged += new EventHandler(ListBox_SelectedIndexChanged);

								TabIndex = 0;




								ResumeLayout(false);
							}
						}
					}
				}
			}
		}
	}
}
