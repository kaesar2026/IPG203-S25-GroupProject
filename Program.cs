using System;
using IPG203.Models;
using IPG203.Services;

namespace IPG203
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Software Development Ops (OOP) Task Management System ===\n");

            // 1. تجربة الفئة الثابتة (Static Class) للتحقق من البيانات
            string testTitle = "Building the User Interface";
            if (!DataValidator.IsValidTitle(testTitle))
            {
                Console.WriteLine("Error: Invalid task address!");
                return; // إيقاف التنفيذ إذا كانت البيانات خاطئة
            }

            // 2. إنشاء كائنات من الفئات المشتقة المختلفة
            BugFixTask bugTask = new BugFixTask("Fixed a shopping cart error", "Customer unable to complete checkout");
            FeatureTask featureTask = new FeatureTask("Added a multi-tenant system", "Separated databases for each merchant");
            SecurityTask securityTask = new SecurityTask("Enabled Cloudflare", "Protected domains from DDoS attacks");

            // 3. إنشاء مدير المهام
            TaskManager manager = new TaskManager();

            // 4. الاشتراك في الحدث
            // نربط الحدث بدالة قمنا بكتابتها بالأسفل لتقوم بطباعة الإشعار
            manager.OnTaskCompleted += Manager_OnTaskCompleted;

            // إضافة المهام للمدير
            manager.AddTask(bugTask);
            manager.AddTask(featureTask);
            manager.AddTask(securityTask);

            // 5. استدعاء الدالة التي تظهر تعدد الأشكال
            manager.ProcessAllTasks();

            // 6. تجربة الخاصية الثابتة لمعرفة إجمالي المهام
            Console.WriteLine($"\n[Statistics]: Total tasks created in system = {BaseTask.TotalTasksCount}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // هذه هي الدالة التي ستعمل تلقائياً عندما يُطلق الحدث من داخل TaskManager
        private static void Manager_OnTaskCompleted(string message)
        {
            // نغير لون الخط في الشاشة لتمييز الإشعارات التلقائية
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor(); // إعادة اللون الطبيعي
        }
    }
}
