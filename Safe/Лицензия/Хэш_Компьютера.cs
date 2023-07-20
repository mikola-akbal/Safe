using System.Text;
using Утилиты;




namespace Safe
{
	public
	static
	partial
	class
	Лицензия
	{
		private
		static
		byte[]
		хэш_компьютера =
		null;




		/// <summary>
		/// Хэш компьютера
		/// </summary>
		public
		static
		byte[]
		Хэш_Компьютера
		{
			get
			{
				if (хэш_компьютера == null)
				{
					хэш_компьютера =
					Сформировать_Хэш_Компьютера();
				}




				return
				хэш_компьютера;
			}
		}




		private
		static
		byte[]
		Сформировать_Хэш_Компьютера()
		{
			string
			Идентификатор =
			Материнская_Плата.Производитель + Материнская_Плата.Продукт + Материнская_Плата.Серийный_Номер;




			byte[]
			Байты_Идентификатора =
			Encoding.Unicode.GetBytes(Идентификатор);




			byte[]
			Хэш =
			Криптография.SHA256.Вычислить_Хэш(Байты_Идентификатора);




			return
			Хэш;
		}
	}
}
