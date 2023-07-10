using System;
using System.IO;
using Криптография;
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
		/// Сохраняет Данные в Файл Сейфа.
		/// Устанавливает Время Сохранения в текущее.
		/// Перед сохранением упорядочивает дерево Данных.
		/// </summary>
		public
		static
		void
		Сохранить
		(
			Сущности.Данные Данные,
			string Пароль
		)
		{
			if (Данные == null)
			{
				throw
				new
				ArgumentNullException("Данные == null");
			}

			if (Пароль == null)
			{
				throw
				new
				ArgumentNullException("Пароль == null");
			}




			byte[]
			Байты_Версии_Major_Программы =
			Int32_Больший_Или_Равный_Нулю.В_Массив_Байтов(Программа.Версия.Major);




			Данные.Упорядочить_Дерево();




			Данные.Время_Сохранения = DateTime.UtcNow;




			byte[]
			Байты_Данных =
			Данные.В_Массив_Байтов();




			if (sizeof(Int32) + Байты_Данных.LongLength > Int32.MaxValue)
			{
				throw
				new
				Exception($"Размер Данных слишком большой ({Файл.Представление_Размера(Байты_Данных.LongLength)})");
			}




			byte[]
			Зашифрованный_Пакет;




			using
			(
				var
				Шифратор =
				new Зашифрованный_Пакет
				(
					Хэш:		"SHA256",
					Пароль:		Пароль
				)
			)
			{
				Зашифрованный_Пакет =
				Шифратор.Зашифровать(Байты_Данных);
			}




			using
			(
				var
				Файловый_Поток =
				new FileStream
				(
					path:			Путь,
					mode:			FileMode.Create,
					access:			FileAccess.Write,
					share:			FileShare.Read,
					bufferSize:		4096
				)
			)
			{
				Файловый_Поток.Записать(Байты_Версии_Major_Программы);

				Файловый_Поток.Записать(Зашифрованный_Пакет);
			}
		}
	}
}
