using HD.Generales.Consultas;
using HD.Generales.Modelos.Perfiles_Usuarios;
using HD.Security;
using HD_Helpers.Consultas;
using Microsoft.AspNetCore.Mvc;

namespace HD.Endpoints.Controllers.Generales
{
    public class PerfilesUsuariosController : MyBase
    {
        private readonly IConfiguration Configuracion;
        private readonly ISesion Sesion;
        public PerfilesUsuariosController(IConfiguration configuration, ISesion sesion)
        {
            Configuracion = configuration;
            Sesion = sesion;
        }

        [HttpGet]
        [Route("/api/[controller]/[action]")]
        public async Task<ActionResult> Listado()
        {
            string CadenaConexion = Configuracion["ConnectionStrings:Servicio"];
            AD_Perfiles_Usuario datos = new AD_Perfiles_Usuario(CadenaConexion);
            var result = await datos.Listado_Perfiles();
            return Ok(result);
        }

        // Opciones y accesos de un perfil. idperfil = 0 devuelve todo sin marcar (perfil nuevo)
        [HttpGet]
        [Route("/api/[controller]/[action]")]
        public async Task<ActionResult> Info(int idperfil)
        {
            string CadenaConexion = Configuracion["ConnectionStrings:Servicio"];
            AD_Perfiles_Usuario datos = new AD_Perfiles_Usuario(CadenaConexion);
            var result = await datos.Info_Perfil(idperfil);
            return Ok(result);
        }

        // Crea (idperfil null) o edita (idperfil con valor) un perfil
        [HttpPost]
        [Route("/api/[controller]/[action]")]
        public async Task<ActionResult> Guardar(mdl_Guardar_Perfil mdl)
        {
            string CadenaConexion = Configuracion["ConnectionStrings:Servicio"];
            AD_Perfiles_Usuario datos = new AD_Perfiles_Usuario(CadenaConexion);
            mdl.usuario = int.Parse(Sesion.usuario());
            var result = await datos.Guardar_Perfil(mdl);
            return Ok(result);
        }

        // Asigna un perfil a un usuario y le aplica sus permisos
        [HttpPost]
        [Route("/api/[controller]/[action]")]
        public async Task<ActionResult> Asignar(mdl_Asignar_Perfil_Usuario mdl)
        {
            string CadenaConexion = Configuracion["ConnectionStrings:Servicio"];
            AD_Perfiles_Usuario datos = new AD_Perfiles_Usuario(CadenaConexion);
            mdl.createuser = int.Parse(Sesion.usuario());
            await datos.Asignar_Perfil_Usuario(mdl);
            return Ok();
        }

        [HttpGet]
        [Route("/api/[controller]/[action]")]
        public async Task<ActionResult> PerfilUsuario(int usuario)
        {
            string CadenaConexion = Configuracion["ConnectionStrings:Servicio"];
            AD_Perfiles_Usuario datos = new AD_Perfiles_Usuario(CadenaConexion);
            var result = await datos.Get_Perfil_Usuario(usuario);
            return Ok(result);
        }
    }
}
