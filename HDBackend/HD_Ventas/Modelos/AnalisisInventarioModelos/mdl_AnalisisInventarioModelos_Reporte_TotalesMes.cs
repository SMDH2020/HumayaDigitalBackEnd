namespace HD_Ventas.Modelos.AnalisisInventarioModelos
{
    /// <summary>
    /// Cuarto result set del reporte: una fila por grupo y mes, mas las filas de total general por mes
    /// (es_total_general = 1). Ya viene ordenado.
    /// </summary>
    public class mdl_AnalisisInventarioModelos_Reporte_TotalesMes
    {
        public string grupo { get; set; } = "";
        public int orden_grupo { get; set; }
        public int es_total_general { get; set; }
        public int ejercicio { get; set; }
        public int periodo { get; set; }

        public int? objetivo { get; set; }
        public int? pedidos { get; set; }
        public int? proyectado { get; set; }
        public int? existencia { get; set; }

        // NULL = ningun modelo del grupo tiene prediccion ese mes
        public int? pedido_predicho { get; set; }
    }
}
