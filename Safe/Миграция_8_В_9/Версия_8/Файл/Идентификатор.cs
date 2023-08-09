namespace Версия_8
{
	public
	static
	partial
	class
	Файл
	{
		private
		static
		Guid?
		идентификатор =
		null;




		/// <summary>
		/// Идентификатор файла программы Safe
		/// </summary>
		/// 
		/// <remarks>
		/// Guid, находящийся в начале файла, и сообщающий о том, что это файл программы Safe
		/// </remarks>
		private
		static
		Guid
		Идентификатор
		{
			get
			{
				if (идентификатор == null)
				{
					идентификатор =
					Guid.Parse("2407A3EB-05D0-453E-8218-BAA963C75405");
				}




				return
				(Guid)идентификатор;
			}
		}
	}
}
