using System;
using System.Collections.Generic;

namespace ConsoleAppIPG203
{
    // تعريف تفويض يستخدم للتبليغ عن تغيّر الحالة
    public delegate void ItemStatusChangedDelegate(object sender, string message);
    internal class Program
    {
        static void Main(string[] args)
        {
            var library = new Library(); // إنشاء مكتبة جديدة

            // الاشتراك في الحدث لعرض الرسائل
            library.ItemStatusChanged += OnItemStatusChanged;

            // حلقة لعرض الخيارات
            while (true)
            {
                Console.WriteLine("\nLibrary Management System");
                Console.WriteLine("1. Add Item");
                Console.WriteLine("2. Display Items");
                Console.WriteLine("3. Search Item");
                Console.WriteLine("4. Borrow Item");
                Console.WriteLine("5. Return Item");
                Console.WriteLine("6. Calculate Fine");
                Console.WriteLine("7. Show Total Items (Static Property)");
                Console.WriteLine("8. Exit");
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddItemToLibrary(library);
                        break;
                    case "2":
                        library.DisplayItems();
                        break;
                    case "3":
                        SearchLibraryItem(library);
                        break;
                    case "4":
                        BorrowLibraryItem(library);
                        break;
                    case "5":
                        ReturnLibraryItem(library);
                        break;
                    case "6":
                        CalculateFine();
                        break;
                    case "7":
                        Console.WriteLine($"Total items in library: {Library.TotalItems}");
                        break;
                    case "8":
                        Console.WriteLine("Exiting the program...");
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        // معالج الحدث لعرض الرسائل
        private static void OnItemStatusChanged(object sender, string message)
        {
            Console.WriteLine(message);
        }

        // دالة لإضافة عنصر إلى المكتبة
        static void AddItemToLibrary(Library library)
        {
            Console.WriteLine("\nChoose the type of item to add:");
            Console.WriteLine("1. Book");
            Console.WriteLine("2. CD");
            Console.WriteLine("3. Magazine");
            Console.Write("Your choice: ");
            string itemType = Console.ReadLine();

            Console.Write("Enter ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID format.");
                return;
            }

            Console.Write("Enter Title: ");
            string title = Console.ReadLine();

            switch (itemType)
            {
                case "1":
                    Console.Write("Enter Author: ");
                    string author = Console.ReadLine();
                    var book = new Book(id, title, author);
                    library.AddItem(book);
                    break;
                case "2":
                    Console.Write("Enter Artist: ");
                    string artist = Console.ReadLine();
                    var cd = new CD(id, title, artist);
                    library.AddItem(cd);
                    break;
                case "3":
                    Console.Write("Enter Issue Number: ");
                    if (!int.TryParse(Console.ReadLine(), out int issueNumber))
                    {
                        Console.WriteLine("Invalid issue number format.");
                        return;
                    }
                    var magazine = new Magazine(id, title, issueNumber);
                    library.AddItem(magazine);
                    break;
                default:
                    Console.WriteLine("Invalid item type.");
                    break;
            }
        }

        // دالة للبحث عن عنصر
        static void SearchLibraryItem(Library library)
        {
            Console.Write("Enter the title of the item to search: ");
            string title = Console.ReadLine();
            var item = library.SearchItem(title);
            if (item != null)
            {
                item.DisplayInfo();
            }
            else
            {
                Console.WriteLine("Item not found.");
            }
        }

        // دالة لاستعارة عنصر
        static void BorrowLibraryItem(Library library)
        {
            Console.Write("Enter the title of the item to borrow: ");
            string title = Console.ReadLine();
            var item = library.SearchItem(title);
            if (item != null)
            {
                library.BorrowItem(item);
            }
            else
            {
                Console.WriteLine("Item not found.");
            }
        }

        // دالة لإرجاع عنصر
        static void ReturnLibraryItem(Library library)
        {
            Console.Write("Enter the title of the item to return: ");
            string title = Console.ReadLine();
            var item = library.SearchItem(title);
            if (item != null)
            {
                library.ReturnItem(item);
            }
            else
            {
                Console.WriteLine("Item not found.");
            }
        }

        // دالة لحساب الغرامة
        static void CalculateFine()
        {
            Console.Write("Enter the due date (yyyy-mm-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime dueDate))
            {
                Console.WriteLine("Invalid date format.");
                return;
            }

            Console.Write("Enter the return date (yyyy-mm-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime returnDate))
            {
                Console.WriteLine("Invalid date format.");
                return;
            }

            double fine = Validator.CalculateFine(returnDate, dueDate);
            Console.WriteLine($"Fine for delay: {fine} units.");
        }
    }
}

