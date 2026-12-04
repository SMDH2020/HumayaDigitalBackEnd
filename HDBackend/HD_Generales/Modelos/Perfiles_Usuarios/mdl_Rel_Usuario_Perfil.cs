using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Generales.Modelos.Perfiles_Usuarios
{
    public class mdl_Rel_Usuario_Perfil
    {
        public int idrel { get; set; }
        public int idusuario { get; set; }
        public int idperfil { get; set; }
    }
}
