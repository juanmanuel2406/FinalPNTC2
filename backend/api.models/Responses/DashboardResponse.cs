namespace api.models.Responses;

public class DashboardResponse
{
    public int TotalTareas { get; set; }
    public int Pendientes { get; set; }
    public int EnProgreso { get; set; }
    public int Finalizadas { get; set; }
    public UsuarioDestacadoResponse? UsuarioConMasTareas { get; set; }
}

public class UsuarioDestacadoResponse
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int CantidadTareas { get; set; }
}
