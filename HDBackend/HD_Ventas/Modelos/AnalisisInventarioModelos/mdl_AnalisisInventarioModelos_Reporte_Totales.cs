namespace HD_Ventas.Modelos.AnalisisInventarioModelos
{
    /// <summary>
    /// Tercer result set del reporte: una fila por grupo (linea) y una fila de total general
    /// (es_total_general = 1, grupo = 'Total general', orden_grupo = 9). Ya viene ordenado.
    /// </summary>
    public class mdl_AnalisisInventarioModelos_Reporte_Totales
    {
        public string grupo { get; set; } = "";
        public int orden_grupo { get; set; }
        public int es_total_general { get; set; }
        public int modelos { get; set; }

        public int? objetivo { get; set; }
        public int? venta_comparativo_corte { get; set; }
        public int? venta_actual_corte { get; set; }
        public int? dif_corte { get; set; }
        public int? venta_comparativo_resto { get; set; }
        public int? objetivo_resto { get; set; }
        public int? dif_objetivo_resto { get; set; }
        public int? inventario_actual { get; set; }
        public int? inventario_proyeccion { get; set; }
        public int? pedidos_resto { get; set; }
        public int? diferencia_stock { get; set; }
        public int? avance_objetivo { get; set; }

        // Promedio del grupo
        public decimal? meses_inventario { get; set; }
        public int? meses_en_rojo { get; set; }
    }
}
