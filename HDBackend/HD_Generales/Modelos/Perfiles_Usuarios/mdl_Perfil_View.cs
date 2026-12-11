using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Generales.Modelos.Perfiles_Usuarios
{
    public class mdl_Perfil_View
    {
        public int idperfil { get; set; }
        public string? perfil { get; set; }
        public bool? estatus { get; set; }
        public IEnumerable<mdl_Perfil_Rol> roles { get; set; }
        public IEnumerable<mdl_Perfil_Sucursal> sucursales { get; set; }
        public IEnumerable<mdl_Perfil_Departamento> departamentos { get; set; }
        public IEnumerable<mdl_Perfil_Pantalla> pantallas { get; set; }
    }
}
