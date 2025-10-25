using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppIPG203
{
    // فئة السي دي - ترث من الفئة المجردة
    public class CD : LibraryItemBase
    {
        private string _artist;

        public CD(int id, string title, string artist)
            : base(id, title)
        {
            _artist = artist;
        }

        public string Artist => _artist; // خاصية للقراءة فقط

        protected override string GetDetails()
        {
            return $"CD - ID: {Id}, Title: {Title}, Artist: {Artist}, Available: {IsAvailable}";
        }

        public override bool Borrow()
        {
            var result = base.Borrow();
            if (result)
            {
                // سلوك مخصص عند استعارة سي دي
            }
            return result;
        }
    }
}
