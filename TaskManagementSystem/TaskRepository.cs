namespace TodoApp
{
    public class TaskRepository
    {
        private List<Task> _tasks;
        private int _nextId;

        public TaskRepository()
        {
            _tasks = new List<Task>();
            _nextId = 1;
        }

        public void Add(Task t)
        {   
            t.Id = _nextId++;
            _tasks.Add(t);            
        }

        public List<Task> GetAll()
        {
            return new List<Task>(_tasks);
        }

        public Task GetById(int id)
        {
            return _tasks.FirstOrDefault(taskId => taskId.Id == id);
        }

        public void Update(Task t)
        {
            Task task = GetById(t.Id);
            if (task != null)
            {
                task.Id = t.Id;
                task.Title = t.Title;
                task.Description = t.Description;
                task.DueDate = t.DueDate;
                task.IsCompleted = t.IsCompleted;
                task.Type = t.Type;
            }
        }

        public bool Delete(int id)
        {
            Task task = GetById(id);
            if (task == null) return false;
            _tasks.Remove(task);
            return true;
        }
    }
}