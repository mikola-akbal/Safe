using System.Drawing;
using System.Windows.Forms;




namespace Сейф.Формы
{
	public
	partial
	class
	Form_Сообщение
	{
		/// <summary>
		/// Показывает диалоговое окно с указанным Текстом, Заголовком, Кнопками и Иконками
		/// </summary>
		/// 
		/// <param name="Текст">Текст сообщения, может быть равен null</param>
		/// <param name="Заголовок">Заголовок сообщения, может быть равен null</param>
		/// <param name="Кнопки">Кнопки</param>
		/// <param name="Первая_Иконка">Первая иконка, может быть равна null</param>
		/// <param name="Вторая_Иконка">Вторая иконка, может быть равна null</param>
		/// 
		/// <returns>Ответ пользователя</returns>
		public
		static
		DialogResult
		Показать
		(
			string Текст,
			string Заголовок,
			Кнопки Кнопки,
			Image Первая_Иконка,
			Image Вторая_Иконка
		)
		{
			var
			Form_Сообщение =
			new Form_Сообщение
			(
				Текст:				Текст,
				Заголовок:			Заголовок,
				Кнопки:				Кнопки,
				Первая_Иконка:		Первая_Иконка,
				Вторая_Иконка:		Вторая_Иконка
			);




			var
			Ответ =
			Form_Сообщение.ShowDialog();




			return
			Ответ;
		}
	}
}
