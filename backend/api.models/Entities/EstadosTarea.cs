namespace api.models.Entities;

public static class EstadosTarea
{
    public const string Pendiente = "Pendiente";
    public const string EnProgreso = "En Progreso";
    public const string Finalizada = "Finalizada";

    public static bool EsValido(string estado)
    {
        return estado == Pendiente || estado == EnProgreso || estado == Finalizada;
    }
}
