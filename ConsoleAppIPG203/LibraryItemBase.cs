using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppIPG203
{
    // فئة مجردة تطبق الواجهة وتضم خصائص مشتركة
    public abstract class LibraryItemBase : ILibraryItemOperations
    {
        // ... الحقول الخاصة للتغليف
        private readonly int _id; // معرف لا يمكن تغييره بعد الإنشاء
        private string _title;
        private bool _isAvailable;

        // مُنشئ الفئة المجردة
        protected LibraryItemBase(int id, string title)
        {
            if (!Validator.ValidateId(id))
                throw new ArgumentException("Invalid ID");

            _id = id;
            _title = title;
            _isAvailable = true; // القيمة تُضبط داخلياً
        }

        // خاصية للمعرف للقراءة فقط (لا يمكن تعديلها بعد الإنشاء)
        public int Id => _id;

        // خاصية العنوان مع تحكم بالوصول
        public string Title
        {
            get { return _title; }
            private set { _title = value; }
        }

        // خاصية لتحديد التوفر للقراءة فقط، ويتم ضبطها داخلياً عبر دوال
        public bool IsAvailable
        {
            get { return _isAvailable; }
            protected set { _isAvailable = value; }
        }

        // دالة مجردة لكل فئة مشتقة لتعطي تفاصيل إضافية
        protected abstract string GetDetails();

        // تنفيذ مشترك لعرض المعلومات يعتمد على الدالة المجردة
        public void DisplayInfo()
        {
            Console.WriteLine(GetDetails());
        }

        // دوال افتراضية للاستعارة والإرجاع يمكن إعادة تعريفها في الفئات الفرعية
        public virtual bool Borrow()
        {
            if (!IsAvailable)
                return false;
            IsAvailable = false;
            return true;
        }

        public virtual bool Return()
        {
            if (IsAvailable)
                return false;
            IsAvailable = true;
            return true;
        }
    }
}
