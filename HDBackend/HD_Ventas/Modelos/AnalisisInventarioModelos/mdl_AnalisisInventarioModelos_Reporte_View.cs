namespace HD_Ventas.Modelos.AnalisisInventarioModelos
{
    public class mdl_AnalisisInventarioModelos_Reporte_View
    {
        // Result set 1: una fila por modelo (ya ordenado; respetar el orden)
        public IEnumerable<mdl_AnalisisInventarioModelos_Reporte> modelos { get; set; } = new List<mdl_AnalisisInventarioModelos_Reporte>();

        // Result set 2: detalle por modelo, ejercicio y periodo (se liga por llave)
        public IEnumerable<mdl_AnalisisInventarioModelos_Reporte_Detalle> detalle { get; set; } = new List<mdl_AnalisisInventarioModelos_Reporte_Detalle>();

        // Result set 3: totales por grupo + total general
        public IEnumerable<mdl_AnalisisInventarioModelos_Reporte_Totales> totales { get; set; } = new List<mdl_AnalisisInventarioModelos_Reporte_Totales>();

        // Result set 4: totales por grupo y mes + total general por mes
        public IEnumerable<mdl_AnalisisInventarioModelos_Reporte_TotalesMes> totalesMes { get; set; } = new List<mdl_AnalisisInventarioModelos_Reporte_TotalesMes>();
    }
}
