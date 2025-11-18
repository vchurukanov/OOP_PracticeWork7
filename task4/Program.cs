using System;
using System.Collections;
using System.Collections.Generic;

namespace Project4_GenericListPerson
{
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public override string ToString() => $"{Name}, {Age} років";
    }

    public class GenericList<T> where T : Person
    {
        private class Node
        {
            public Node Next;
            public T Data;

            public Node(T data)
            {
                Data = data;
                Next = null;
            }
        }

        private Node head;

        public void AddHead(T item)
        {
            Node node = new Node(item);
            node.Next = head;
            head = node;
        }

        public IEnumerator<T> GetEnumerator()
        {
            Node current = head;
            while (current != null)
            {
                yield return current.Data;
                current = current.Next;
            }
        }

        public T FindByName(string name)
        {
            Node current = head;
            while (current != null)
            {
                if (current.Data.Name == name)
                    return current.Data;
                current = current.Next;
            }
            return null;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            GenericList<Person> people = new GenericList<Person>();

            people.AddHead(new Person("Олена", 25));
            people.AddHead(new Person("Андрій", 30));
            people.AddHead(new Person("Марія", 40));

            Console.WriteLine("Список персон:");
            foreach (var p in people)
                Console.WriteLine(p);

            Console.WriteLine("\nПошук за ім'ям 'Марія':");
            Console.WriteLine(people.FindByName("Марія"));

            Console.ReadKey();
        }
    }
}
