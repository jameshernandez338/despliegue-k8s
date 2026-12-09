using Despliegue.Application.Interfaces;

namespace Despliegue.Application.Services;

public class HelmService : DatoCuriosoServiceBase, IHelmService
{
    protected override IReadOnlyList<string> Datos { get; } =
    [
        "Dato 1: Helm es el 'gestor de paquetes de Kubernetes' y sus paquetes se llaman charts, un juego de palabras náutico.",
        "Dato 2: Helm significa 'timón' en inglés, igual que la idea de Kubernetes de dirigir el barco.",
        "Dato 3: Desde Helm 3 desapareció Tiller, el componente del lado del servidor, mejorando la seguridad."
    ];
}
