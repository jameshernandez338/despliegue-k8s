using Despliegue.Application.Interfaces;
using Despliegue.Application.Services;

namespace Despliegue.Tests.Application;

public class DatoCuriosoServiceTests
{
    public static TheoryData<string, Func<IDatoCuriosoService>> Servicios => new()
    {
        { "k8s", () => new KubernetesService() },
        { "argocd", () => new ArgoCdService() },
        { "helm", () => new HelmService() }
    };

    [Theory]
    [MemberData(nameof(Servicios))]
    public void ObtenerDatoCurioso_RetornaSiempreUnoDeTresDatos(string nombre, Func<IDatoCuriosoService> crear)
    {
        var servicio = crear();

        for (var i = 0; i < 200; i++)
        {
            var dato = servicio.ObtenerDatoCurioso();
            Assert.Matches("^Dato [123]: .+", dato);
        }
    }

    [Theory]
    [MemberData(nameof(Servicios))]
    public void ObtenerDatoCurioso_EventualmenteRetornaLosTresDatosDistintos(string nombre, Func<IDatoCuriosoService> crear)
    {
        var servicio = crear();

        var distintos = Enumerable.Range(0, 500)
            .Select(_ => servicio.ObtenerDatoCurioso())
            .Distinct()
            .ToList();

        Assert.Equal(3, distintos.Count);
        Assert.Contains(distintos, d => d.StartsWith("Dato 1"));
        Assert.Contains(distintos, d => d.StartsWith("Dato 2"));
        Assert.Contains(distintos, d => d.StartsWith("Dato 3"));
    }

    [Fact]
    public void ServiciosMencionanSuTecnologia()
    {
        Assert.Contains("Kubernetes", string.Join(' ', Muestras(new KubernetesService())));
        Assert.Contains("Argo CD", string.Join(' ', Muestras(new ArgoCdService())));
        Assert.Contains("Helm", string.Join(' ', Muestras(new HelmService())));
    }

    private static IEnumerable<string> Muestras(IDatoCuriosoService s) =>
        Enumerable.Range(0, 500).Select(_ => s.ObtenerDatoCurioso()).Distinct();
}
