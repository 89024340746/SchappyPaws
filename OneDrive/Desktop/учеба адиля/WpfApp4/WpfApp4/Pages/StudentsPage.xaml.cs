using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using WpfApp4.Classes;
using WpfApp4.DBModel;
using WpfApp4.Pages;

namespace WpfApp4.Pages
{
	/// <summary>
	/// Логика взаимодействия для StudentsPage.xaml
	/// </summary>
	public partial class StudentsPage : Page
	{
		public StudentsPage()
		{
			InitializeComponent();
			LvStud.ItemsSource = ConnectionClass.connect.Students.ToList();
			Refresh();
		}

		public BitmapImage DefaultImage => new BitmapImage(new Uri("/Image/3.png",UriKind.Relative));
		public void Refresh()
		{
			LvStud.ItemsSource = null;
			LvStud.ItemsSource = ConnectionClass.connect.Students.ToList();
		}

		private void BtnDelete_Click(object sender, RoutedEventArgs e)
		{
			// Запрашиваем подтверждение удаления
			var result = MessageBox.Show(
				"Вы действительно хотите удалить запись?",
				"Подтверждение удаления",
				MessageBoxButton.YesNo,
				MessageBoxImage.Question);

			if (result == MessageBoxResult.No)
				return;

			// Получаем данные студента из кнопки (старый стиль)
			Button button = sender as Button;
			if (button == null || button.DataContext == null)
			{
				MessageBox.Show("Не удалось получить данные студента", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			Students student = button.DataContext as Students;
			if (student == null)
			{
				MessageBox.Show("Не удалось получить данные студента", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			try
			{
				// Удаляем запись из базы данных
				ConnectionClass.connect.Students.Remove(student);
				ConnectionClass.connect.SaveChanges();

				// Обновляем список студентов
				Refresh();

				// Показываем сообщение об успешном удалении
				MessageBox.Show(
					$"Студент {student.Surname} {student.Name} {student.Patronomic} отчислен",
					"Студент отчислен",
					MessageBoxButton.OK,
					MessageBoxImage.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					$"Ошибка при удалении: {ex.Message}",
					"Ошибка",
					MessageBoxButton.OK,
					MessageBoxImage.Error);
			}
		}

		private void BtnEdit_Click(object sender, RoutedEventArgs e)
		{
			// Получаем данные студента из кнопки (старый стиль)
			Button button = sender as Button;
			if (button == null || button.DataContext == null)
			{
				MessageBox.Show("Не удалось получить данные студента", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			Students student = button.DataContext as Students;
			if (student == null)
			{
				MessageBox.Show("Не удалось получить данные студента", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			try
			{
				// Переходим на страницу редактирования с передачей данных
				NavigationService.Navigate(new EditPage(student));
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					$"Ошибка при переходе к редактированию: {ex.Message}",
					"Ошибка",
					MessageBoxButton.OK,
					MessageBoxImage.Error);
			}
		}
	}
}