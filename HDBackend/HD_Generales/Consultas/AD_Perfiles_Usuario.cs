using Dapper;
using HD.AccesoDatos;
using HD.Generales.Modelos.Perfiles_Usuarios;

namespace HD.Generales.Consultas
{
    public class AD_Perfiles_Usuario
    {
        private string CadenaConexion;
        public AD_Perfiles_Usuario(string _cadenaconexion)
        {
            CadenaConexion = _cadenaconexion;
        }

        public async Task<IEnumerable<mdl_Perfil>> Listado_Perfiles()
        {
            FactoryConection factory = new FactoryConection(CadenaConexion);
            try
            {
                var result = await factory.SQL.QueryAsync<mdl_Perfil>("HumayaDigital_Usuarios.dbo.sp_Get_Perfiles_Usuarios_DDL", commandType: System.Data.CommandType.StoredProcedure);
                factory.SQL.Close();
                return result.ToList();
            }
            catch (Exception ex)
            {
                factory.SQL.Close();
                throw new Excepciones(System.Net.HttpStatusCode.InternalServerError, new { Mensaje = ex.Message });
            }
        }

        public async Task<mdl_Perfil_View> Info_Perfil(int idperfil)
        {
            FactoryConection factory = new FactoryConection(CadenaConexion);
            try
            {
                var parametros = new
                {
                    idperfil = idperfil
                };

                var result = await factory.SQL.QueryMultipleAsync("HumayaDigital_Usuarios.dbo.sp_Info_Perfil_Usuario", parametros, commandType: System.Data.CommandType.StoredProcedure);
                mdl_Perfil_View mdl = new mdl_Perfil_View();

                var perfil = result.Read<mdl_Perfil>().FirstOrDefault();
                mdl.idperfil = perfil?.idperfil ?? 0;
                mdl.perfil = perfil?.perfil;
                mdl.estatus = perfil?.estatus;
                mdl.roles = result.Read<mdl_Perfil_Rol>().ToList();
                mdl.sucursales = result.Read<mdl_Perfil_Sucursal>().ToList();
                mdl.departamentos = result.Read<mdl_Perfil_Departamento>().ToList();
                mdl.pantallas = result.Read<mdl_Perfil_Pantalla>().ToList();

                factory.SQL.Close();
                return mdl;
            }
            catch (Exception ex)
            {
                factory.SQL.Close();
                throw new Excepciones(System.Net.HttpStatusCode.InternalServerError, new { Mensaje = ex.Message });
            }
        }

        public async Task<int> Guardar_Perfil(mdl_Guardar_Perfil mdl)
        {
            FactoryConection factory = new FactoryConection(CadenaConexion);
            try
            {
                var parametros = new
                {
                    idperfil = mdl.idperfil,
                    perfil = mdl.perfil,
                    roles = mdl.roles,
                    pantallas = mdl.pantallas,
                    sucursales = mdl.sucursales,
                    departamentos = mdl.departamentos,
                    usuario = mdl.usuario,
                    resincronizar = mdl.resincronizar
                };
                mdl.idperfil = await factory.SQL.QueryFirstAsync<int>("HumayaDigital_Usuarios.dbo.Guardar_Perfil_Usuario", parametros, commandType: System.Data.CommandType.StoredProcedure);
                factory.SQL.Close();
                return mdl.idperfil.Value;
            }
            catch (Exception ex)
            {
                factory.SQL.Close();
                throw new Excepciones(System.Net.HttpStatusCode.InternalServerError, new { Mensaje = ex.Message });
            }
        }

        public async Task Asignar_Perfil_Usuario(mdl_Asignar_Perfil_Usuario mdl)
        {
            FactoryConection factory = new FactoryConection(CadenaConexion);
            try
            {
                var parametros = new
                {
                    usuario = mdl.usuario,
                    idperfil = mdl.idperfil,
                    createuser = mdl.createuser
                };
                await factory.SQL.ExecuteAsync("HumayaDigital_Usuarios.dbo.sp_Guardar_rel_Perfil_Usuario", parametros, commandType: System.Data.CommandType.StoredProcedure);
                factory.SQL.Close();
            }
            catch (Exception ex)
            {
                factory.SQL.Close();
                throw new Excepciones(System.Net.HttpStatusCode.InternalServerError, new { Mensaje = ex.Message });
            }
        }

        public async Task<mdl_Rel_Usuario_Perfil> Get_Perfil_Usuario(int usuario)
        {
            FactoryConection factory = new FactoryConection(CadenaConexion);
            try
            {
                var parametros = new
                {
                    usuario = usuario
                };
                var result = await factory.SQL.QueryFirstOrDefaultAsync<mdl_Rel_Usuario_Perfil>("HumayaDigital_Usuarios.dbo.Get_Perfil_Usuario", parametros, commandType: System.Data.CommandType.StoredProcedure);
                factory.SQL.Close();
                return result;
            }
            catch (Exception ex)
            {
                factory.SQL.Close();
                throw new Excepciones(System.Net.HttpStatusCode.InternalServerError, new { Mensaje = ex.Message });
            }
        }
    }
}
