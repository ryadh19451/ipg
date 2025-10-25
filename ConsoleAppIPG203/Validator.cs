using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppIPG203
{
    // فئة ساكنة تحتوي على دوال للتحقق من صحة البيانات
    public static class Validator
    {
        // التحقق من أن المعرف موجب
        public static bool ValidateId(int id)
        {
            return id > 0;
        }

        // التحقق من أن التاريخ صالح (يمكن التوسع لاحقاً)
        public static bool ValidateDate(DateTime date)
        {
            return date > DateTime.MinValue;
        }

        // دالة لحساب الغرامة
        public static double CalculateFine(DateTime returnDate, DateTime dueDate)
        {
            if (!ValidateDate(returnDate) || !ValidateDate(dueDate))
                return 0;

            if (returnDate > dueDate)
            {
                var delay = (returnDate - dueDate).Days;
                return delay * 0.5; // غرامة لكل يوم تأخير
            }
            return 0;
        }
    }
}
