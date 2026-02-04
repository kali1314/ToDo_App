using System.Reflection;

namespace TodoApp
{
    public class TaskService
    {
        private TaskRepository _repository;
        public TaskService (TaskRepository repository)
        {   
            _repository = repository;
        }

        public void AddTask(string title, string description, DateTime dueDate, TaskType type)
        {
            Task task = new Task()
            {
                Title = title,
                Description = description,
                DueDate = dueDate,
                Type = type,
                IsCompleted = false
            };

            _repository.Add(task);
        }

        public List<Task> GetAllTasks()
        {
            return _repository.GetAll();
        }

        public bool MarkTaskAsComplete(int id)
        {
            Task task = _repository.GetById(id);

            if (task == null) return false;

            task.IsCompleted = true;

            _repository.Update(task);
            return true;
        }

        public bool DeleteTask(int id)
        {
            return _repository.Delete(id);
        }

        public List<Task> GetTaskByStatus(bool isCompleted)
        {
            return _repository.GetAll().Where(t => t.IsCompleted == isCompleted).ToList();
        }

         public List<Task> GetTaskByType(TaskType taskType)
        {
            return _repository.GetAll().Where(t => t.Type == taskType).ToList();
        }
    }
}