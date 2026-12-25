namespace
Safe.Формы
{
	public
	partial
	class
	Form_TOTP
	{
		private
		void
		Button_Скопировать_И_Закрыть_Click(object sender, EventArgs e)
		{
			Буфер_Обмена.Поместить_Текст_На_Время
			(
				Текст:			TextBox_TOTP.Text,
				Миллисекунды:	15 * 1000
			);




			Close();
		}
	}
}
