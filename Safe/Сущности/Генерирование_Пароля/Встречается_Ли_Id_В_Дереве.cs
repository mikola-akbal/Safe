namespace Safe.Сущности
{
	public
	partial
	class
	Генерирование_Пароля
	{
		/// <summary>
		/// Возвращает bool - встречается ли Id в дереве Генерирования Пароля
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
