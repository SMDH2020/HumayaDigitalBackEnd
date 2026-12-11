namespace HD_Ventas.Modelos.AnalisisInventarioModelos
{
    /// <summary>
    /// Segundo result set del reporte: una fila por modelo (llave), ejercicio y periodo (todos los meses
    /// del rango de proyeccion; los meses sin movimiento vienen en 0).
    /// Se liga con mdl_AnalisisInventarioModelos_Reporte por la columna llave.
    /// </summary>
    public class mdl_AnalisisInventarioModelos_Reporte_Detalle
    {
        public string? llave { get; set; } = "";
        public int ejercicio { get; set; }
        public int periodo { get; set; }
        public int objetivo { get; set; }
        public int pedidos { get; set; }
        public int proyectado { get; set; }

        // Existencia proyectada al cierre del mes, calculada en SQL
        public int existencia { get; set; }

        // Pedido sugerido por el sistema. NULL = sin prediccion para ese mes (no convertir a 0)
        public int? pedido_predicho { get; set; }
    }
}
