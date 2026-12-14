namespace Prakt10_Var5
{
    // Производный класс Парнокопытные
    public class Artiodactyl : Animal
    {
        // Тип животного
        public override string AnimalType
        {
            get { return "Парнокопытное"; }
        }

        // Переопределение метода изменения информации
        public override void UpdateAnimal(string name, int age, string food)
        {
            Name = name;
            Age = age;
            Food = food;
        }
    }
}