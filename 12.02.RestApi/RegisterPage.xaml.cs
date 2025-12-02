using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _12._02.RestApi
{
	/// <summary>
	/// Interaction logic for RegisterPage.xaml
	/// </summary>
	public partial class RegisterPage : Page
	{
		private AppService api = new AppService();
		private MainWindow mainWindow;
		public RegisterPage(MainWindow window)
		{
			InitializeComponent();
			mainWindow = window;
		}

		private async void regBtnClick(object sender, RoutedEventArgs e)
		{
			if(string.IsNullOrWhiteSpace(txtName.Text) ||
				string.IsNullOrWhiteSpace(txtEmail.Text) ||
				string.IsNullOrWhiteSpace(txtPassword.Text))
			{
				MessageBox.Show("Minden mezőt ki kell tölteni");
				return;
			}
			Person person = new Person();
			var button = sender as Button;
			button.IsEnabled = false;
			bool response;
			try
			{
				person = new Person
				{
					name = txtName.Text,
					email = txtEmail.Text,
					password = txtPassword.Text,
					admin = chkAdmin.IsChecked == true,
				};
				response = await api.AddPersonAsync(person);
				if (response)
				{
					MessageBox.Show("Sikeres regisztráció :D");
					mainWindow.MainFrame.Navigate(new LoginPage(mainWindow));
				}
				else
				{
					MessageBox.Show("Szerver hiba regisztáció közben :(");
				}
			}
			catch (Exception ex) 
			{
				MessageBox.Show(ex.Message);
			}
			finally 
			{
				button.IsEnabled = true;
			}
		}

		private void backBtnClick(object sender, RoutedEventArgs e)
		{

		}
	}
}
