using Despliegue.Application.Interfaces;

namespace Despliegue.Application.Services;

public abstract class DatoCuriosoServiceBase : IDatoCuriosoService
{
    protected abstract IReadOnlyList<string> Datos { get; }

    public string ObtenerDatoCurioso() => Datos[Random.Shared.Next(Datos.Count)];
}
