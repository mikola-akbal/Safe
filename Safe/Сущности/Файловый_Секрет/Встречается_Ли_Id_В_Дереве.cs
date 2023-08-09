namespace Safe.Сущности
{
	public
	partial
	class
	Файловый_Секрет
	{
		/// <summary>
		/// Возвращает bool - встречается ли Id в дереве Файлового Секрета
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




			return
			false;
		}
	}
}
