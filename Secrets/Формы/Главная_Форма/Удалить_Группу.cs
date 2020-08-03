using System;
using System.Windows.Forms;

namespace Секреты
{
	public partial class Главная_Форма
	{
		private void Удалить_Группу(Группа Группа)
		{
			var Ответ = MessageBox.Show($"Удалить группу \"{Группа.Имя}\"?", "Вопрос", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

			if (Ответ != DialogResult.OK)
			{
				return;
			}

			Удалить_Группу_Из_Данных(Группа);

			Удалить_Группу_Из_Формы(Группа);
		}

		private void Удалить_Группу_Из_Данных(Группа Группа)
		{
			for (int Индекс_Группы = 0; Индекс_Группы < Данные.Группы.Count; Индекс_Группы++)
			{
				var Текущая_Группа = Данные.Группы[Индекс_Группы];

				if (Текущая_Группа == Группа)
				{
					Данные.Группы.RemoveAt(Индекс_Группы);

					return;
				}
			}

			throw new Exception($"В Данных не найдена Группа, Id = {Группа.Id}, Имя = {Группа.Имя}");
		}

		private void Удалить_Группу_Из_Формы(Группа Группа)
		{
			var Узел_Группы = this.Узел_Группы(Группа);

			Узел_Группы.Remove();
		}
	}
}
