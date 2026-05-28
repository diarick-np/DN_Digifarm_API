namespace DN_Digifarm_API.Entities
{
    public class GlobalResponse<T>
    {
        public T? Data { get; set; }
        public string? Error { get; set; }
    }
}
