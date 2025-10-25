using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppIPG203
{
    // واجهة تحتوي على العمليات الأساسية للعناصر المكتبية (تجريد)
    public interface ILibraryItemOperations
    {
        void DisplayInfo();
        bool Borrow();
        bool Return();
        int Id { get; }
        string Title { get; }
    }

}
