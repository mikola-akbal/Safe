using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;




namespace
Криптография
{
	/// <summary>
	/// Одноразовый пароль, основанный на времени
	/// </summary>
	/// 
	/// <remarks>
	/// TOTP - Time-based One-Time Password.
	/// RFC 6238.
	/// </remarks>
	public
	static
	class
	TOTP
	{
		/// <summary>
		/// Исключение "Неправильная длина секретного ключа"
		/// </summary>
		public
		class
		Неправильная_Длина_Секретного_Ключа : CryptographicException
		{
			/// <summary>
			/// Неправильная длина Секретного Ключа
			/// </summary>
			public
			int
			Неправильная_Длина
			{ get; set; }




			/// <summary>
			/// Правильная длина Секретного Ключа
			/// </summary>
			public
			int
			Правильная_Длина
			{ get; set; }
		}




		/// <summary>
		/// Исключение "Строка содержит символ не принадлежащий кодировке Base32"
		/// </summary>
		public
		class
		Строка_Содержит_Символ_Не_Принадлежащий_Кодировке_Base32 : FormatException
		{
			/// <summary>
			/// Символ
			/// </summary>
			public
			char
			Символ
			{ get; set; }
		}




		/// <summary>
		/// Генерирует и возвращает пароль TOTP, соответствующий указанному секретному ключу.
		/// Параметры по умолчанию в соответствии с RFC 6238.
		/// </summary>
		/// 
		/// <param name="Секретный_Ключ">
		/// Секретный ключ в формате Base32.
		/// Должен содержать 32 символа в кодировке Base32, определяющие 160-битный ключ.
		/// Может содержать пробельные символы.
		/// </param>
		/// 
		/// <returns>
		/// Строка, содержащая одноразовый пароль, основанный на времени
		/// </returns>
		public
		static
		string
		Сгенерировать(string Секретный_Ключ)
		{
			if (Секретный_Ключ == null)
			{
				throw
				new
				ArgumentNullException("Секретный_Ключ == null");
			}




			Секретный_Ключ =
			Удалить_Пробельные_Символы(Секретный_Ключ);




			if (Секретный_Ключ.Length != 32)
			{
				var
				Исключение =
				new
				Неправильная_Длина_Секретного_Ключа();




				Исключение.Неправильная_Длина =
				Секретный_Ключ.Length;

				Исключение.Правильная_Длина =
				32;




				throw
				Исключение;
			}




			byte[]
			Секретный_Ключ_В_Виде_Массива =
			Base32.Декодировать(Секретный_Ключ);




			if (Секретный_Ключ_В_Виде_Массива.Length != 20)
			{
				throw
				new
				ArgumentOutOfRangeException($"Секретный_Ключ_В_Виде_Массива.Length ({Секретный_Ключ_В_Виде_Массива.Length}) != 20 - так быть не должно");
			}




			try
			{
				Int64
				Текущее_Время =
				DateTimeOffset.UtcNow.ToUnixTimeSeconds();




				Int64
				Счётчик =
				Текущее_Время / Параметры_По_Умолчанию.Период;




				Span<byte>
				Байты_Счётчика_В_Порядке_Big_Endian =
				stackalloc
				byte[8];




				BinaryPrimitives.WriteInt64BigEndian
				(
					destination: Байты_Счётчика_В_Порядке_Big_Endian,
					value: Счётчик
				);




				// HMAC-SHA1 согласно RFC 6238
				byte[]
				Хэш =
				HMACSHA1.HashData
				(
					key:		Секретный_Ключ_В_Виде_Массива,
					source:		Байты_Счётчика_В_Порядке_Big_Endian
				);




				// Dynamic Truncation
				int
				Смещение =
				Хэш[Хэш.Length - 1] & 0x0F;




				Int32
				Двоичный_Код =
				((Хэш[Смещение + 0] & 0x7F) << 24) |
				((Хэш[Смещение + 1] & 0xFF) << 16) |
				((Хэш[Смещение + 2] & 0xFF) <<  8) |
				 (Хэш[Смещение + 3] & 0xFF);




				Int32
				Делитель =
				1;

				for (int Индекс = 0; Индекс < Параметры_По_Умолчанию.Количество_Цифр; Индекс++)
				{
					Делитель *= 10;
				}




				Int32
				Одноразовый_Пароль =
				Двоичный_Код % Делитель;




				return
				Одноразовый_Пароль.ToString($"D{Параметры_По_Умолчанию.Количество_Цифр}");
			}
			finally
			{
				CryptographicOperations.ZeroMemory(Секретный_Ключ_В_Виде_Массива);
			}
		}




		/// <summary>
		/// Возвращает строку, из которой удалены все пробельные символы
		/// </summary>
		private
		static
		string
		Удалить_Пробельные_Символы(string Строка)
		{
			if (Строка == null)
			{
				throw
				new
				ArgumentNullException("Строка == null");
			}




			var
			Строитель_Строки =
			new
			StringBuilder(capacity: Строка.Length);




			for (int Индекс = 0; Индекс < Строка.Length; Индекс++)
			{
				var
				Символ =
				Строка[Индекс];




				if (char.IsWhiteSpace(Символ) == false)
				{
					Строитель_Строки.Append(Символ);
				}
			}




			return
			Строитель_Строки.ToString();
		}




		/// <summary>
		/// Кодировка Base32
		/// </summary>
		private
		static
		class
		Base32
		{
			/// <summary>
			/// Алфавит кодировки Base32
			/// </summary>
			private
			const
			string
			Алфавит =
			"ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";




			/// <summary>
			/// Декодирует строку в кодировке Base32 в байтовый массив
			/// </summary>
			/// 
			/// <param name="Строка">
			/// Строка в кодировке Base32.
			/// Длина строки должна быть кратна 8 символам.
			/// Каждые 8 символов Base32 определяют 5 байт.
			/// </param>
			public
			static
			byte[]
			Декодировать(string Строка)
			{
				if (Строка == null)
				{
					throw
					new
					ArgumentNullException("Строка == null");
				}

				if (Строка.Length % 8 != 0)
				{
					throw
					new
					ArgumentOutOfRangeException($"Длина строки ({Строка.Length}) для декодирования формата Base32 должна быть кратна 8 символам. Каждые 8 символов Base32 определяют 5 байтов.");
				}




				Строка =
				Строка.ToUpperInvariant();




				int
				Количество_Байт =
				Строка.Length * 5 / 8;




				byte[]
				Результат =
				new
				byte[Количество_Байт];




				Int32
				Буфер =
				0;

				Int32
				Индекс_Следующего =
				0;

				Int32
				Количество_Бит =
				0;




				for (int Индекс_Символа = 0; Индекс_Символа < Строка.Length; Индекс_Символа++)
				{
					char
					Символ =
					Строка[Индекс_Символа];




					Int32
					Значение =
					Алфавит.IndexOf(Символ);




					if (Значение < 0)
					{
						var
						Исключение =
						new
						Строка_Содержит_Символ_Не_Принадлежащий_Кодировке_Base32();




						Исключение.Символ =
						Символ;




						throw
						Исключение;
					}

					if (Значение > 0x0000001F)
					{
						throw
						new
						FormatException($"Значение ({Значение}) > 0x0000001F - так быть не должно");
					}




					Буфер <<= 5;

					Буфер |= Значение & 0x0000001F;

					Количество_Бит += 5;

					if (Количество_Бит >= 8)
					{
						Результат[Индекс_Следующего] =
						(byte)
						(Буфер >> (Количество_Бит - 8));

						Индекс_Следующего++;

						Количество_Бит -= 8;
					}
				}




				return
				Результат;
			}
		}




		/// <summary>
		/// Параметры по умолчанию
		/// </summary>
		private
		static
		class
		Параметры_По_Умолчанию
		{
			/// <summary>
			/// Количество цифр в одноразовом пароле по умолчанию
			/// </summary>
			public
			const
			int
			Количество_Цифр =
			6;




			/// <summary>
			/// Период действия пароля по умолчанию, в секундах
			/// </summary>
			public
			const
			int
			Период =
			30;
		}
	}
}
