using System;
using System.Windows.Forms;
using Секреты.Сущности;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Генерирование_Пароля
	{
		private
		void
		Button_OK_Click(object sender, EventArgs e)
		{
			if (TextBox_Длина.Text.Length == 0)
			{
				MessageBox.Show
				(
					text:		"Укажите длину пароля",
					caption:	"Ошибка",
					buttons:	MessageBoxButtons.OK,
					icon:		MessageBoxIcon.Error
				);

				return;
			}




			if (CheckBox_Большие_Латинские.Checked		== false &&
				CheckBox_Маленькие_Латинские.Checked	== false &&
				CheckBox_Числа.Checked					== false &&
				CheckBox_Подчёркивание.Checked			== false &&
				CheckBox_Специальные.Checked			== false &&
				CheckBox_Двойная_Кавычка.Checked		== false &&
				CheckBox_Одинарная_Кавычка.Checked		== false &&
				CheckBox_Обратный_Слэш.Checked			== false
				)
			{
				MessageBox.Show
				(
					text: "Укажите непустой алфавит",
					caption: "Ошибка",
					buttons: MessageBoxButtons.OK,
					icon: MessageBoxIcon.Error
				);

				return;
			}




			string
			Пароль =
			Сгенерировать_Пароль();




			var
			Строковый_Секрет =
			Секреты.Данные.Изменяемые.Найти_Строковый_Секрет(Id_Строкового_Секрета);




			if (Строковый_Секрет == null)
			{
				throw
				new
				Exception($"Строковый_Секрет == null - так быть не должно. Id_Строкового_Секрета = {Id_Строкового_Секрета}.");
			}




			Строковый_Секрет.Значение = Типы.Строка.Полная_Копия(Пароль);




			if (Строковый_Секрет.Генерирование_Пароля == null)
			{
				var
				Генерирование_Пароля =
				new Генерирование_Пароля();




				Генерирование_Пароля.Id =
				Секреты.Данные.Изменяемые.Новый_Id();




				Строковый_Секрет.Генерирование_Пароля =
				Генерирование_Пароля;
			}




			Строковый_Секрет.Генерирование_Пароля.Длина =
			int.Parse(TextBox_Длина.Text);




			if (Строковый_Секрет.Генерирование_Пароля.Длина < 0)
			{
				throw
				new
				Exception($"Строковый_Секрет.Генерирование_Пароля.Длина ({Строковый_Секрет.Генерирование_Пароля.Длина}) < 0");
			}




			Строковый_Секрет.Генерирование_Пароля.Большие_Латинские = CheckBox_Большие_Латинские.Checked;

			Строковый_Секрет.Генерирование_Пароля.Маленькие_Латинские = CheckBox_Маленькие_Латинские.Checked;

			Строковый_Секрет.Генерирование_Пароля.Числа = CheckBox_Числа.Checked;




			Строковый_Секрет.Генерирование_Пароля.Подчёркивание = CheckBox_Подчёркивание.Checked;

			Строковый_Секрет.Генерирование_Пароля.Специальные = CheckBox_Специальные.Checked;

			Строковый_Секрет.Генерирование_Пароля.Двойная_Кавычка = CheckBox_Двойная_Кавычка.Checked;

			Строковый_Секрет.Генерирование_Пароля.Одинарная_Кавычка = CheckBox_Одинарная_Кавычка.Checked;

			Строковый_Секрет.Генерирование_Пароля.Обратный_Слэш = CheckBox_Обратный_Слэш.Checked;




			var
			Panel_Строковый_Секрет =
			Секреты.Формы.Form_Главная.Компоненты.Panel_Строковый_Секрет.Найти();




			Panel_Строковый_Секрет.Отобразить();




			DialogResult = DialogResult.OK;
		}




		private
		void
		Button_Отмена_Click(object sender, EventArgs e)
		{
			DialogResult = DialogResult.Cancel;
		}
	}
}
