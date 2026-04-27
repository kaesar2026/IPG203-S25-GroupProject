using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IPG203.Models
{
    // فئة ثابتة لا يمكن أخذ كائنات منها 
    public static class DataValidator
    {
        // دالة ثابتة للتحقق من صحة عنوان المهمة 
        public static bool IsValidTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title) || title.Length < 3)
            {
                return false;
            }
            return true;
        }

        // دالة ثابتة للتحقق من الوصف
        public static bool IsValidDescription(string description)
        {
            return !string.IsNullOrWhiteSpace(description);
        }
    }
}
