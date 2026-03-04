namespace Afmis.Application.Common.Dtos;

public class ResponseDto<T>
{
    public string Id { get; set; }
    public string Message { get; set; }
    public bool Success { get; set; }
    public T Data { get; set; }
}