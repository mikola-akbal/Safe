using Утилиты;

namespace
Safe.Формы
{
	public
	partial
	class
	Form_Выбрать_Язык
	{
		private
		void
		Button_Сохранить_Click(object sender, EventArgs e)
		{
			string
			Язык =
			(string)
			ComboBox_Языки.SelectedItem;




			if (Язык == Перевод.Язык.Русский.ToString())
			{
				Перевод.Выбранный_Язык = Перевод.Язык.Русский;

				Перевод.Сохранить_Язык_В_Настройки();
			}
			else if (Язык == Перевод.Язык.Português.ToString())
			{
				Перевод.Выбранный_Язык = Перевод.Язык.Português;

				Перевод.Сохранить_Язык_В_Настройки();
			}
			else if (Язык == Перевод.Язык.Українська.ToString())
			{
				Перевод.Выбранный_Язык = Перевод.Язык.Українська;

				Перевод.Сохранить_Язык_В_Настройки();
			}
			else if (Язык == Перевод.Язык.English.ToString())
			{
				Перевод.Выбранный_Язык = Перевод.Язык.English;

				Перевод.Сохранить_Язык_В_Настройки();
			}
			else
			{
				throw
				new
				Exception("Unsupported language");
			}




			Close();




			foreach(var Form in Application.OpenForms)
			{
				if (Form is Form_Открыть)
				{
					var
					Form_Открыть =
					Form as Form_Открыть;




					Form_Открыть.Перевести();
				}
				else if (Form is Form_Главная)
				{
					var
					Form_Главная =
					Form as Form_Главная;




					Form_Главная.Перевести();
				}
			}
		}




		private
		void
		Button_Отмена_Click(object sender, EventArgs e)
		{
			Close();
		}
	}
}
