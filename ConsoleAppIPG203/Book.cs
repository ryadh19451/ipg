using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppIPG203
{
    // فئة الكتاب - ترث من الفئة المجردة
    public class Book : LibraryItemBase
    {
        private string _author; // حقل خاص

        public Book(int id, string title, string author)
            : base(id, title)
        {
            _author = author;
        }

        // خاصية للقراءة فقط للمؤلف
        public string Author => _author;

        // إعادة تعريف الدالة المجرّدة لتقديم تفاصيل خاصة بالكتاب (تعدد الأشكال)
        protected override string GetDetails()
        {
            return $"Book - ID: {Id}, Title: {Title}, Author: {Author}, Available: {IsAvailable}";
        }

        // إعادة تعريف الاستعارة لإظهار سلوك مخصص
        public override bool Borrow()
        {
            var result = base.Borrow();
            if (result)
            {
                // من الممكن إضافة منطق خاص بالكتب هنا
            }
            return result;
        }
    }
}
