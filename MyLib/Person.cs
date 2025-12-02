namespace MyLib
{
    public class Person
    {
        public string Name { get; set; }

        public Person(string name)
        {
            this.Name = name;
        }

        static public void SayHello()
        {
            Console.WriteLine("Hello world!");
        }
    }
}
