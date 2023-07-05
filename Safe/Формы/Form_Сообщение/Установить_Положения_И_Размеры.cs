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
			if (PictureBox_Первый.Visible == true)
			{
				PictureBox_Первый.Left = 12;

				PictureBox_Первый.Top = 12;
			}




			if (PictureBox_Второй.Visible == true)
			{
				PictureBox_Второй.Left = 12;

				PictureBox_Второй.Top = 12;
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




			var
			Положение_Последнего_Символа =
			TextBox_Текст.GetPositionFromCharIndex(TextBox_Текст.Text.Length - 1);

			TextBox_Текст.Height =
			Положение_Последнего_Символа.Y + TextBox_Текст.PreferredHeight + 4;




			const
			int
			Максимальная_Высота_TextBox = 400;

			if (TextBox_Текст.Height > Максимальная_Высота_TextBox)
			{
				TextBox_Текст.Height =
				Максимальная_Высота_TextBox;
			}




			if (TextBox_Текст.Bottom < PictureBox_Первый.Bottom)
			{
				TextBox_Текст.Height =
				PictureBox_Первый.Bottom - TextBox_Текст.Top;
			}
		}
	}
}
