using praktos10;
using System.Collections.Generic;

namespace Prakt10_Var5
{
    // Класс Зоопарк - содержит коллекцию животных
    public class Zoo
    {
        // Коллекция животных
        private List<Animal> animals = new List<Animal>();

        // Добавление нового животного в коллекцию
        public void AddAnimal(Animal animal)
        {
            animals.Add(animal);
        }

        // Изменение животного по номеру в коллекции
        public void ChangeAnimal(int index, string name, int age, string food)
        {
            animals[index].UpdateAnimal(name, age, food);
        }

        // Удаление животного по номеру в коллекции
        public void DeleteAnimal(int index)
        {
            animals.RemoveAt(index);
        }

        // Вывод информации о животных (возвращаем коллекцию)
        public List<Animal> GetAnimals()
        {
            return animals;
        }

        // Получение животного по номеру
        public Animal GetAnimal(int index)
        {
            return animals[index];
        }
    }
}