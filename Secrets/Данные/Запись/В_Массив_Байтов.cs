using System;
using System.Text;

namespace Секреты
{
	public partial class Запись
	{
		/// <summary>
		/// Возвращает Запись в виде массива байтов
		/// </summary>
		public byte[] В_Массив_Байтов()
		{
			byte[] Байты_Id = Id.ToByteArray();




			byte[] Байты_Имени;

			if (Имя != null)
			{
				Байты_Имени = Encoding.UTF8.GetBytes(Имя);
			}
			else
			{
				Байты_Имени = new byte[0];
			}





		}
	}
}
