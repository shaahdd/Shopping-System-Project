using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping_System
{
    class Action
    {
        public string Type { get; set; }
        public string Item { get; set; }

        public Action(string type, string item)
        {
            Type = type;
            Item = item;
        }

    }

    class Cart
    {
        private List<string> items = new List<string>();

        public void Add(string item)
        {
            items.Add(item);
        }

        public bool Remove(string item)
        {
            return items.Remove(item);
        }

        public string Get(int index)
        {
            return items[index];
        }

        public int Count
        {
            get
            {
                return items.Count;
            }
        }

        public void Clear()
        {
            items.Clear();
        }

        public void PrintAll()
        {
            foreach (var item in items)
            {
                Console.WriteLine("- " + item);
            }
        }

    }

    class ShoppingSystem
    {
        private Cart cart = new Cart();
        private Stack<Action> undoStack = new Stack<Action>();

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n    Shopping System    ");
                Console.WriteLine("1. Add Item to Cart");
                Console.WriteLine("2. View Cart");
                Console.WriteLine("3. Remove Item from Cart");
                Console.WriteLine("4. Checkout");
                Console.WriteLine("5. Undo Last Action");
                Console.WriteLine("6. Exit");
                Console.Write("Choose option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        {
                            AddItem();
                            break;
                        }
                    case "2":
                        {
                            ViewCart();
                            break;
                        }
                    case "3":
                        {
                            RemoveItem();
                            break;
                        }
                    case "4":
                        {
                            Checkout();
                            break;
                        }
                    case "5":
                        {
                            Undo();
                            break;
                        }
                    case "6":
                        return;
                    default:
                        {
                            Console.WriteLine("Invalid choice");
                            break;
                        }
                }
            }
        }

        private void AddItem()
        {
            Console.Write("Enter item name: ");
            string name = Console.ReadLine();

            cart.Add(name);
            undoStack.Push(new Action("ADD", name));

            Console.WriteLine(name + " added to cart");
        }

        private void ViewCart()
        {
            Console.WriteLine("\n Cart Items ");

            if (cart.Count == 0)
            {
                Console.WriteLine("Cart is empty");
                return;
            }

            for (int i = 0; i < cart.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + cart.Get(i));
            }
        }

        private void RemoveItem()
        {
            Console.WriteLine("\n Remove Item ");

            Console.Write("Enter item name to remove: ");
            string name = Console.ReadLine();

            if (cart.Remove(name))
            {
                undoStack.Push(new Action("REMOVE", name));
                Console.WriteLine(name + " removed from cart");
            }
            else
            {
                Console.WriteLine("Item not found in cart");
            }
        }

        private void Checkout()
        {
            Console.WriteLine("\n Checkout");

            if (cart.Count == 0)
            {
                Console.WriteLine("Cart is empty.");
                return;
            }

            cart.PrintAll();

            cart.Clear();
            undoStack.Clear();

            Console.WriteLine("Checkout completed.");
        }

        private void Undo()
        {
            if (undoStack.Count == 0)
            {
                Console.WriteLine("Nothing to undo.");
                return;
            }

            Action last = undoStack.Pop();

            if (last.Type == "ADD")
            {
                cart.Remove(last.Item);
                Console.WriteLine("Undo Add: " + last.Item);
            }
            else if (last.Type == "REMOVE")
            {
                cart.Add(last.Item);
                Console.WriteLine("Undo Remove: " + last.Item);
            }
        }

    }

    class Program
    {
        static void Main()
        {
            ShoppingSystem system = new ShoppingSystem();
            system.Run();
        }
    }
}
