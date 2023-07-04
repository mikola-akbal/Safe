using System;
using System.IO;
using System.Text;




namespace Утилиты
{
	public
	static
	partial
	class
	Журнал
	{
		/// <summary>
		/// Старые записи
		/// </summary>
		private
		static
		class
		Старые_Записи
		{
			public
			static
			void
			Если_Файл_Слишком_Большой_Удалить()
			{
				Int64
				Длина;




				using
				(
					var
					Файловый_Поток =
					new FileStream
					(
						path:			Файл,
						mode:			FileMode.OpenOrCreate,
						access:			FileAccess.Write,
						share:			FileShare.Read,
						bufferSize:		4096
					)
				)
				{
					Длина =
					Файловый_Поток.Length;
				}




				if (Длина > Максимальная_Длина_Файла)
				{
					Удалить();
				}
			}




			private
			static
			void
			Удалить()
			{
				string
				Текст =
				File.ReadAllText(Файл);




				string
				Более_Поздняя_Половина =
				Текст.Substring
				(
					startIndex:		Текст.Length / 2
				);




				byte[]
				Байты_Более_Поздней_Половины =
				Encoding.UTF8.GetBytes(Более_Поздняя_Половина);




				using
				(
					var
					Файловый_Поток =
					new FileStream
					(
						path:			Файл,
						mode:			FileMode.Create,
						access:			FileAccess.Write,
						share:			FileShare.Read,
						bufferSize:		4096
					)
				)
				{
					Файловый_Поток.Записать(Маркер_Кодировки_Uni_8);

					Файловый_Поток.Записать(Байты_Более_Поздней_Половины);
				}
			}
		}




		/// <summary>
		/// Максимальная длина Файла Журнала
		/// </summary>
		private
		const
		Int64
		Максимальная_Длина_Файла =
		1024 * 1024;
	}
}
