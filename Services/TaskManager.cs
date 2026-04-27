using IPG203.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IPG203.Services
{
    // 1. تعريف التفويض للتبليغ عن حالة المهمة
    public delegate void TaskStatusHandler(string message);

    public class TaskManager
    {
        private List<BaseTask> _tasksList;

        // 2. تعريف الحدث باستخدام التفويض السابق
        public event TaskStatusHandler OnTaskCompleted;

        public TaskManager()
        {
            _tasksList = new List<BaseTask>();
        }

        public void AddTask(BaseTask task)
        {
            _tasksList.Add(task);
            Console.WriteLine($"[Add] The task: {task.Title} was added successfully.");
        }

        public void ProcessAllTasks()
        {
            Console.WriteLine("\n=== Start processing all tasks in the system ===");

            foreach (var task in _tasksList)
            {
                task.DisplayTaskDetails();
                Console.WriteLine($"[Task type]: {task.GetTaskType()}");

                // تنفيذ المهمة
                task.ExecuteTask();

                // 3. التحقق من شرط معالجة المهمة
                if (OnTaskCompleted != null)
                {
                    OnTaskCompleted($" [Automatic notification]: Task with ID {task.TaskId} Completed successfully!");
                }
            }

            Console.WriteLine("=================================================");
        }
    }
}
