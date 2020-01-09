namespace Secrets
{
	/* Элемент хранилища паролей
	*/
	public class Entry
	{
		// Guid
		public string Id { get; set; }

		public string Name { get; set; }

		public string URL { get; set; }

		public string Login { get; set; }

		public string Password { get; set; }

		public string Email { get; set; }

		public string Serial { get; set; }

		public string Phone { get; set; }

		public string Info { get; set; }
	}
}
