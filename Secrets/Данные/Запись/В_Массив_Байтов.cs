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





			byte[] Байты_Логина;

			if (Логин != null)
			{
				Байты_Логина = Encoding.UTF8.GetBytes(Логин);
			}
			else
			{
				Байты_Логина = new byte[0];
			}





			byte[] Байты_Пароля;

			if (Пароль != null)
			{
				Байты_Пароля = Encoding.UTF8.GetBytes(Пароль);
			}
			else
			{
				Байты_Пароля = new byte[0];
			}





			byte[] Байты_Email;

			if (Email != null)
			{
				Байты_Email = Encoding.UTF8.GetBytes(Email);
			}
			else
			{
				Байты_Email = new byte[0];
			}





			byte[] Байты_Телефона;

			if (Телефон != null)
			{
				Байты_Телефона = Encoding.UTF8.GetBytes(Телефон);
			}
			else
			{
				Байты_Телефона = new byte[0];
			}





			byte[] Байты_Серийного_Номера;

			if (Серийный_Номер != null)
			{
				Байты_Серийного_Номера = Encoding.UTF8.GetBytes(Серийный_Номер);
			}
			else
			{
				Байты_Серийного_Номера = new byte[0];
			}





			byte[] Байты_URL;

			if (URL != null)
			{
				Байты_URL = Encoding.UTF8.GetBytes(URL);
			}
			else
			{
				Байты_URL = new byte[0];
			}





			byte[] Байты_Информации;

			if (Информация != null)
			{
				Байты_Информации = Encoding.UTF8.GetBytes(Информация);
			}
			else
			{
				Байты_Информации = new byte[0];
			}





		}
	}
}
