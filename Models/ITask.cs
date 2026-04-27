using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IPG203.Models
{
    internal interface ITask
    {
        // عمليات مجردة أساسية يجب أن تتوفر في أي مهمة
        void ExecuteTask();
        void DisplayTaskDetails();
    }
}
