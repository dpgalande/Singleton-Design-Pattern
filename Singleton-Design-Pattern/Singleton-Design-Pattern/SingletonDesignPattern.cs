using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Text;

namespace Singleton_Design_Pattern
{
    public sealed class SingletonDesignPattern
    {
        static int counter = 0;
        private static SingletonDesignPattern instance = null;
        private SingletonDesignPattern()
        {
            counter++;
            Console.WriteLine("Singleton instance created. Instance count: " + counter);
        }
        public static SingletonDesignPattern GetInstance()
        {
            if (instance == null)
            {
                instance = new SingletonDesignPattern();
            }
            return instance;
        }
        public void DisplayMessage(string objectName)
        {
            Console.WriteLine("This is a Non-Singleton Design Pattern." + objectName);
        }
    }
}
