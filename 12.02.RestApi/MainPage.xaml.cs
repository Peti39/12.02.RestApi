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
	/// Interaction logic for MainPage.xaml
	/// </summary>
	
	public partial class MainPage : Page
	{
		private AppService api = new AppService();
		private Person loggedIn;
		public MainPage(Person user)
		{
			InitializeComponent();
			this.loggedIn = user;

			txtUser.Text = $"{loggedIn.name} ({loggedIn.email}) - " + (loggedIn.admin? "admin":"user");

			if (!loggedIn.admin) 
			{
				btnDelete.Visibility = Visibility.Collapsed;
			}

			LoadPeople();
		}

		private async void LoadPeople()
		{
			stackPeople.Children.Clear();

			List<Person> people = await api.PeopleAsync();
			foreach (Person person in people)
			{
				var border = new Border 
				{ 
					BorderThickness = new Thickness(1),
					BorderBrush= Brushes.Gray,
					Margin = new Thickness(0,5,0,5),
					Padding = new Thickness(10)
				};

				var stackPanel = new StackPanel();
				stackPanel.Children.Add(new TextBlock { Text=$"ID: {person.id}", FontWeight = FontWeights.Bold});
				stackPanel.Children.Add(new TextBlock { Text = $"Név: {person.name}"});
				stackPanel.Children.Add(new TextBlock { Text = $"Email: {person.email}" });
				stackPanel.Children.Add(new TextBlock { Text = $"Jog: {(person.admin ? "admin":"user")}" });

				if (loggedIn.admin)
				{
					var button = new Button
					{
						Content = "Törlés",
						Tag = person.id,
						Margin = new Thickness (0,5,0,0),
						Width = 80,
					};
					button.Click += DeleteUser_Click;
					stackPanel.Children.Add(button);
				}
				border.Child = stackPanel;
				stackPeople.Children.Add(border);
			}
		}

		private async void DeleteUser_Click(object sender, RoutedEventArgs e)
		{
			if (sender is Button btn && btn.Tag is int id)
			{
				var confirm = MessageBox.Show($"Biztos megszünteted ezen az idén lévő ember létezését? ID:{id}","Megerősítő", MessageBoxButton.YesNo);
				if (confirm == MessageBoxResult.Yes)
				{
					var response = await api.DeletePersonAsync(id);
					if (response)
					{
						LoadPeople();

					}
					else
					{
						MessageBox.Show("Sikertelen törlés");
					}
				}

			}
		}
	}
}
