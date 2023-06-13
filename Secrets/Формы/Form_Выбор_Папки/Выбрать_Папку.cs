using System;
using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Выбор_Папки
	{
		/// <summary>
		/// Отображает модальное окно выбора папки.
		/// Возвращает Id выбранной Папки.
		/// Возвращает Guid.Empty, если выбран корень.
		/// Возвращает null, если выбор отменён.
		/// </summary>
		public
		static
		Guid?
		Выбрать_Папку(Сущности.Данные Данные)
		{
			if (Данные == null)
			{
				throw
				new
				ArgumentNullException($"Данные == null");
			}




			var
			Form_Выбор_Папки =
			new Form_Выбор_Папки();




			Form_Выбор_Папки.Данные = Данные;




			var
			Результат =
			Form_Выбор_Папки.ShowDialog();




			if (Результат != DialogResult.OK)
			{
				return
				null;
			}




			return
			null; // Доделать
		}
	}
}
