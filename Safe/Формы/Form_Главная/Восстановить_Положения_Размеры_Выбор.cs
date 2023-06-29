using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Утилиты;




namespace Сейф.Формы
{
	public
	partial
	class
	Form_Главная
	{
		private
		void
		Восстановить_Положения_Размеры_Выбор()
		{
			var
			Список =
			new List<Task>();




			Int32?
			Form_Главная_Left = null;

			Int32?
			Form_Главная_Top = null;

			Int32?
			Form_Главная_Width = null;

			Int32?
			Form_Главная_Height = null;

			float?
			SplitContainer_Главный_Splitter = null;




			Список.Add
			(
				Task.Run
				(
					new Action
					(
						async () =>
						{
							Form_Главная_Left =
							await
							Настройки.Прочитать_Int32_Async
							(
								Относительный_Путь: "Form_Main\\Left"
							);
						}
					)
				)
			);




			Список.Add
			(
				Task.Run
				(
					new Action
					(
						async () =>
						{
							Form_Главная_Top =
							await
							Настройки.Прочитать_Int32_Async
							(
								Относительный_Путь: "Form_Main\\Top"
							);
						}
					)
				)
			);




			Список.Add
			(
				Task.Run
				(
					new Action
					(
						async () =>
						{
							Form_Главная_Width =
							await
							Настройки.Прочитать_Int32_Async
							(
								Относительный_Путь: "Form_Main\\Width"
							);
						}
					)
				)
			);




			Список.Add
			(
				Task.Run
				(
					new Action
					(
						async () =>
						{
							Form_Главная_Height =
							await
							Настройки.Прочитать_Int32_Async
							(
								Относительный_Путь: "Form_Main\\Height"
							);
						}
					)
				)
			);




			Список.Add
			(
				Task.Run
				(
					new Action
					(
						async () =>
						{
							SplitContainer_Главный_Splitter =
							await
							Настройки.Прочитать_Int32_Async
							(
								Относительный_Путь: "SplitContainer_Main\\Splitter"
							);
						}
					)
				)
			);




			Task.WaitAll(Список.ToArray());




			var
			Экран =
			Screen.FromControl(this);




			SuspendLayout();




			if (Form_Главная_Width  != null &&
				Form_Главная_Height != null)
			{
				if (Form_Главная_Width  > 0 &&
					Form_Главная_Height > 0 &&
					Form_Главная_Width  <= Экран.WorkingArea.Width &&
					Form_Главная_Height <= Экран.WorkingArea.Height)
				{
					Size =
					new Size
					(
						width:		(Int32)Form_Главная_Width,
						height:		(Int32)Form_Главная_Height
					);
				}
			}




			ResumeLayout();
		}
	}
}
