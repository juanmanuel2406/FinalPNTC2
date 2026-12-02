namespace api.models.Responses;

public class GeneralResponse<T>
{
    public bool Estado { get; set; }
    public int Codigo { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public T? Dato { get; set; }
}
