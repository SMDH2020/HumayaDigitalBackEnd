using Dapper;
using HD.AccesoDatos;
using HD.Clientes.Modelos.CRM;
using HD.Clientes.Modelos.CRM.Reportes;
using System.Data.SqlClient;

namespace HD.Clientes.Consultas.CRM.Reportes
{
    public class AD_Reporte_Informacion_ActualizadaCRM
    {
        private string CadenaConexion;
        public AD_Reporte_Informacion_ActualizadaCRM(string _cadenaconexion)
        {
            CadenaConexion = _cadenaconexion;
        }
        public async Task<mdl_Reporte_Informacion_ActualizadaCRM_View> Listado(string actualizado, string adr, string sucursal, int usuario)
        {
            FactoryConection factory = new FactoryConection(CadenaConexion);
            try
            {
                var parametros = new
                {
                    actualizado,
                    adr,
                    sucursal,
                    usuario
                };

                var result = await factory.SQL.QueryMultipleAsync("CRM.sp_Crm_Clientes_Actualizado_Listado", parametros, commandType: System.Data.CommandType.StoredProcedure);

                mdl_Reporte_Informacion_ActualizadaCRM_View mdl = new mdl_Reporte_Informacion_ActualizadaCRM_View();
                mdl.listado = result.Read<mdl_Reporte_Informacion_ActualizadaCRM>().ToList();
                mdl.permisos = result.Read<mdl_Permisos_CRM>().FirstOrDefault();

                return mdl;
            }
            catch (SqlException ex) when (ex.Number >= 50000)
            {
                throw new Excepciones(System.Net.HttpStatusCode.BadRequest, new { Mensaje = ex.Message });
            }
            catch (System.Exception ex)
            {
                throw new Excepciones(System.Net.HttpStatusCode.InternalServerError, new { Mensaje = ex.Message });
            }
            finally
            {
                factory.Close();
            }
        }
    }
}
