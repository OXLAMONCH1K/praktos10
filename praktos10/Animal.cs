namespace Prakt10_Var5
{
    // Абстрактный базовый класс Животное
    public abstract class Animal
    {
        // Кличка животного
        public string Name { get; set; }
        // Возраст животного
        public int Age { get; set; }
        // Чем питается
        public string Food { get; set; }
        // Тип животного (реализуется в производных классах)
        public abstract string AnimalType { get; }
       
        public abstract void UpdateAnimal(string name, int age, string food);
        public override string ToString()
        {
            return $"{AnimalType}: {Name}, возраст: {Age} лет, питание: {Food}";
        }
    }
}