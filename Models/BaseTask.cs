using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IPG203.Models
{
    // فئة مجردة تطبق الواجهة ITask
    public abstract class BaseTask : ITask
    {
        // 1. التغليف (Private): جميع الحقول خاصة  
        private readonly Guid _taskId; // المعرف الفريد
        private string _title;
        private string _description;

        // حقل ثابت لعد المهام
        private static int _totalTasksCount = 0;

        // 2. التغليف (Properties): خصائص  للتحكم بالوصول 
        // خاصية للقراءة فقط للمعرف الفريد لا يمكن تعديلها بعد الإنشاء
        public Guid TaskId
        {
            get { return _taskId; }
        }

        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        // خاصية ثابتة (Static Property) لحساب عدد العناصر المهام الإجمالية 
        public static int TotalTasksCount
        {
            get { return _totalTasksCount; }
        }

        // مشيد الفئة (Constructor)
        public BaseTask(string title, string description)
        {
            _taskId = Guid.NewGuid(); // توليد معرف فريد عشوائي تلقائياً
            _title = title;
            _description = description;

            _totalTasksCount++; // زيادة العداد مع كل مهمة جديدة
        }

        // 3. دالة مجردة واحدة
        public abstract string GetTaskType();

        // 4. تطبيق دوال الواجهة ITask
        public abstract void ExecuteTask(); // تركناها مجردة ليتم إعادة تعريفها في الفئات الموروثة

        public virtual void DisplayTaskDetails()
        {
            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine($"[Task ID]: {TaskId}");
            Console.WriteLine($"[Title]: {Title}");
            Console.WriteLine($"[Description]: {Description}");
        }
    }
    
}
