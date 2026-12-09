using Despliegue.Api.Controllers;
using Despliegue.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Despliegue.Tests.Api;

public class DevOpsInformacionControllerTests
{
    private sealed class FakeServicio(string respuesta) : IKubernetesService, IArgoCdService, IHelmService
    {
        public string ObtenerDatoCurioso() => respuesta;
    }

    private static DevOpsInformacionController CrearController() => new(
        new FakeServicio("k8s-fake"),
        new FakeServicio("argocd-fake"),
        new FakeServicio("helm-fake"));

    [Fact]
    public void GetK8s_RetornaOkConDatoDelServicio()
    {
        var result = CrearController().GetK8s();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal("k8s-fake", ok.Value);
    }

    [Fact]
    public void GetArgoCd_RetornaOkConDatoDelServicio()
    {
        var result = CrearController().GetArgoCd();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal("argocd-fake", ok.Value);
    }

    [Fact]
    public void GetHelm_RetornaOkConDatoDelServicio()
    {
        var result = CrearController().GetHelm();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal("helm-fake", ok.Value);
    }
}
