namespace
Safe.Формы
{
	public
	partial
	class
	Form_TOTP
	{
		public
		static
		void
		Отобразить(string TOTP)
		{
			var
			Form_TOTP =
			new
			Form_TOTP();




			Form_TOTP.TextBox_TOTP.Text = TOTP;




			Form_TOTP.ShowDialog();
		}
	}
}
