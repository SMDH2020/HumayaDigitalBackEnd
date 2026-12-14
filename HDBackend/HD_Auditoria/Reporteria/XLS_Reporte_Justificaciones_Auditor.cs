using ClosedXML.Excel;
using HD.AccesoDatos;
using HD_Auditoria.Modelos.Programar_Inventario;
using HD_Auditoria.Modelos.Reporteria;

namespace HD_Auditoria.Reporteria
{
    public class XLS_Reporte_Justificaciones_Auditor
    {
        public static Task<DocResult> GenerarExcel(IEnumerable<mdl_JustificacionesAuditor> detalle, string? folio)
        {
            try
            {
                string sheetname = ("REP. JUSTIFICACIONES " + folio).Trim();
                string ruta = $"C:\\SMDH\\Procesados\\{sheetname}.xlsx";
                using (var workbook = new XLWorkbook())
                {
                    var sheet = workbook.Worksheets.Add(sheetname);
                    sheet.Style.Font.FontName = "Calibri";
                    sheet.Style.Font.FontSize = 10;

                    int renglon = XLSEncabezado.Encabezado(ref sheet, "REPORTE JUSTIFICACIONES " + folio, 5);

                    sheet.Cell(renglon, 1).Value = "CODIGO";
                    sheet.Cell(renglon, 2).Value = "DESCRIPCION";
                    sheet.Cell(renglon, 3).Value = "JUSTIFICACIÓN";
                    sheet.Cell(renglon, 4).Value = "#";
                    sheet.Cell(renglon, 5).Value = "AUDITOR";

                    // Estilo para los encabezados de la tabla
                    var rango = sheet.Range(renglon, 1, renglon, 5);
                    rango.Style.Fill.BackgroundColor = XLColor.FromHtml("#EBECEE");
                    rango.Style.Font.Bold = true;
                    rango.Style.Font.FontSize = 12;
                    rango.RangeUsed().SetAutoFilter();
                    rango.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    rango.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    renglon++;

                    int primerDato = renglon;
                    foreach (var det in detalle)
                    {
                        sheet.Cell(renglon, 1).Value = det.codigo;
                        sheet.Cell(renglon, 2).Value = det.descripcion;
                        sheet.Cell(renglon, 3).Value = det.justificacion;
                        sheet.Cell(renglon, 4).Value = det.justificadas;
                        sheet.Cell(renglon, 5).Value = det.auditor;
                        renglon++;
                    }

                    if (renglon > primerDato)
                        sheet.Range(primerDato, 4, renglon - 1, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    sheet.Columns().AdjustToContents();

                    // Las justificaciones pueden ser textos largos: se limita el ancho y se ajusta el texto
                    if (sheet.Column(3).Width > 60)
                    {
                        sheet.Column(3).Width = 60;
                        if (renglon > primerDato)
                            sheet.Range(primerDato, 3, renglon - 1, 3).Style.Alignment.WrapText = true;
                    }

                    workbook.SaveAs(ruta);
                }

                if (System.IO.File.Exists(ruta))
                {
                    byte[] docbytes = System.IO.File.ReadAllBytes(ruta);
                    string docBase64 = Convert.ToBase64String(docbytes);
                    System.IO.File.Delete(ruta);
                    DocResult doc = new DocResult
                    {
                        documento = docBase64,
                        filename = sheetname
                    };
                    return Task.FromResult(doc);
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
