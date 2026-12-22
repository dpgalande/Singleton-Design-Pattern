using Singleton_Design_Pattern;

Console.WriteLine("NonSingleton Design Pattern Example!");
NonSingletonDesignPattern object1 = new NonSingletonDesignPattern();
object1.DisplayMessage("Object 1");
NonSingletonDesignPattern object2 = new NonSingletonDesignPattern();
object2.DisplayMessage("Object 2");

Console.WriteLine("\n");
Console.WriteLine("\n");
Console.WriteLine("\n");

Console.WriteLine("Singleton Design Pattern Example!");
SingletonDesignPattern obj1 =  SingletonDesignPattern.GetInstance();
obj1.DisplayMessage("Obj 1");
SingletonDesignPattern obj2 = SingletonDesignPattern.GetInstance();
obj2.DisplayMessage("Obj 2");

Console.WriteLine("\n");
Console.WriteLine("\n");
Console.WriteLine("\n");
