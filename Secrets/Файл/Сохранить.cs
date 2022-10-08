using System;
using System.Text;
using System.IO;
using System.IO.Compression;
using Криптография;

namespace Секреты
{
	public static partial class Файл
	{
		/// <summary>
		/// Устанавливает время последнего сохранения в сейчас и сохраняет Данные в Файл
		/// </summary>
		public static void Сохранить(Данные Данные, string Пароль)
		{
			Данные.Последнее_Сохранение = DateTime.Now;

			string Json_Строка = Данные.Получить_В_Виде_Json_Строки();

			byte[] Байты_Json_Строки = Encoding.UTF8.GetBytes(Json_Строка);

			byte[] Сжатые_Байты_Json_Строки;

			using (var Поток_Памяти_Байтов_Json_Строки = new MemoryStream(Байты_Json_Строки))
			{
				using (var Сжатый_Поток_Памяти = new MemoryStream())
				{
					using (var Поток_GZip = new GZipStream(Сжатый_Поток_Памяти, CompressionMode.Compress))
					{
						Поток_Памяти_Байтов_Json_Строки.CopyTo(Поток_GZip);
					}

					Сжатые_Байты_Json_Строки = Сжатый_Поток_Памяти.ToArray();
				}
			}

			byte[] Пакет;
			using (var Зашифрованный_Пакет = new Зашифрованный_Пакет(Криптография.Зашифрованный_Пакет.Хэш.SHA512, Пароль))
			{
				Пакет = Зашифрованный_Пакет.Зашифровать(Сжатые_Байты_Json_Строки);
			}

			using (var Файловый_Поток = new FileStream(Путь,
					FileMode.Create, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete,
					bufferSize: 4096))
			{
				Файловый_Поток.Write(Пакет, 0, Пакет.Length);
			}
		}
	}
}
