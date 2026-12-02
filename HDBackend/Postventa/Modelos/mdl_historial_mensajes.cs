using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Postventa.Modelos
{
    public class mdl_historial_mensajes
    {
        public int horas { get; set; }
        public int mensajes { get; set; }
        public string estatus { get; set; }
        public string ultimo_envio { get; set; }
        public int horas_reales_mes { get; set; }
        public string fecha_lectura_mes { get; set; }


    }
}
