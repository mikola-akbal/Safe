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




			var
			Form_Сообщение =
			new Form_Сообщение();




			Form_Сообщение.SuspendLayout();




			Form_Сообщение.TextBox_Текст.Text = Текст;




			Form_Сообщение.Text = Заголовок;




			switch (Кнопки)
			{
				case Кнопки.OK:
					{
						Form_Сообщение.Button_OK.Visible = true;

						break;
					}

				case Кнопки.OK_Отмена:
					{
						Form_Сообщение.Button_OK.Visible = true;

						Form_Сообщение.Button_Отмена.Visible = true;

						break;
					}

				case Кнопки.Да_Нет_Отмена:
					{
						Form_Сообщение.Button_Да.Visible = true;

						Form_Сообщение.Button_Нет.Visible = true;

						Form_Сообщение.Button_Отмена.Visible = true;

						break;
					}

				default:
					{
						throw
						new
						ArgumentException($"Неизвестное значение параметра Кнопки. Кнопки = {Кнопки}.");
					}
			}




			if (Первая_Иконка != null)
			{
				Form_Сообщение.PictureBox_Первый.Visible = true;

				Form_Сообщение.PictureBox_Первый.Image = Первая_Иконка;
			}




			if (Вторая_Иконка != null)
			{
				Form_Сообщение.PictureBox_Второй.Visible = true;

				Form_Сообщение.PictureBox_Второй.Image = Вторая_Иконка;
			}




			Form_Сообщение.Установить_Положения_И_Размеры();




			Form_Сообщение.ResumeLayout();




			var
			Ответ =
			Form_Сообщение.ShowDialog();




			return
			Ответ;
		}
	}
}
