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
	/// Interaction logic for LoginPage.xaml
	/// </summary>
	public partial class LoginPage : Page
	{
		private AppService api = new AppService();
		private MainWindow mainWindow;
		public LoginPage(MainWindow window)
		{
			InitializeComponent();
			mainWindow = window;
		}

		private async void Login_Click(object sender, RoutedEventArgs e)
		{
			var email = txtEmail.Text.Trim();
			var password = txtPassword.Text;
			var people = new List<Person>();
			var button = sender as Button;
			button.IsEnabled = false;

			try
			{
				people = await api.PeopleAsync();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Hiba D: :{ex.Message}");
			}
			finally
			{
				button.IsEnabled = true;
			}

			var user = people.FirstOrDefault(p=> p.email == email && p.password == password);
			if (user != null)
			{
				MessageBox.Show("Siker :D");
				mainWindow.MainFrame.Navigate(new MainPage(user));
			}
			else
			{
				MessageBox.Show("Hibás email vagy jelszó");
			}
		}

		private void Reg_Click(object sender, RoutedEventArgs e)
		{
			mainWindow.MainFrame.Navigate(new RegisterPage(mainWindow));
		}
	}
}
