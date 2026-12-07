namespace Course_Management_System.Repositories
{

    // Groups the task repository and database save operation.
    public interface IUnitOfWork
    {
        ITaskItemRepository TaskItems { get; }
        Task SaveAsync();
    }
}