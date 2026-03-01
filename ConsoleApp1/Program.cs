using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        class People
        {
            private string surname;
            private string number;
            public string Surname { get { return surname; } set { surname = value; } }
            public string Number { get { return number; } set { number = value; } }
            public People(string srn, string nbr)
            {
                if (Surname != srn)
                {
                    Surname = srn;
                }
                else
                {
                    Console.WriteLine("другую фам");
                }

                Number = nbr;
            }
            public void Info()
            {
                Console.WriteLine($"{surname} {number}");
            }
        }
        class Page
        {
            private char pageName;
            private List<People> peoples;
            public char PageName
            {
                get
                {
                    return pageName;
                }
                set
                {
                    pageName = value;
                }
            }
            public List<People> Peoples
            {
                get
                {
                    return peoples;
                }
                set
                {
                    peoples = value;
                }
            }
            public void AddPeople(People pers)
            {
                Peoples.Add(pers);
            }
            public People FindPeople(string surname)
            {
                foreach (var p in Peoples)
                {
                    if (p.Surname == surname)
                    {
                        return p; 
                    }
                }
                return null;  
            }
            public Page(char pn)
            {
                PageName = pn;
                Peoples = new List<People>();
            }

            public void Info()
            {
                Console.WriteLine($"\nСтраница {pageName}:");
                if (peoples.Count == 0)
                {
                    Console.WriteLine("  Нет контактов");
                }
                else
                {
                    foreach (var p in peoples)
                    {
                        Console.Write("  ");
                        p.Info();
                    }
                }
            }
        }
        class Book
        {
            private List<Page> pages;

            public List<Page> Pages
            {
                get { return pages; }
                set { pages = value; }
            }
            public Book()
            {
                pages = new List<Page>();
                for (char c = 'A'; c <= 'Z'; c++)
                {
                    pages.Add(new Page(c));
                }
            }
            public Page FindPage(char letter)
            {
                foreach (var page in Pages)
                {
                    if (page.PageName == char.ToUpper(letter))
                    {
                        return page;
                    }
                }
                return null;
            }
            public string Search(string name)
            {
                char firstLetter = char.ToUpper(name[0]);
                Page page = FindPage(firstLetter);
                if (page != null)
                {
                    People pers = page.FindPeople(name);
                    if (pers != null)
                    {
                        return pers.Number;
                    }
                }
                return null;
            
        }
            public void AddPeople(People pers)
            {
                char firstLetter = char.ToUpper(pers.Surname[0]);
                Page rightPage = null;
                foreach (var page in pages)
                {
                    if (page.PageName == firstLetter)
                    {
                        rightPage = page;
                        break;
                    }
                }
                foreach (var page in pages)
                {
                    foreach (var p in page.Peoples)
                    {
                        if (p.Surname == pers.Surname)
                        {
                            Console.WriteLine($"Ошибка: {pers.Surname} уже есть в книжке");
                            return;
                        }
                    }
                }
                rightPage.AddPeople(pers);
            }
            public void Info()
            {
                Console.WriteLine("\n=== ВСЯ ЗАПИСНАЯ КНИЖКА ===");
                foreach (var page in pages)
                {
                    page.Info();
                }
            } 
        }


        static void Main(string[] args)
        {
            Book book = new Book();

            
            book.AddPeople(new People("Smith", "555-0101"));
            book.AddPeople(new People("Smitsh", "555-0101"));
            book.AddPeople(new People("Johnson", "555-0102"));
            book.AddPeople(new People("Williams", "555-0103"));
            book.AddPeople(new People("Brown", "555-0104"));
            book.AddPeople(new People("slava", "555-1486"));

            while (true)
            {
              
                Console.WriteLine("1 все контакты\n2 поиск контакта\n");
                Console.WriteLine("выберите ");
                int i;
                while(!int.TryParse(Console.ReadLine(),out i)  || i < 1 || i > 2)
                {
                    Console.WriteLine("введите цифру ");
                }
                switch (i)
                {
                    case 1:
                        Console.Clear();
                        book.Info();

                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case 2:
                        Console.WriteLine("Напишите фамилию");
                        Console.Clear();
                        string s=book.Search(Console.ReadLine());
                        Console.WriteLine(s);
                        Console.ReadKey();
                        Console.Clear();
                        break;
                }
            }  
        }
    } 
}

