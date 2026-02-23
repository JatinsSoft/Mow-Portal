namespace MealsOnWheels.SPA.Components.Models.Client.Exception
{
    public class ExceptionResquestDto
    {
        public ExceptionResponseDto Exception { get; set; }
        public List<ExceptionItemRequestDto> ExceptionItems { get; set; }
    }
}
