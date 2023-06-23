using System;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Генерирование_Пароля
	{
		public
		Form_Генерирование_Пароля(Guid Id_Строкового_Секрета)
		{
			this.Id_Строкового_Секрета = Id_Строкового_Секрета;




			InitializeComponent();

			Icon = Properties.Resources.Иконка_Приложения;




			Отобразить();
		}
	}
}
