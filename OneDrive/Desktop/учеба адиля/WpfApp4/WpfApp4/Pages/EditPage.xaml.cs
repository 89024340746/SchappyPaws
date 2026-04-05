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
using WpfApp4.Classes;
using WpfApp4.DBModel;

namespace WpfApp4.Pages
{
	public partial class EditPage : Page
	{
		// Экземпляр класса для дальнейшей работы с ней
		DBModel.Students stud;

		public EditPage(DBModel.Students _stud) // Параметр, который получает данные из другой страницы
		{
			InitializeComponent();
			// Получение данных выбранного студента
			stud = _stud;
			this.DataContext = stud;
			// Заполнение выпадающего списка данными
			CmbxGroup.ItemsSource = ConnectionClass.connect.Group.ToList();
		}

		private void BtnSave_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				// Проверка заполненности обязательных полей
				if (string.IsNullOrWhiteSpace(TxtSurname.Text) ||
					string.IsNullOrWhiteSpace(TxtName.Text))
				{
					MessageBox.Show("Фамилия и имя должны быть заполнены!",
						"Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
					return;
				}

				// Получение необходимых нам данных
				var a = ConnectionClass.connect.Students
					.FirstOrDefault(z => z.ID_Stud == stud.ID_Stud);

				if (a == null)
				{
					MessageBox.Show("Студент не найден в базе данных!",
						"Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
					return;
				}

				// Присваивание новых данных
				a.Surname = TxtSurname.Text.Trim();
				a.Name = TxtName.Text.Trim();
				a.Patronomic = TxtPatronumic.Text.Trim();

				// Безопасное получение выбранной группы
				if (CmbxGroup.SelectedItem is Group selectedGroup)
				{
					a.ID_Group = selectedGroup.ID_Group;
				}

				// Сохранение изменений в БД
				ConnectionClass.connect.SaveChanges();

				MessageBox.Show($"Данные студента {a.Surname} {a.Name} успешно обновлены!",
					"Изменение данных", MessageBoxButton.OK, MessageBoxImage.Information);

				// Возврат на предыдущую страницу
				NavigationService.GoBack();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка при сохранении данных:\n{ex.Message}",
					"Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}


		private void BtnBack_Click(object sender, RoutedEventArgs e)
		{
			// Переход на предыдущую страницу
			NavigationService.GoBack();
		}

		private void CmbxGroup_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			try
			{
				var g = CmbxGroup.SelectedItem as Group;

				if (g != null)
				{
					// Изменение номера группы при выборе нового номера из выпадающего списка
					TxtNumber.Text = g.Number;

					// Обновление специальности при выборе нового номера из выпадающего списка
					var speciality = ConnectionClass.connect.Speciality
						.FirstOrDefault(z => z.ID_Speciality == g.ID_Speciality);

					if (speciality != null)
					{
						TxtSpec.Text = speciality.Name_Speciality;
					}
					else
					{
						TxtSpec.Text = string.Empty;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка при обновлении данных группы: {ex.Message}",
					"Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
	}
}