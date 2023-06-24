using System;
using System.IO;
using Утилиты;
using Секреты.Типы;




namespace Секреты
{
	public
	static
	partial
	class
	Хранилище
	{
		/// <summary>
		/// Читает и возвращает версию файла Хранилища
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
					Exception($"Файл Хранилища слишком мал ({Файловый_Поток.Length} байт)");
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
