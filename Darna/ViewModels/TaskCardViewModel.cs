using Darna.Models;

namespace Darna.ViewModels
{
    public class TaskCardViewModel
    {
        public TaskItem Task { get; set; }
        public bool IsAdmin { get; set; }
        public string CurrentUserId { get; set; }
        public DateTime Today { get; set; }
        public bool IsLate { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsOther { get; set; }
    }
}