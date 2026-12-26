namespace
Safe.Сущности
{
	public
	partial
	class
	Параметры_Генерирования_Пароля
	{
		/// <summary>
		/// Возвращает bool - встречается ли Id в дереве Параметров Генерирования Пароля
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
