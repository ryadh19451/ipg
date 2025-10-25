using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppIPG203
{
    // فئة المكتبة التي تحتوي على قائمة من الكائنات المشتقة لإظهار تعدد الأشكال
    public class Library
    {
        // ... الحقول الخاصة
        private List<LibraryItemBase> _items = new List<LibraryItemBase>();

        // خاصية ساكنة لحساب إجمالي عدد العناصر
        private static int _totalItems = 0;
        public static int TotalItems { get { return _totalItems; } private set { _totalItems = value; } }

        // حدث يُطلق عند تغيير حالة أي عنصر
        public event ItemStatusChangedDelegate ItemStatusChanged;

        // دالة لإضافة عنصر إلى المكتبة
        public void AddItem(LibraryItemBase item)
        {
            if (item == null) return;
            _items.Add(item);
            TotalItems = _items.Count; // تحديث الخاصية الساكنة
            // إعلام المشتركين بعملية الإضافة
            ItemStatusChanged?.Invoke(this, $"Item added: {item.Title} (ID: {item.Id})");
        }

        // دالة لعرض جميع العناصر
        public void DisplayItems()
        {
            foreach (var item in _items)
            {
                item.DisplayInfo(); // تعدد الأشكال: تستدعى الدالة المناسبة لكل نوع
            }
        }

        // دالة للبحث عن عنصر
        public LibraryItemBase SearchItem(string title)
        {
            return _items.Find(item => string.Equals(item.Title, title, StringComparison.OrdinalIgnoreCase));
        }

        // دالة لاستعارة عنصر
        public void BorrowItem(LibraryItemBase item)
        {
            if (item == null)
            {
                ItemStatusChanged?.Invoke(this, "Item not found to borrow.");
                return;
            }

            if (item.Borrow())
            {
                ItemStatusChanged?.Invoke(this, $"'{item.Title}' borrowed successfully.");
            }
            else
            {
                ItemStatusChanged?.Invoke(this, $"Item '{item.Title}' is not available for borrowing.");
            }
        }

        // دالة لإرجاع عنصر
        public void ReturnItem(LibraryItemBase item)
        {
            if (item == null)
            {
                ItemStatusChanged?.Invoke(this, "Item not found to return.");
                return;
            }

            if (item.Return())
            {
                ItemStatusChanged?.Invoke(this, $"'{item.Title}' returned successfully.");
            }
            else
            {
                ItemStatusChanged?.Invoke(this, $"Item '{item.Title}' was not borrowed.");
            }
        }
    }

}
