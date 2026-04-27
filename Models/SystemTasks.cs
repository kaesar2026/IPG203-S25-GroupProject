using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IPG203.Models
{
    // 1. الفئة الأولى: مهمة إصلاح الأخطاء 
    public class BugFixTask : BaseTask
    {
        public BugFixTask(string title, string description) : base(title, description) { }

        // إعادة تعريف الدوال بطريقة خاصة (Polymorphism) 
        public override string GetTaskType()
        {
            return "Bug Fix";
        }

        public override void ExecuteTask()
        {
            Console.WriteLine($"[Executing] Code checking and file cleanup for task: {Title}");
        }
    }

    // 2. الفئة الثانية: مهمة تطوير ميزة جديدة
    public class FeatureTask : BaseTask
    {
        public FeatureTask(string title, string description) : base(title, description) { }

        public override string GetTaskType()
        {
            return "New Feature";
        }

        public override void ExecuteTask()
        {
            Console.WriteLine($"[In progress] Building the API/MVC framework for the task: {Title}");
        }
    }

    // 3. الفئة الثالثة: مهمة حماية وبنية تحتية 
    public class SecurityTask : BaseTask
    {
        public SecurityTask(string title, string description) : base(title, description) { }

        public override string GetTaskType()
        {
            return "Security & Infrastructure";
        }

        public override void ExecuteTask()
        {
            Console.WriteLine($"[Executing] Setting up firewalls and surveillance for task: {Title}");
        }
    }
}
