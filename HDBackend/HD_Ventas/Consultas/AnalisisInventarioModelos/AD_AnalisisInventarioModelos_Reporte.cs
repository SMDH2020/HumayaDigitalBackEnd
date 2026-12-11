using Dapper;
using Newtonsoft.Json;
using HD.AccesoDatos;
using HD_Ventas.Modelos.AnalisisInventarioModelos;
using System.Data.SqlClient;

namespace HD_Ventas.Consultas.AnalisisInventarioModelos
{
    public class AD_AnalisisInventarioModelos_Reporte
    {
        private string CadenaConexion;
        public AD_AnalisisInventarioModelos_Reporte(string _cadenaconexion)
        {
            CadenaConexion = _cadenaconexion;
        }

        /// <summary>
        /// Los errores definidos por el usuario en SQL (numero mayor o igual a 50000) son validaciones
        /// del SP con mensaje para el usuario final y se devuelven tal cual como BadRequest.
        /// </summary>
        public async Task<mdl_AnalisisInventarioModelos_Reporte_View> Reporte(int inicio_tendencia, int fin_tendencia, int inicio_resto, int fin_resto, int inicio_proyeccion, int fin_proyeccion, int comparativo, string sucursal, string adr, int usuario)
        {
            FactoryConection factory = new FactoryConection(CadenaConexion);
            try
            {
                var parametros = new
                {
                    inicio_tendencia = inicio_tendencia,
                    fin_tendencia = fin_tendencia,
                    inicio_resto = inicio_resto,
                    fin_resto = fin_resto,
                    inicio_proyeccion = inicio_proyeccion,
                    fin_proyeccion = fin_proyeccion,
                    comparativo = comparativo,
                    sucursal = sucursal,
                    adr = adr,
                    usuario = usuario
                };
                var resultSets = await factory.SQL.QueryMultipleAsync("Ventas.sp_Analisis_Inventario_Reporte", parametros, commandType: System.Data.CommandType.StoredProcedure);
                mdl_AnalisisInventarioModelos_Reporte_View result = new mdl_AnalisisInventarioModelos_Reporte_View();

                // Result set 1: si trae una sola columna "Mensaje" es un error controlado del SP (400) y no se leen los demas
                var primero = resultSets.Read().ToList();
                if (primero.Count == 1)
                {
                    var fila = (IDictionary<string, object>)primero[0];
                    if (fila.Count == 1 && string.Equals(fila.Keys.First(), "Mensaje", StringComparison.OrdinalIgnoreCase))
                        throw new Excepciones(System.Net.HttpStatusCode.BadRequest, new { Mensaje = Convert.ToString(fila.Values.First()) });
                }
                result.modelos = JsonConvert.DeserializeObject<List<mdl_AnalisisInventarioModelos_Reporte>>(JsonConvert.SerializeObject(primero)) ?? new List<mdl_AnalisisInventarioModelos_Reporte>();

                // Result sets 2, 3 y 4 en orden
                result.detalle = resultSets.Read<mdl_AnalisisInventarioModelos_Reporte_Detalle>().ToList();
                result.totales = resultSets.Read<mdl_AnalisisInventarioModelos_Reporte_Totales>().ToList();
                result.totalesMes = resultSets.Read<mdl_AnalisisInventarioModelos_Reporte_TotalesMes>().ToList();
                factory.SQL.Close();
                return result;
            }
            catch (SqlException ex) when (ex.Number >= 50000)
            {
                factory.SQL.Close();
                throw new Excepciones(System.Net.HttpStatusCode.BadRequest, new { Mensaje = ex.Message });
            }
            catch (Excepciones)
            {
                factory.SQL.Close();
                throw;
            }
            catch (Exception ex)
            {
                factory.SQL.Close();
                throw new Excepciones(System.Net.HttpStatusCode.InternalServerError, new { Mensaje = ex.Message });
            }
        }
    }
}
