using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Generales.Modelos.Perfiles_Usuarios
{
    public class mdl_Perfil_Pantalla
    {
        public int idmodulo { get; set; }
        public string modulo { get; set; }
        public int idmenu { get; set; }
        public string descripcion { get; set; }
        public bool seleccionado { get; set; }
    }
}
