using System.Windows.Forms;




namespace Секреты
{
	public
	partial
	class
	Главная_Форма
	{
		/// <summary>
		/// Находит Главную Форму, если она есть - вызов главным потоком.
		/// Возвращает null, если Главная Форма не найдена.
		/// </summary>
		public static Главная_Форма Найти_Главную_Форму()
		{
			foreach (var Объект in Application.OpenForms)
			{
				if (Объект is Главная_Форма)
				{
					var Форма = Объект as Главная_Форма;

					return Форма;
				}
			}

			// Главной Формы нет
			return null;
		}
	}
}
