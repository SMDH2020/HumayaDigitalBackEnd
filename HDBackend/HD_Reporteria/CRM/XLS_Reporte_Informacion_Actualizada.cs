using ClosedXML.Excel;
using HD.AccesoDatos;
using HD.Clientes.Modelos.CRM.Reportes;
using HD_Ventas;
using HD_Ventas.Reportes;

namespace HD_Reporteria.CRM
{
    public class XLS_Reporte_Informacion_Actualizada
    {
        private static string TextoSiNo(int? v) => v == 1 ? "Sí" : "No";

        public static Task<DocResult> GenerarExcel(IEnumerable<mdl_Reporte_Informacion_ActualizadaCRM> detalle)
        {
            try
            {
                string sheetname = "INFORMACION ACTUALIZADA CRM";
                string ruta = $"C:\\SMDH\\Procesados\\{sheetname}.xlsx";
                using (var workbook = new XLWorkbook())
                {
                    var sheet = workbook.Worksheets.Add(sheetname);
                    sheet.Style.Font.FontName = "Calibri";
                    sheet.Style.Font.FontSize = 10;

                    int renglon = XLSEncabezado.Encabezado(ref sheet, "REPORTE DE INFORMACIÓN ACTUALIZADA - CRM", 31);

                    sheet.Cell(renglon, 1).Value = "ID CLIENTE";
                    sheet.Cell(renglon, 2).Value = "RFC";
                    sheet.Cell(renglon, 3).Value = "RAZON SOCIAL";
                    sheet.Cell(renglon, 4).Value = "ASESOR SERVICIO";
                    sheet.Cell(renglon, 5).Value = "ASESOR VENTAS";
                    sheet.Cell(renglon, 6).Value = "ASESOR FERRETERIA";
                    sheet.Cell(renglon, 7).Value = "ASESOR PA";
                    sheet.Cell(renglon, 8).Value = "VENDEDOR PRINCIPAL";
                    sheet.Cell(renglon, 9).Value = "ID EQUIP";
                    sheet.Cell(renglon, 10).Value = "ESTATUS CLIENTE";
                    sheet.Cell(renglon, 11).Value = "ORIGEN CLIENTE";
                    sheet.Cell(renglon, 12).Value = "TIPO CLIENTE";
                    sheet.Cell(renglon, 13).Value = "SUCURSAL";
                    sheet.Cell(renglon, 14).Value = "TERRITORIO";
                    sheet.Cell(renglon, 15).Value = "TELEFONO";
                    sheet.Cell(renglon, 16).Value = "ASESOR JDF";
                    sheet.Cell(renglon, 17).Value = "ASESOR REFACCIONES";
                    sheet.Cell(renglon, 18).Value = "ASESOR RIEGO";
                    sheet.Cell(renglon, 19).Value = "CLIENTE PRINCIPAL";
                    sheet.Cell(renglon, 20).Value = "CREADO POR";
                    sheet.Cell(renglon, 21).Value = "MODIFICADO POR";
                    sheet.Cell(renglon, 22).Value = "CLASIFICACION";
                    sheet.Cell(renglon, 23).Value = "LOCALIDAD";
                    sheet.Cell(renglon, 24).Value = "CODIGO POSTAL";
                    sheet.Cell(renglon, 25).Value = "URL UBICACION";
                    sheet.Cell(renglon, 26).Value = "DOMICILIO FACTURACION";
                    sheet.Cell(renglon, 27).Value = "CODIGO POSTAL FACTURACION";
                    sheet.Cell(renglon, 28).Value = "CIUDAD FACTURACION";
                    sheet.Cell(renglon, 29).Value = "ESTADO FACTURACION";
                    sheet.Cell(renglon, 30).Value = "CORREO FACTURACION";
                    sheet.Cell(renglon, 31).Value = "CLIENTE ACTUALIZADO";

                    var rango = sheet.Range(renglon, 1, renglon, 31);
                    rango.Style.Fill.BackgroundColor = XLColor.FromHtml("#EBECEE");
                    rango.Style.Font.Bold = true;
                    rango.Style.Font.FontSize = 12;
                    rango.RangeUsed().SetAutoFilter();
                    rango.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    rango.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    renglon++;

                    foreach (var det in detalle)
                    {
                        sheet.Cell(renglon, 1).Value = det.idcliente;
                        sheet.Cell(renglon, 2).Value = det.rfc;
                        sheet.Cell(renglon, 3).Value = det.razon_social;
                        sheet.Cell(renglon, 4).Value = det.asesor_servicio;
                        sheet.Cell(renglon, 5).Value = det.asesor_ventas;
                        sheet.Cell(renglon, 6).Value = det.asesor_ferreteria;
                        sheet.Cell(renglon, 7).Value = det.asesor_pa;
                        sheet.Cell(renglon, 8).Value = det.vendedor_principal;
                        sheet.Cell(renglon, 9).Value = det.idequip;
                        sheet.Cell(renglon, 10).Value = det.estatus_cliente;
                        sheet.Cell(renglon, 11).Value = det.origen_cliente;
                        sheet.Cell(renglon, 12).Value = det.tipo_cliente;
                        sheet.Cell(renglon, 13).Value = det.sucursal;
                        sheet.Cell(renglon, 14).Value = det.territorio;
                        sheet.Cell(renglon, 15).Value = det.telefono;
                        sheet.Cell(renglon, 16).Value = det.asesor_jdf;
                        sheet.Cell(renglon, 17).Value = det.asesor_refacciones;
                        sheet.Cell(renglon, 18).Value = det.asesor_riego;
                        sheet.Cell(renglon, 19).Value = TextoSiNo(det.cliente_principal);
                        sheet.Cell(renglon, 20).Value = det.creador;
                        sheet.Cell(renglon, 21).Value = det.modificador;
                        sheet.Cell(renglon, 22).Value = det.clasificacion;
                        sheet.Cell(renglon, 23).Value = det.localidad;
                        sheet.Cell(renglon, 24).Value = det.codigo_postal;
                        sheet.Cell(renglon, 25).Value = det.url_ubicacion;
                        sheet.Cell(renglon, 26).Value = det.domicilio_facturacion;
                        sheet.Cell(renglon, 27).Value = det.codigo_postal_facturacion;
                        sheet.Cell(renglon, 28).Value = det.ciudad_facturacion;
                        sheet.Cell(renglon, 29).Value = det.estado_facturacion;
                        sheet.Cell(renglon, 30).Value = det.correo_facturacion;
                        sheet.Cell(renglon, 31).Value = TextoSiNo(det.cliente_actualizado);
                        renglon++;
                    }

                    sheet.Columns().AdjustToContents();
                    workbook.SaveAs(ruta);
                }

                if (System.IO.File.Exists(ruta))
                {
                    byte[] docbytes = System.IO.File.ReadAllBytes(ruta);
                    string docBase64 = Convert.ToBase64String(docbytes);
                    System.IO.File.Delete(ruta);
                    return Task.FromResult(new DocResult { documento = docBase64, filename = sheetname });
                }
                throw new Exception("ERROR EN LA GENERACION DEL ARCHIVO, FAVOR DE COMUNICARSE CON EL ADMINISTRADOR DEL SISTEMA");
            }
            catch (Exception ex)
            {
                throw new Excepciones(System.Net.HttpStatusCode.InternalServerError, new { errores = ex.Message });
            }
        }
    }
}
