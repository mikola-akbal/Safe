using System;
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
		/// <param name="Текст">Текст сообщения</param>
		/// <param name="Заголовок">Заголовок сообщения</param>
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
			if (Текст == null)
			{
				Текст =
				String.Empty;
			}

			if (Заголовок == null)
			{
				Заголовок =
				String.Empty;
			}

			if
			(
				Кнопки != MessageBoxButtons.OK &&
				Кнопки != MessageBoxButtons.OKCancel &&
				Кнопки != MessageBoxButtons.YesNoCancel &&
				Кнопки != MessageBoxButtons.YesNo
			)
			{
				throw
				new
				ArgumentException($"Значение указанного параметра Кнопки не реализовано. Кнопки = {Кнопки}.");
			}




			var
			Form_Сообщение =
			new Form_Сообщение();




			Form_Сообщение.SuspendLayout();




			Form_Сообщение.Text = Заголовок;




			Form_Сообщение.Label_Текст.Text = Текст;




			Form_Сообщение.PictureBox_Первый.Image = Properties.Resources.Загрузить_С_Диска_16;




			Form_Сообщение.ResumeLayout();




			var
			Ответ =
			Form_Сообщение.ShowDialog();




			return
			Ответ;
		}
	}
}
