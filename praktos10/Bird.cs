using praktos10;
using System.Windows.Controls;
using System.Xml.Linq;

namespace Prakt10_Var5
{
    // Производный класс Птицы
    public class Bird : Animal
    {
        // Тип животного
        public override string AnimalType
        {
            get { return "Птица"; }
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