using Despliegue.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Despliegue.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DevOpsInformacionController(
        IKubernetesService kubernetes,
        IArgoCdService argoCd,
        IHelmService helm) : ControllerBase
    {
        [HttpGet("k8s")]
        public ActionResult<string> GetK8s() => Ok(kubernetes.ObtenerDatoCurioso());

        [HttpGet("argocd")]
        public ActionResult<string> GetArgoCd() => Ok(argoCd.ObtenerDatoCurioso());

        [HttpGet("helm")]
        public ActionResult<string> GetHelm() => Ok(helm.ObtenerDatoCurioso());
    }
}
