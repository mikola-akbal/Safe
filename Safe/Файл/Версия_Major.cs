using System;
using System.IO;
using Утилиты;
using Safe.Типы;




namespace Safe
{
	public
	static
	partial
	class
	Файл
	{
		/// <summary>
		/// Читает и возвращает версию Файла Сейфа
		/// </summary>
		public
		static
		Int32
		Версия_Major()
		{
			byte[]
			Первые_4_Байта =
			new byte[sizeof(Int32)];




			using
			(
				var
				Файловый_Поток =
				new FileStream
				(
					path:			Путь,
					mode:			FileMode.Open,
					access:			FileAccess.Read,
					share:			FileShare.Read,
					bufferSize:		4096
				)
			)
			{
				if (Файловый_Поток.Length < sizeof(Int32))
				{
					throw
					new
					Exception($"Файл Сейфа слишком мал ({Представление_Размера(Файловый_Поток.Length)})");
				}




				Файловый_Поток.Прочитать(Первые_4_Байта);
			}




			Int32
			Смещение = 0;




			Int32
			Версия_Major =
			Int32_Больший_Или_Равный_Нулю.Прочитать(Первые_4_Байта, ref Смещение);




			return
			Версия_Major;
		}
	}
}
