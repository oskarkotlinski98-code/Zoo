namespace Zoo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal animal1 = new Animal("Taiga", "Tiger", "meat");
            Console.WriteLine($"{animal1.GetSpecies()}");
            List<Animal> listOfAnimals = new List<Animal>
            {
                new Animal("big boy","elephant","herbivore"),
                new Animal("Chonker", "Rhino","herbivore"),
                new Animal("birdo", "Falcon","meeaat")
            };

            foreach(Animal a in listOfAnimals)
            {
                Console.WriteLine($"Name:{a.Name} Species:{a.GetSpecies()} Diet: {a.Diet}");
            }
        }
    }
}
