using Утилиты;

namespace
Safe.Формы
{
	public
	partial
	class
	Form_Сообщение
	{
		private
		void
		Установить_Положения_И_Размеры(object Родительский_Объект)
		{
			Установить_Размеры_PictureBox();

			Установить_Положения_PictureBox();

			Установить_Положение_Label_Текст();

			Установить_Размер_Label_Текст_На_Основе_Текста();

			Сместить_Label_Текст_До_Середины_Иконок_Если_Высота_Меньше();

			Установить_Размеры_Button();

			Установить_Ширину_Form();

			Установить_Положения_Button();

			Растянуть_Ширину_Label_Текст_До_Границы_Последней_Кнопки_Если_Она_Меньше();

			Установить_Высоту_Form();

			Установить_Положение_Form(Родительский_Объект);
		}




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
		Установить_Положение_Label_Текст()
		{
			Label_Текст.Top =
			12;




			if (PictureBox_Второй != null)
			{
				Label_Текст.Left =
				PictureBox_Второй.Right + 12;
			}
			else if (PictureBox_Первый != null)
			{
				Label_Текст.Left =
				PictureBox_Первый.Right + 12;
			}
			else
			{
				Label_Текст.Left = 12;
			}
		}




		private
		void
		Установить_Размер_Label_Текст_На_Основе_Текста()
		{
			var
			Размер_Однострочного_Текста =
			TextRenderer.MeasureText
			(
				text:	Label_Текст.Text,
				font:	Label_Текст.Font
			);




			const
			int
			Максимальная_Ширина = 500;

			if (Размер_Однострочного_Текста.Width > Максимальная_Ширина)
			{
				Label_Текст.Width =
				Максимальная_Ширина;
			}
			else
			{
				Label_Текст.Width =
				Размер_Однострочного_Текста.Width;
			}




			var
			Размер_Многострочного_Текста =
			TextRenderer.MeasureText
			(
				Label_Текст.Text,
				Label_Текст.Font,
				new Size(Label_Текст.Width, 0),
				TextFormatFlags.WordBreak
			);




			Label_Текст.Height =
			Размер_Многострочного_Текста.Height;




			const
			int
			Максимальная_Высота = 800;

			if (Label_Текст.Height > Максимальная_Высота)
			{
				Label_Текст.Height =
				Максимальная_Высота;
			}
		}




		private
		void
		Сместить_Label_Текст_До_Середины_Иконок_Если_Высота_Меньше()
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




				if (Label_Текст.Bottom < Bottom)
				{
					Label_Текст.Top +=
					(Bottom - Label_Текст.Bottom) / 2;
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
			Label_Текст.Right + 12;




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

			if (Label_Текст.Bottom > Bottom)
			{
				Bottom =
				Label_Текст.Bottom;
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
		Растянуть_Ширину_Label_Текст_До_Границы_Последней_Кнопки_Если_Она_Меньше()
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




			if (Label_Текст.Right < Последняя_Кнопка.Right)
			{
				Label_Текст.Width =
				Последняя_Кнопка.Right - Label_Текст.Left - 1;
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
		Установить_Положение_Form(object Родительский_Объект)
		{
			if (Родительский_Объект == null)
			{
				StartPosition =
				FormStartPosition.CenterScreen;

				return;
			}




			Form
			Родительская_Форма;




			if (Родительский_Объект is Form)
			{
				Родительская_Форма =
				Родительский_Объект as Form;
			}
			else if (Родительский_Объект is Control)
			{
				var
				Родительский_Control =
				Родительский_Объект as Control;




				Родительская_Форма =
				Родительский_Control.FindForm();
			}
			else if (Родительский_Объект is TreeNode)
			{
				var
				Родительский_TreeNode =
				Родительский_Объект as TreeNode;




				Родительская_Форма =
				Родительский_TreeNode.TreeView?.FindForm();
			}
			else
			{
				StartPosition =
				FormStartPosition.CenterScreen;

				return;
			}




			if (Родительская_Форма == null)
			{
				StartPosition =
				FormStartPosition.CenterScreen;

				return;
			}




			if (Родительская_Форма.WindowState == FormWindowState.Maximized ||
				Родительская_Форма.WindowState == FormWindowState.Minimized)
			{
				StartPosition =
				FormStartPosition.CenterScreen;

				return;
			}
			else if (Родительская_Форма.WindowState == FormWindowState.Normal)
			{
				StartPosition =
				FormStartPosition.Manual;




				Установить_Положение_Form_По_Центру_Родительской_Формы(Родительская_Форма);
			}
			else
			{
				StartPosition =
				FormStartPosition.CenterScreen;

				return;
			}
		}




		private
		void
		Установить_Положение_Form_По_Центру_Родительской_Формы(Form Родительская_Форма)
		{
			int
			Слева =
			Родительская_Форма.Left + (Родительская_Форма.Width - Width) / 2;




			int
			Сверху =
			Родительская_Форма.Top + (Родительская_Форма.Height - Height) / 2;




			if (Слева < 0)
			{
				Слева = 0;
			}

			if (Сверху < 0)
			{
				Сверху = 0;
			}

			if (Слева + Width > Screen.PrimaryScreen.WorkingArea.Width)
			{
				Слева = Screen.PrimaryScreen.WorkingArea.Width - Width;
			}

			if (Сверху + Height > Screen.PrimaryScreen.WorkingArea.Height)
			{
				Сверху = Screen.PrimaryScreen.WorkingArea.Height - Height;
			}




			Location =
			new Point
			(
				x:		Слева,
				y:		Сверху
			);
		}
	}
}
