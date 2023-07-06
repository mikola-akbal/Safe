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
		Установить_Положения_И_Размеры()
		{
			PictureBox_Первый.Top =
			PictureBox_Второй.Top =
			12;




			if (PictureBox_Первый.Visible == true)
			{
				PictureBox_Первый.Left = 12;




				PictureBox_Первый.Size =
				PictureBox_Первый.Image.Size;
			}




			if (PictureBox_Второй.Visible == true)
			{
				if (PictureBox_Первый.Visible == true)
				{
					PictureBox_Второй.Left =
					PictureBox_Первый.Right + 12;
				}
				else
				{
					PictureBox_Второй.Left = 12;
				}




				PictureBox_Второй.Size =
				PictureBox_Второй.Image.Size;
			}




			TextBox_Текст.Top =
			12;




			if (PictureBox_Второй.Visible == true)
			{
				TextBox_Текст.Left =
				PictureBox_Второй.Right + 12;
			}
			else if (PictureBox_Первый.Visible == true)
			{
				TextBox_Текст.Left =
				PictureBox_Первый.Right + 12;
			}
			else
			{
				TextBox_Текст.Left = 12;
			}




			var
			Размер_Однострочного_Текста =
			TextRenderer.MeasureText
			(
				text:	TextBox_Текст.Text,
				font:	Font
			);




			const
			int
			Максимальная_Ширина_Текста = 500;

			if (Размер_Однострочного_Текста.Width > Максимальная_Ширина_Текста)
			{
				TextBox_Текст.Width = Максимальная_Ширина_Текста;
			}
			else
			{
				TextBox_Текст.Width = Размер_Однострочного_Текста.Width;
			}

			TextBox_Текст.Width += 5;




			if (TextBox_Текст.Text.Length > 0)
			{
				var
				Положение_Последнего_Символа =
				TextBox_Текст.GetPositionFromCharIndex(TextBox_Текст.Text.Length - 1);




				TextBox_Текст.Height =
				Положение_Последнего_Символа.Y + TextBox_Текст.PreferredHeight + 4;
			}
			else
			{
				TextBox_Текст.Height =
				TextBox_Текст.PreferredHeight + 4;
			}




			const
			int
			Максимальная_Высота_TextBox = 400;

			if (TextBox_Текст.Height > Максимальная_Высота_TextBox)
			{
				TextBox_Текст.Height =
				Максимальная_Высота_TextBox;
			}




			if
			(
				PictureBox_Первый.Visible == true ||
				PictureBox_Второй.Visible == true
			)
			{
				int
				Bottom = 0;




				if (PictureBox_Первый.Visible == true)
				{
					Bottom =
					PictureBox_Первый.Bottom;
				}

				if (PictureBox_Второй.Visible == true)
				{
					if (PictureBox_Второй.Bottom > Bottom)
					{
						Bottom =
						PictureBox_Второй.Bottom;
					}
				}




				if (TextBox_Текст.Bottom < Bottom)
				{
					TextBox_Текст.Height =
					Bottom - TextBox_Текст.Top;
				}
			}




			Width =
			TextBox_Текст.Right + 12;




			Button_OK.Top =
			Button_Да.Top =
			Button_Нет.Top =
			Button_Отмена.Top =
			TextBox_Текст.Bottom + 12;




			if
			(
				Button_OK.Visible     == true &&
				Button_Да.Visible     == false &&
				Button_Нет.Visible    == false &&
				Button_Отмена.Visible == false
			)
			{
				if (Width < 12 + Button_OK.Width + 12)
				{
					Width = 12 + Button_OK.Width + 12;
				}




				int
				Свободное_Пространство =
				Width - Button_OK.Width;




				Button_OK.Left =
				Свободное_Пространство / 2;
			}
			else if
			(
				Button_OK.Visible     == true &&
				Button_Да.Visible     == false &&
				Button_Нет.Visible    == false &&
				Button_Отмена.Visible == true
			)
			{
				if (Width < 12 + Button_OK.Width + 12 + Button_Отмена.Width + 12)
				{
					Width = 12 + Button_OK.Width + 12 + Button_Отмена.Width + 12;
				}




				int
				Свободное_Пространство =
				Width - Button_OK.Width - Button_Отмена.Width;




				int
				Интервал =
				Свободное_Пространство / 3;




				Button_OK.Left =
				Интервал;




				Button_Отмена.Left =
				Button_OK.Right + Интервал;
			}
			else if
			(
				Button_OK.Visible     == false &&
				Button_Да.Visible     == true &&
				Button_Нет.Visible    == true &&
				Button_Отмена.Visible == true
			)
			{
				if (Width < 12 + Button_Да.Width + 12 + Button_Нет.Width + 12 + Button_Отмена.Width + 12)
				{
					Width = 12 + Button_Да.Width + 12 + Button_Нет.Width + 12 + Button_Отмена.Width + 12;
				}




				int
				Свободное_Пространство =
				Width - Button_Да.Width - Button_Нет.Width - Button_Отмена.Width;




				int
				Интервал =
				Свободное_Пространство / 4;




				Button_Да.Left =
				Интервал;




				Button_Нет.Left =
				Button_Да.Right + Интервал;




				Button_Отмена.Left =
				Button_Нет.Right + Интервал;
			}
			else
			{
				string
				Сообщение =
				"Неизвестная комбинация кнопок:\r\n" +
				$"Button_OK.Visible = {Button_OK.Visible}\r\n" +
				$"Button_Да.Visible = {Button_Да.Visible}\r\n" +
				$"Button_Нет.Visible = {Button_Нет.Visible}\r\n" +
				$"Button_Отмена.Visible = {Button_Отмена.Visible}\r\n";




				throw
				new
				Exception(Сообщение);
			}




			Height =
			Button_OK.Bottom + 12;
		}
	}
}
