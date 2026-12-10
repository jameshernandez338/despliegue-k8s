using Despliegue.Application.Interfaces;

namespace Despliegue.Application.Services;

public class KubernetesService : DatoCuriosoServiceBase, IKubernetesService
{
    //protected override IReadOnlyList<string> Datos { get; } =
    //[
    //    "Dato 1: Kubernetes significa 'timonel' en griego y fue creado por Google, basado en su sistema interno Borg.",
    //    "Dato 2: La abreviatura K8s viene de que hay 8 letras entre la 'K' y la 's' de Kubernetes.",
    //    "Dato 3: El logo de Kubernetes es un timón de siete radios, en honor al nombre original del proyecto 'Seven of Nine'."
    //];

    protected override IReadOnlyList<string> Datos { get; } =
    [
        "Dato 1: Kubernetes Esto es una prueba 1.",
        "Dato 2: Kubernetes Esto es una prueba 2.",
        "Dato 3: Kubernetes Esto es una prueba 3."
    ];
}
