using System;
using System.Collections.Generic;
using System.Text;

namespace project_generator
{
    /// <summary>
    /// Handles displaying a console menu to the user.
    /// </summary>
    internal static class Menu
    {
        public static Action? DisplayMenu(string prompt, params MenuItem[] menuItems)
        {
            int choice = -1;
            while(choice < 0 || choice > menuItems.Length)
            {
                Console.WriteLine(prompt);
                // Write all possible choices
                for(int i = 0; i < menuItems.Length; i++)
                {
                    Console.WriteLine($"({(i + 1)}): {menuItems[i].name}");

                }
                Console.WriteLine("(0): Exit");
                Console.Write("Choice: ");

                string? inputString = Console.ReadLine();
                if (Int32.TryParse(inputString, out choice) && choice >= 0 && choice <= menuItems.Length)
                {
                    break;
                }
                Console.WriteLine("Invalid Choice.");
                choice = -1;
            }
            if (choice == 0)
            {
                return null;
            }
            return menuItems[choice - 1].menuAction;
        }
    }

    internal struct MenuItem
    {
        public string name;
        public Action menuAction;

        public MenuItem(string name, Action menuAction)
        {
            this.name = name;
            this.menuAction = menuAction;
        }
    }
}
