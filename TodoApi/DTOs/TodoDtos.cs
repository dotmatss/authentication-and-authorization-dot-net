namespace TodoApi.DTOs
{
    public record CreateTodoRequest(string Title);
    public record UpdateTodoRequest(string Title, bool Completed);

    public record TodoResponse(
        int Id,
        string Title,
        bool Completed,
        DateTime CreatedAt
    );
}
