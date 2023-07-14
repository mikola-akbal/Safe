using Криптография;
using Утилиты;
using Safe.Типы;




namespace Safe.Версия_5
{
	public
	static
	partial
	class
	Файл
	{
		/// <summary>
		/// Читает и возвращает Данные из Файла Сейфа
		/// </summary>
		public
		static
		Сущности.Данные
		Прочитать(string Пароль)
		{
			if (Пароль == null)
			{
				throw
				new
				ArgumentNullException("Пароль == null");
			}




			byte[] Содержимое_Файла;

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
				if (Файловый_Поток.Length > Int32.MaxValue)
				{
					throw
					new
					Exception($"Файл Сейфа слишком большой ({Файл.Представление_Размера(Файловый_Поток.Length)})");
				}




				Int32
				Длина_Файла =
				(Int32)Файловый_Поток.Length;




				Содержимое_Файла =
				new byte[Длина_Файла];




				Файловый_Поток.Прочитать(Содержимое_Файла);
			}




			Int32
			Смещение = 0;




			Int32
			Версия_Major_Файла =
			Int32_Больший_Или_Равный_Нулю.Прочитать(Содержимое_Файла, ref Смещение);




			if (Версия_Major_Файла != 5)
			{
				throw
				new
				Exception($"Версия_Major_Файла ({Версия_Major_Файла}) != 5");
			}




			byte[] Байты_Данных;

			using
			(
				var
				Дешифратор =
				new Зашифрованный_Пакет
				(
					Хэш:		"SHA256",
					Пароль:		Пароль
				)
			)
			{
				Байты_Данных =
				Дешифратор.Дешифровать
				(
					Буфер:		Содержимое_Файла,
					Смещение:	Смещение,
					Длина:		Содержимое_Файла.Length - Смещение
				);
			}




			var
			Данные =
			Сущности.Данные.Прочитать(Байты_Данных);




			return
			Данные;
		}
	}
}
