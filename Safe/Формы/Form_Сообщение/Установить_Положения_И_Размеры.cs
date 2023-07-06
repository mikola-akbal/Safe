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
			if (PictureBox_Первый != null)
			{
				PictureBox_Первый.Top = 12;
			}

			if (PictureBox_Второй != null)
			{
				PictureBox_Второй.Top = 12;
			}




			if (PictureBox_Первый != null)
			{
				PictureBox_Первый.Left = 12;




				PictureBox_Первый.Size =
				PictureBox_Первый.Image.Size;
			}




			if (PictureBox_Второй != null)
			{
				if (PictureBox_Первый != null)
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

			TextBox_Текст.Width += SystemInformation.VerticalScrollBarWidth + 4;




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
					TextBox_Текст.Height =
					Bottom - TextBox_Текст.Top;
				}
			}




			ClientSize =
			new Size
			(
				width:		TextBox_Текст.Right + 12,
				height:		ClientSize.Height
			);




			if (Button_OK != null)
			{
				Button_OK.Top =
				TextBox_Текст.Bottom + 11;
			}

			if (Button_Да != null)
			{
				Button_Да.Top =
				TextBox_Текст.Bottom + 11;
			}

			if (Button_Нет != null)
			{
				Button_Нет.Top =
				TextBox_Текст.Bottom + 11;
			}

			if (Button_Отмена != null)
			{
				Button_Отмена.Top =
				TextBox_Текст.Bottom + 11;
			}




			if
			(
				Button_OK     != null &&
				Button_Да     == null &&
				Button_Нет    == null &&
				Button_Отмена == null
			)
			{
				if (ClientSize.Width < 12 + Button_OK.Width + 12)
				{
					ClientSize =
					new Size
					(
						width:		12 + Button_OK.Width + 12,
						height:		ClientSize.Height
					);
				}




				int
				Свободное_Пространство =
				ClientSize.Width - Button_OK.Width;




				Button_OK.Left =
				Свободное_Пространство / 2;




				ClientSize =
				new Size
				(
					width:		ClientSize.Width,
					height:		Button_OK.Bottom + 11
				);
			}
			else if
			(
				Button_OK     != null &&
				Button_Да     == null &&
				Button_Нет    == null &&
				Button_Отмена != null
			)
			{
				if (ClientSize.Width < 12 + Button_OK.Width + 12 + Button_Отмена.Width + 12)
				{
					ClientSize =
					new Size
					(
						width:		12 + Button_OK.Width + 12 + Button_Отмена.Width + 12,
						height:		ClientSize.Height
					);
				}




				int
				Свободное_Пространство =
				ClientSize.Width - Button_OK.Width - Button_Отмена.Width;




				int
				Интервал =
				Свободное_Пространство / 3;




				Button_OK.Left =
				Интервал;




				Button_Отмена.Left =
				Button_OK.Right + Интервал;




				ClientSize =
				new Size
				(
					width:		ClientSize.Width,
					height:		Button_OK.Bottom + 11
				);
			}
			else if
			(
				Button_OK     == null &&
				Button_Да     != null &&
				Button_Нет    != null &&
				Button_Отмена != null
			)
			{
				if (ClientSize.Width < 12 + Button_Да.Width + 12 + Button_Нет.Width + 12 + Button_Отмена.Width + 12)
				{
					ClientSize =
					new Size
					(
						width:		12 + Button_Да.Width + 12 + Button_Нет.Width + 12 + Button_Отмена.Width + 12,
						height:		ClientSize.Height
					);
				}




				int
				Свободное_Пространство =
				ClientSize.Width - Button_Да.Width - Button_Нет.Width - Button_Отмена.Width;




				int
				Интервал =
				Свободное_Пространство / 4;




				Button_Да.Left =
				Интервал;




				Button_Нет.Left =
				Button_Да.Right + Интервал;




				Button_Отмена.Left =
				Button_Нет.Right + Интервал;




				ClientSize =
				new Size
				(
					width:		ClientSize.Width,
					height:		Button_Да.Bottom + 11
				);
			}
			else
			{
				string
				Сообщение =
				"Неизвестная комбинация кнопок:\r\n" +
				$"Button_OK = {Button_OK != null}\r\n" +
				$"Button_Да = {Button_Да != null}\r\n" +
				$"Button_Нет = {Button_Нет != null}\r\n" +
				$"Button_Отмена = {Button_Отмена != null}\r\n";




				throw
				new
				Exception(Сообщение);
			}
		}
	}
}
