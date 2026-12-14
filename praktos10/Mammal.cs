namespace Prakt10_Var5
{
    // Производный класс Млекопитающие
    public class Mammal : Animal
    {
        // Тип животного
        public override string AnimalType
        {
            get { return "Млекопитающее"; }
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