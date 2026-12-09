using Despliegue.Application.Interfaces;

namespace Despliegue.Application.Services;

public class ArgoCdService : DatoCuriosoServiceBase, IArgoCdService
{
    protected override IReadOnlyList<string> Datos { get; } =
    [
        "Dato 1: Argo CD implementa GitOps: el repositorio Git es la única fuente de verdad del estado deseado.",
        "Dato 2: Argo CD es un proyecto graduado de la CNCF y nació en Applatix, luego adquirida por Intuit.",
        "Dato 3: Argo CD compara continuamente el estado en vivo del clúster con Git y puede autocorregir el 'drift'."
    ];
}
