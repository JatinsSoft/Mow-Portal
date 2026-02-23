namespace MealsOnWheels.SPA.OperationResult
{
    public sealed class ServiceOperationResult<T>
    {
        public T? Payload { get; set; }
        public string? Error { get; set; }
        public bool Success { get; set; }
        public string? SuccessMessage { get; set; } = string.Empty;
    }

    public sealed class ServiceOperationPaginatedResult<T, P>
    {
        public T? Payload { get; set; }
        public P? Pagination { get; set; }
        public string? Error { get; set; }
        public bool Success { get; set; }
        public string? SuccessMessage { get; set; } = string.Empty;
    }
}