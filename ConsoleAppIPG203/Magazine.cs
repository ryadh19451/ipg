using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppIPG203
{
    // فئة المجلة - ترث من الفئة المجردة
    public class Magazine : LibraryItemBase
    {
        private int _issueNumber;

        public Magazine(int id, string title, int issueNumber)
            : base(id, title)
        {
            _issueNumber = issueNumber;
        }

        public int IssueNumber => _issueNumber; // خاصية للقراءة فقط

        protected override string GetDetails()
        {
            return $"Magazine - ID: {Id}, Title: {Title}, Issue No: {IssueNumber}, Available: {IsAvailable}";
        }

        public override bool Borrow()
        {
            var result = base.Borrow();
            if (result)
            {
                // منطق مخصص للمجلات
            }
            return result;
        }
    }
}
