namespace
Safe.Сущности
{
	public
	partial
	class
	Строковый_Секрет
	{
		/// <summary>
		/// Возвращает bool - встречается ли Id в дереве Строкового Секрета
		/// </summary>
		public
		bool
		Встречается_Ли_Id_В_Дереве(Guid Id)
		{
			if (this.Id == Id)
			{
				return
				true;
			}




			if (Генерирование_Пароля != null)
			{
				bool
				Id_Встречается_В_Дереве_Генерирования_Пароля =
				Генерирование_Пароля.Встречается_Ли_Id_В_Дереве(Id);




				if (Id_Встречается_В_Дереве_Генерирования_Пароля == true)
				{
					return
					true;
				}
			}




			return
			false;
		}
	}
}
