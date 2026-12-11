using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Generales.Modelos.Perfiles_Usuarios
{
    public class mdl_Guardar_Perfil
    {
        public int? idperfil { get; set; }          // null = crear; con valor = editar
        public string perfil { get; set; }
        public string? roles { get; set; }          // JSON: ["ADM1","VEND"]   (null = no tocar; "[]" = quitar todo)
        public string? pantallas { get; set; }      // JSON: [10,11,15]
        public string? sucursales { get; set; }     // JSON: [1,2,11]
        public string? departamentos { get; set; }  // JSON: [1,2,3]
        public bool estatus { get; set; }
        public int usuario { get; set; }            
        public bool resincronizar { get; set; } = true;
    }
}
