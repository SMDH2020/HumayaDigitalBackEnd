using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Generales.Modelos.Perfiles_Usuarios
{
    public class mdl_Asignar_Perfil_Usuario
    {
        public int usuario { get; set; }           
        public int idperfil { get; set; }
        public int createuser { get; set; } = 1;
    }
}
