using System;
using System.Text;
using System.IO;
using Криптография;

namespace Секреты
{
	public static partial class Файл
	{
		/// <summary>
		/// Сохраняет Данные в Файл
		/// </summary>
		/// 
		/// <remarks>
		/// Устанавливает время последнего сохранения в сейчас
		/// </remarks>
		public static void Сохранить(Данные Данные, string Пароль)
		{
			Данные.Последнее_Сохранение = DateTime.Now;

			string Json_Строка = Данные.Получить_В_Виде_Json_Строки();

			byte[] Байты_Json_Строки = Encoding.UTF8.GetBytes(Json_Строка);




			byte[] Пакет;
			using (var Зашифрованный_Пакет = new Зашифрованный_Пакет(Криптография.Зашифрованный_Пакет.Хэш.SHA512, Пароль))
			{
				Пакет = Зашифрованный_Пакет.Зашифровать(Байты_Json_Строки);
			}




			using (var Файловый_Поток = new FileStream(path: Путь,
													   mode: FileMode.Create,
													   access: FileAccess.Write,
													   share: FileShare.ReadWrite | FileShare.Delete,
													   bufferSize: 4096))
			{
				Файловый_Поток.Write(Пакет, 0, Пакет.Length);
			}
		}
	}
}
