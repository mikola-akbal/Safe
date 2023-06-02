using System;
using System.Windows.Forms;




namespace Секреты
{
	public
	partial
	class
	Главная_Форма
	{
		private
		void
		Удалить_Папку(Папка Папка)
		{
			var Ответ = MessageBox.Show($"Удалить папку \"{Папка.Имя}\"?", "Вопрос", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

			if (Ответ != DialogResult.OK)
			{
				return;
			}

			Удалить_Папку_Из_Данных(Папка);

			Удалить_Папку_Из_Формы(Папка);
		}




		private
		void
		Удалить_Папку_Из_Данных(Папка Папка)
		{
			for (int Индекс_Папки = 0; Индекс_Папки < Изменяемые_Данные.Папки.Count; Индекс_Папки++)
			{
				var Текущая_Папка = Изменяемые_Данные.Папки[Индекс_Папки];

				if (Текущая_Папка == Папка)
				{
					Изменяемые_Данные.Папки.RemoveAt(Индекс_Папки);

					return;
				}
			}

			throw new Exception($"В Данных не найдена Папка, Id = {Папка.Id}, Имя = {Папка.Имя}");
		}




		private
		void
		Удалить_Папку_Из_Формы(Папка Папка)
		{
			var Узел_Папки = this.Узел_Папки(Папка);

			Узел_Папки.Remove();
		}
	}
}
