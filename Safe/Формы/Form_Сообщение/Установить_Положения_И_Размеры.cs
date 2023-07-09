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
		private
		void
		Установить_Размеры_PictureBox()
		{
			const
			int
			Максимальный_Размер = 100;




			if (PictureBox_Первый != null)
			{
				int
				Ширина =
				PictureBox_Первый.Image.Size.Width;




				if (Ширина > Максимальный_Размер)
				{
					Ширина =
					Максимальный_Размер;
				}




				int
				Высота =
				PictureBox_Первый.Image.Size.Height;




				if (Высота > Максимальный_Размер)
				{
					Высота =
					Максимальный_Размер;
				}




				PictureBox_Первый.Size =
				new Size
				(
					width:		Ширина,
					height:		Высота
				);
			}




			if (PictureBox_Второй != null)
			{
				int
				Ширина =
				PictureBox_Второй.Image.Size.Width;




				if (Ширина > Максимальный_Размер)
				{
					Ширина =
					Максимальный_Размер;
				}




				int
				Высота =
				PictureBox_Второй.Image.Size.Height;




				if (Высота > Максимальный_Размер)
				{
					Высота =
					Максимальный_Размер;
				}




				PictureBox_Второй.Size =
				new Size
				(
					width:		Ширина,
					height:		Высота
				);
			}
		}




		private
		void
		Установить_Положения_PictureBox()
		{
			if (PictureBox_Первый != null)
			{
				PictureBox_Первый.Top = 12;

				PictureBox_Первый.Left = 12;
			}




			if (PictureBox_Второй != null)
			{
				PictureBox_Второй.Top = 12;




				if (PictureBox_Первый != null)
				{
					PictureBox_Второй.Left =
					PictureBox_Первый.Right + 12;
				}
				else
				{
					PictureBox_Второй.Left = 12;
				}
			}
		}




		private
		void
		Установить_Положение_TextBox()
		{
			TextBox_Текст.Top =
			12;




			if (PictureBox_Второй != null)
			{
				TextBox_Текст.Left =
				PictureBox_Второй.Right + 12;
			}
			else if (PictureBox_Первый != null)
			{
				TextBox_Текст.Left =
				PictureBox_Первый.Right + 12;
			}
			else
			{
				TextBox_Текст.Left = 12;
			}
		}




		private
		void
		Установить_Размер_TextBox_На_Основе_Текста()
		{
			var
			Размер_Однострочного_Текста =
			TextRenderer.MeasureText
			(
				text:	TextBox_Текст.Text,
				font:	Font
			);




			const
			int
			Максимальная_Ширина = 500;

			if (Размер_Однострочного_Текста.Width > Максимальная_Ширина)
			{
				TextBox_Текст.Width = Максимальная_Ширина;
			}
			else
			{
				TextBox_Текст.Width = Размер_Однострочного_Текста.Width;
			}




			if (TextBox_Текст.Text.Length > 0)
			{
				var
				Положение_Последнего_Символа =
				TextBox_Текст.GetPositionFromCharIndex(TextBox_Текст.Text.Length - 1);




				TextBox_Текст.Height =
				Положение_Последнего_Символа.Y + TextBox_Текст.PreferredHeight - 1;
			}
			else
			{
				TextBox_Текст.Height =
				TextBox_Текст.PreferredHeight + 4;
			}




			const
			int
			Максимальная_Высота = 300;

			if (TextBox_Текст.Height > Максимальная_Высота)
			{
				TextBox_Текст.Height =
				Максимальная_Высота;




				TextBox_Текст.ScrollBars = ScrollBars.Vertical;
			}
		}




		private
		void
		Сместить_TextBox_До_Середины_Иконок_Если_Высота_Меньше()
		{
			if
			(
				PictureBox_Первый != null ||
				PictureBox_Второй != null
			)
			{
				int
				Bottom = 0;




				if (PictureBox_Первый != null)
				{
					Bottom =
					PictureBox_Первый.Bottom;
				}

				if (PictureBox_Второй != null)
				{
					if (PictureBox_Второй.Bottom > Bottom)
					{
						Bottom =
						PictureBox_Второй.Bottom;
					}
				}




				if (TextBox_Текст.Bottom < Bottom)
				{
					TextBox_Текст.Top +=
					(Bottom - TextBox_Текст.Bottom) / 2;
				}
			}
		}




		private
		void
		Установить_Размеры_Button()
		{
			var
			Размер =
			new Size
			(
				width:		130,
				height:		36
			);




			if (Button_OK != null)
			{
				Button_OK.Size = Размер;
			}

			if (Button_Да != null)
			{
				Button_Да.Size = Размер;
			}

			if (Button_Нет != null)
			{
				Button_Нет.Size = Размер;
			}

			if (Button_Отмена != null)
			{
				Button_Отмена.Size = Размер;
			}
		}




		private
		void
		Установить_Ширину_Form()
		{
			int
			Ширина =
			TextBox_Текст.Right + 12;




			if
			(
				Button_OK     != null &&
				Button_Да     == null &&
				Button_Нет    == null &&
				Button_Отмена == null
			)
			{
				if (Ширина < 11 + Button_OK.Width + 11)
				{
					Ширина = 11 + Button_OK.Width + 11;
				}
			}
			else if
			(
				Button_OK     != null &&
				Button_Да     == null &&
				Button_Нет    == null &&
				Button_Отмена != null
			)
			{
				if (Ширина < 11 + Button_OK.Width + 10 + Button_Отмена.Width + 11)
				{
					Ширина = 11 + Button_OK.Width + 10 + Button_Отмена.Width + 11;
				}
			}
			else if
			(
				Button_OK     == null &&
				Button_Да     != null &&
				Button_Нет    != null &&
				Button_Отмена != null
			)
			{
				if (Ширина < 11 + Button_Да.Width + 10 + Button_Нет.Width + 10 + Button_Отмена.Width + 11)
				{
					Ширина = 11 + Button_Да.Width + 10 + Button_Нет.Width + 10 + Button_Отмена.Width + 11;
				}
			}
			else
			{
				throw
				new
				Exception("Неизвестная комбинация кнопок");
			}




			ClientSize =
			new Size
			(
				width:		Ширина,
				height:		ClientSize.Height
			);
		}




		private
		void
		Установить_Положения_Button()
		{
			int
			Bottom = 0;




			if (PictureBox_Первый != null)
			{
				Bottom =
				PictureBox_Первый.Bottom;
			}

			if (PictureBox_Второй != null)
			{
				if (PictureBox_Второй.Bottom > Bottom)
				{
					Bottom =
					PictureBox_Второй.Bottom;
				}
			}

			if (TextBox_Текст.Bottom > Bottom)
			{
				Bottom =
				TextBox_Текст.Bottom;
			}




			if (Button_OK != null)
			{
				Button_OK.Top =
				Bottom + 11;
			}

			if (Button_Да != null)
			{
				Button_Да.Top =
				Bottom + 11;
			}

			if (Button_Нет != null)
			{
				Button_Нет.Top =
				Bottom + 11;
			}

			if (Button_Отмена != null)
			{
				Button_Отмена.Top =
				Bottom + 11;
			}




			if
			(
				Button_OK     != null &&
				Button_Да     == null &&
				Button_Нет    == null &&
				Button_Отмена == null
			)
			{
				int
				Свободное_Пространство =
				ClientSize.Width - Button_OK.Width;




				Button_OK.Left =
				Свободное_Пространство / 2;
			}
			else if
			(
				Button_OK     != null &&
				Button_Да     == null &&
				Button_Нет    == null &&
				Button_Отмена != null
			)
			{
				int
				Свободное_Пространство =
				ClientSize.Width - Button_OK.Width - Button_Отмена.Width;




				int
				Интервал =
				Свободное_Пространство / 3;




				Button_OK.Left =
				Интервал + 1;




				Button_Отмена.Left =
				Button_OK.Right + Интервал;
			}
			else if
			(
				Button_OK     == null &&
				Button_Да     != null &&
				Button_Нет    != null &&
				Button_Отмена != null
			)
			{
				int
				Свободное_Пространство =
				ClientSize.Width - Button_Да.Width - Button_Нет.Width - Button_Отмена.Width;




				int
				Интервал =
				Свободное_Пространство / 4;




				Button_Да.Left =
				Интервал + 1;




				Button_Нет.Left =
				Button_Да.Right + Интервал;




				Button_Отмена.Left =
				Button_Нет.Right + Интервал;
			}
			else
			{
				throw
				new
				Exception("Неизвестная комбинация кнопок");
			}
		}




		private
		void
		Растянуть_Ширину_TextBox_До_Границы_Последней_Кнопки_Если_Она_Меньше()
		{
			Button
			Последняя_Кнопка;




			if
			(
				Button_OK     != null &&
				Button_Да     == null &&
				Button_Нет    == null &&
				Button_Отмена == null
			)
			{
				Последняя_Кнопка =
				Button_OK;
			}
			else if
			(
				Button_OK     != null &&
				Button_Да     == null &&
				Button_Нет    == null &&
				Button_Отмена != null
			)
			{
				Последняя_Кнопка =
				Button_Отмена;
			}
			else if
			(
				Button_OK     == null &&
				Button_Да     != null &&
				Button_Нет    != null &&
				Button_Отмена != null
			)
			{
				Последняя_Кнопка =
				Button_Отмена;
			}
			else
			{
				throw
				new
				Exception("Неизвестная комбинация кнопок");
			}




			if (TextBox_Текст.Right < Последняя_Кнопка.Right)
			{
				TextBox_Текст.Width =
				Последняя_Кнопка.Right - TextBox_Текст.Left - 1;
			}
		}




		private
		void
		Установить_Высоту_Form()
		{
			int
			Высота;




			if
			(
				Button_OK     != null &&
				Button_Да     == null &&
				Button_Нет    == null &&
				Button_Отмена == null
			)
			{
				Высота =
				Button_OK.Bottom + 11;
			}
			else if
			(
				Button_OK     != null &&
				Button_Да     == null &&
				Button_Нет    == null &&
				Button_Отмена != null
			)
			{
				Высота =
				Button_OK.Bottom + 11;
			}
			else if
			(
				Button_OK     == null &&
				Button_Да     != null &&
				Button_Нет    != null &&
				Button_Отмена != null
			)
			{
				Высота =
				Button_Да.Bottom + 11;
			}
			else
			{
				throw
				new
				Exception("Неизвестная комбинация кнопок");
			}




			ClientSize =
			new Size
			(
				width:		ClientSize.Width,
				height:		Высота
			);
		}




		private
		void
		Установить_Положения_И_Размеры()
		{
			Установить_Размеры_PictureBox();

			Установить_Положения_PictureBox();

			Установить_Положение_TextBox();

			Установить_Размер_TextBox_На_Основе_Текста();

			Сместить_TextBox_До_Середины_Иконок_Если_Высота_Меньше();

			Установить_Размеры_Button();

			Установить_Ширину_Form();

			Установить_Положения_Button();

			Растянуть_Ширину_TextBox_До_Границы_Последней_Кнопки_Если_Она_Меньше();

			Установить_Высоту_Form();
		}
	}
}
