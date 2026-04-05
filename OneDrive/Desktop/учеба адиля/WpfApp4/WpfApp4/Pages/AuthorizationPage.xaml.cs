using System;
using WpfApp4.Classes;
using System.Collections.Generic;
using WpfApp4.DBModel;
using System.Linq;
using WpfApp4.Pages;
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
using WpfApp4.Classes;

namespace WpfApp4.Pages
{
	/// <summary>
	/// Логика взаимодействия для AuthorizationPage.xaml
	/// </summary>
	public partial class AuthorizationPage : Page
	{
		public AuthorizationPage()
		{
			InitializeComponent();
		}

		private void BtnClose_Click(object sender, RoutedEventArgs e)
		{
			App.Current.MainWindow.Close();
		}

		private void BtnAuth_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				// Проверка на пустые поля
				if (string.IsNullOrEmpty(TxtLogin.Text) || string.IsNullOrEmpty(PsPassword.Password))
				{
					MessageBox.Show(
						"Пожалуйста, заполните логин и пароль!!!",
						"Ошибка",
						MessageBoxButton.OK,
						MessageBoxImage.Error);
					return;
				}

				// Получаем данные из БД
				var loginData = ConnectionClass.connect.Login_Password_Stud
					.FirstOrDefault(d => d.Login == TxtLogin.Text && d.Password == PsPassword.Password);

				if (loginData != null)
				{
					// Получаем данные студента из связанной таблицы
					var student = loginData.Students.FirstOrDefault();

					if (student != null)
					{
						MessageBox.Show(
							$"Добро пожаловать 😊 {student.Surname} {student.Name} {student.Patronomic}",
							"Авторизация прошла успешно",
							MessageBoxButton.OK,
							MessageBoxImage.Information);

						// Переход на другую страницу при успешной авторизации
						NavigationService.Navigate(new StudentsPage());
					}
					else
					{
						MessageBox.Show(
							"Студент не найден!!! 😔",
							"Ошибка",
							MessageBoxButton.OK,
							MessageBoxImage.Warning);
					}
				}
				else
				{
					MessageBox.Show(
						"Логин или пароль неверный!!! 😔",
						"Ошибка",
						MessageBoxButton.OK,
						MessageBoxImage.Information);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					$"Произошла ошибка: {ex.Message}",
					"Ошибка",
					MessageBoxButton.OK,
					MessageBoxImage.Error);
			}
		}
	}
}
