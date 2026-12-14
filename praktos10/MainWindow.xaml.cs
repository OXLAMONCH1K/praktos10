using System;
using System.Windows;
using System.Windows.Controls;

namespace Prakt10_Var5
{
    public partial class MainWindow : Window
    {
        private Zoo zoo = new Zoo();
        public MainWindow()
        {
            InitializeComponent();
            cb_AnimalType.SelectedIndex = 0;
        }
        
        // Кнопка "Добавить" - добавление животного в коллекцию
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Animal animal = null;
                // Создаем выбранное животное
                switch (cb_AnimalType.Text)
                {
                    case "Млекопитающее":
                        animal = new Mammal();
                        break;
                    case "Парнокопытное":
                        animal = new Artiodactyl();
                        break;
                    case "Птица":
                        animal = new Bird();
                        break;
                }
                // Заполняем и добавляем животное
                if (animal != null)
                {
                    animal.UpdateAnimal(NameTextBox.Text,
                        int.Parse(AgeTextBox.Text),
                        FoodTextBox.Text);
                    zoo.AddAnimal(animal);
                    UpdateAnimalsList();
                    ClearFields();       
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        // Кнопка "Изменить" - изменение выбранного животного
        private void btnChange_Click(object sender, RoutedEventArgs e)
        {
            int index = lb_Animals.SelectedIndex;
            if (index != -1)
            {
                try
                {
                    zoo.ChangeAnimal(index, NameTextBox.Text,
                        int.Parse(AgeTextBox.Text),
                        FoodTextBox.Text);
                    UpdateAnimalsList();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Выберите животное для изменения");
            }
        }
        // Кнопка "Удалить" - удаление выбранного животного
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            int index = lb_Animals.SelectedIndex;
            if (index != -1)
            {
                zoo.DeleteAnimal(index);
                UpdateAnimalsList();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Выберите животное для удаления");
            }
        }
        // Отображение информации о выделенном животном
        private void lb_Animals_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lb_Animals.SelectedIndex != -1)
            {
                Animal selectedAnimal = zoo.GetAnimal(lb_Animals.SelectedIndex);
                NameTextBox.Text = selectedAnimal.Name;
                AgeTextBox.Text = selectedAnimal.Age.ToString();
                FoodTextBox.Text = selectedAnimal.Food;
                cb_AnimalType.Text = selectedAnimal.AnimalType;
            }
        }
        // Вспомогательный метод обновления ListBox
        private void UpdateAnimalsList()
        {
            lb_Animals.ItemsSource = null;
            lb_Animals.ItemsSource = zoo.GetAnimals();
        }
        // Вспомогательный метод очистки полей
        private void ClearFields()
        {
            NameTextBox.Text = "";
            AgeTextBox.Text = "";
            FoodTextBox.Text = "";
            cb_AnimalType.SelectedIndex = 0;
        }
        private void btnAbout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Разработчик: Бучмеюк Михаил\n" +
                "Практическая работа № 10, вариант 5\n\n" +
                "Задание: Работа с абстрактными классами.\n" +
                "Класс-коллекция: Зоопарк.\n" +
                "Базовый абстрактный класс: Животное.\n" +
                "Производные классы: Млекопитающие, Парнокопытные, Птицы.",
                "О программе");
        }
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}