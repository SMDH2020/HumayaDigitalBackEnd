using ClosedXML.Excel;
using HD.AccesoDatos;
using HD_Ventas.Modelos.AnalisisInventarioModelos;

namespace HD_Ventas.Reportes
{
    /// <summary>
    /// Excel del reporte "Analizar tendencia de inventario". Replica la tabla de la pantalla.
    /// No calcula nada: estado, avance, existencia, grupos, orden, subtotales y total general
    /// vienen ya calculados de Ventas.sp_Analisis_Inventario_Reporte (result sets 1 a 4).
    /// </summary>
    public class XLSVen_Analisis_Inventario_Modelos
    {
        private static readonly string[] MesesTitulo = { "", "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };

        private const string FormatoNumero = "#,##0";
        private const string FormatoDif = "#,##0;-#,##0;0";

        private static readonly XLColor VerdeOscuro = XLColor.FromHtml("#275027");
        private static readonly XLColor VerdeClaro = XLColor.FromHtml("#E8F3E8");
        private static readonly XLColor Gris = XLColor.FromHtml("#EBECEE");
        private static readonly XLColor Amarillo = XLColor.FromHtml("#FFF8DC");
        private static readonly XLColor Rojo = XLColor.FromHtml("#C00000");
        private static readonly XLColor RojoClaro = XLColor.FromHtml("#FADBD8");
        private static readonly XLColor Verde = XLColor.FromHtml("#1E7B34");
        private static readonly XLColor VerdeExist = XLColor.FromHtml("#DDF3E3");
        private static readonly XLColor Ambar = XLColor.FromHtml("#B7791F");
        private static readonly XLColor Resaltado = XLColor.FromHtml("#FFE699");

        // Valores ya listos para escribir una fila (modelo, grupo o total general)
        private class Valores
        {
            public int objetivo, vc, va, dif, vcResto, objResto, difResto, inv, pedResto, difStock;
            public int? avance;
            public decimal? meses;
            public bool mesesRojo;
            public int[] exist = Array.Empty<int>();
            public int[] proy = Array.Empty<int>();
        }

        private static List<(int ejercicio, int periodo)> ListaMeses(int inicio, int fin)
        {
            var lista = new List<(int, int)>();
            int y = inicio / 100, m = inicio % 100, guard = 0;
            while (m >= 1 && m <= 12 && (y * 100 + m) <= fin && guard++ < 60)
            {
                lista.Add((y, m));
                m++;
                if (m > 12) { m = 1; y++; }
            }
            return lista;
        }

        private static string Mes(int periodo) => periodo >= 1 && periodo <= 12 ? MesesTitulo[periodo] : "";

        public static string TituloPorDefecto(int inicio_tendencia, int fin_tendencia)
            => $"Analizar tendencia de inventario - {Mes(inicio_tendencia % 100)} {inicio_tendencia / 100} - {Mes(fin_tendencia % 100)} {fin_tendencia / 100}";

        private static Valores DeTotales(mdl_AnalisisInventarioModelos_Reporte_Totales? t, Dictionary<int, mdl_AnalisisInventarioModelos_Reporte_TotalesMes> mesesDelGrupo, List<(int ejercicio, int periodo)> meses)
        {
            var v = new Valores { exist = new int[meses.Count], proy = new int[meses.Count] };
            if (t != null)
            {
                v.objetivo = t.objetivo ?? 0; v.vc = t.venta_comparativo_corte ?? 0; v.va = t.venta_actual_corte ?? 0; v.dif = t.dif_corte ?? 0;
                v.vcResto = t.venta_comparativo_resto ?? 0; v.objResto = t.objetivo_resto ?? 0; v.difResto = t.dif_objetivo_resto ?? 0;
                v.inv = t.inventario_actual ?? 0; v.pedResto = t.pedidos_resto ?? 0; v.difStock = t.diferencia_stock ?? 0;
                v.avance = t.avance_objetivo; v.meses = t.meses_inventario; v.mesesRojo = t.meses_en_rojo == 1;
            }
            for (int i = 0; i < meses.Count; i++)
            {
                if (mesesDelGrupo.TryGetValue(meses[i].ejercicio * 100 + meses[i].periodo, out var tm))
                { v.exist[i] = tm.existencia ?? 0; v.proy[i] = tm.proyectado ?? 0; }
            }
            return v;
        }

        public static Task<DocResult> GenerarExcel(mdl_AnalisisInventarioModelos_Reporte_View data, string? titulo,
            int inicio_tendencia, int fin_tendencia, int inicio_resto, int fin_resto,
            int inicio_proyeccion, int fin_proyeccion, int comparativo)
        {
            try
            {
                string sheetname = "ANALISIS DE INVENTARIO";
                if (string.IsNullOrWhiteSpace(titulo)) titulo = TituloPorDefecto(inicio_tendencia, fin_tendencia);

                var meses = ListaMeses(inicio_proyeccion, fin_proyeccion);
                int nM = meses.Count;
                bool cruzaAnio = meses.Select(x => x.ejercicio).Distinct().Count() > 1;
                string Etiqueta((int ejercicio, int periodo) x) => cruzaAnio ? $"{Mes(x.periodo)} {x.ejercicio % 100:00}" : Mes(x.periodo);

                // detalle por llave y mes (existencia, proyectado)
                var detalle = data.detalle
                    .GroupBy(d => d.llave ?? "")
                    .ToDictionary(g => g.Key, g => g.GroupBy(x => x.ejercicio * 100 + x.periodo).ToDictionary(k => k.Key, k => k.First()));

                // totales por grupo (result set 3) y por grupo y mes (result set 4)
                var totalesGrupo = data.totales.Where(t => t.es_total_general == 0).GroupBy(t => t.grupo).ToDictionary(g => g.Key, g => g.First());
                var totalGeneral = data.totales.FirstOrDefault(t => t.es_total_general == 1);
                var totalesMesGrupo = data.totalesMes.Where(t => t.es_total_general == 0)
                    .GroupBy(t => t.grupo).ToDictionary(g => g.Key, g => g.GroupBy(x => x.ejercicio * 100 + x.periodo).ToDictionary(k => k.Key, k => k.First()));
                var totalesMesGeneral = data.totalesMes.Where(t => t.es_total_general == 1)
                    .GroupBy(x => x.ejercicio * 100 + x.periodo).ToDictionary(k => k.Key, k => k.First());

                using (var workbook = new XLWorkbook())
                {
                    var sheet = workbook.Worksheets.Add(sheetname);
                    sheet.Style.Font.FontName = "Calibri";
                    sheet.Style.Font.FontSize = 10;

                    const int colFijas = 14;
                    int colTotal = colFijas + nM * 2;
                    int renglon = XLSEncabezado.Encabezado(ref sheet, titulo!, colTotal);

                    // ---- encabezado de grupos ----
                    string rangoTend = $"{Mes(inicio_tendencia % 100).ToUpper()}-{Mes(fin_tendencia % 100).ToUpper()}";
                    string rangoResto = $"{Mes(inicio_resto % 100).ToUpper()}-{Mes(fin_resto % 100).ToUpper()}";
                    int anioActual = fin_tendencia / 100;

                    void Grupo(int c1, int c2, string texto)
                    {
                        var r = sheet.Range(renglon, c1, renglon, c2);
                        r.Merge();
                        r.Value = texto;
                    }
                    Grupo(1, 2, "");
                    Grupo(3, 7, $"TENDENCIA {rangoTend}");
                    Grupo(8, 10, $"RESTO DEL AÑO {rangoResto}");
                    Grupo(11, 14, "COBERTURA");
                    if (nM > 0) Grupo(15, colTotal, "PROYECCIÓN DE EXISTENCIA Y PEDIDOS A AGREGAR");
                    renglon++;

                    // ---- encabezado de columnas ----
                    var encabezados = new List<string>
                    {
                        "Modelo", "Estado",
                        $"Objetivo {anioActual}", $"Venta {comparativo}", $"Venta {anioActual}", $"Dif. vs {comparativo}", "Avance objetivo",
                        $"Venta {comparativo}", $"Objetivo {anioActual}", "Dif.",
                        "Inv. actual", $"Pedidos {rangoResto}", "Inv. + ped. - obj.", "Meses estimados"
                    };
                    foreach (var mes in meses) encabezados.Add($"Exist. {Etiqueta(mes)}");
                    foreach (var mes in meses) encabezados.Add($"+ Ped. {Etiqueta(mes)}");
                    for (int c = 0; c < encabezados.Count; c++) sheet.Cell(renglon, c + 1).Value = encabezados[c];

                    int encGrupos = renglon - 1, encCols = renglon;
                    var rEnc = sheet.Range(encGrupos, 1, encCols, colTotal);
                    rEnc.Style.Fill.BackgroundColor = VerdeOscuro;
                    rEnc.Style.Font.FontColor = XLColor.White;
                    rEnc.Style.Font.Bold = true;
                    rEnc.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    rEnc.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    rEnc.Style.Alignment.WrapText = true;
                    sheet.Row(encCols).Height = 32;
                    sheet.Range(encCols, 1, encCols, colTotal).Style.Border.BottomBorder = XLBorderStyleValues.Thick;
                    sheet.Range(encCols, 1, encCols, colTotal).Style.Border.BottomBorderColor = XLColor.FromHtml("#E9AE06");
                    renglon++;
                    int primerRenglonDatos = renglon;

                    // ---- cuerpo: los modelos ya vienen ordenados; se agrupan en el orden que llegan ----
                    var grupos = data.modelos
                        .GroupBy(m => (orden: m.orden_grupo ?? 1, nombre: string.IsNullOrWhiteSpace(m.grupo) ? "Sin línea" : m.grupo!.Trim()))
                        .ToList();

                    foreach (var grupo in grupos)
                    {
                        var lista = grupo.ToList();
                        totalesGrupo.TryGetValue(grupo.Key.nombre, out var tg);
                        totalesMesGrupo.TryGetValue(grupo.Key.nombre, out var tmg);
                        var sub = DeTotales(tg, tmg ?? new Dictionary<int, mdl_AnalisisInventarioModelos_Reporte_TotalesMes>(), meses);

                        string etiquetaGrupo = grupo.Key.orden == 1 ? $"Línea {grupo.Key.nombre}" : grupo.Key.nombre;
                        var rg = sheet.Range(renglon, 1, renglon, colTotal);
                        rg.Style.Fill.BackgroundColor = VerdeClaro;
                        rg.Style.Font.Bold = true;
                        EscribirFila(sheet, renglon, $"{etiquetaGrupo}  ·  {lista.Count} modelos", null, sub, true, nM);
                        renglon++;

                        foreach (var m in lista)
                        {
                            var v = new Valores
                            {
                                objetivo = m.objetivo, vc = m.venta_comparativo_corte, va = m.venta_actual_corte, dif = m.dif_corte,
                                vcResto = m.venta_comparativo_resto, objResto = m.objetivo_resto, difResto = m.dif_objetivo_resto,
                                inv = m.inventario_actual, pedResto = m.pedidos_resto, difStock = m.diferencia_stock,
                                avance = m.avance_objetivo, meses = m.meses_inventario, mesesRojo = m.meses_en_rojo == 1,
                                exist = new int[nM], proy = new int[nM]
                            };
                            detalle.TryGetValue(m.llave ?? "", out var det);
                            for (int i = 0; i < nM; i++)
                            {
                                if (det != null && det.TryGetValue(meses[i].ejercicio * 100 + meses[i].periodo, out var d))
                                { v.exist[i] = d.existencia; v.proy[i] = d.proyectado; }
                            }

                            EscribirFila(sheet, renglon, m.modelo ?? "", m.estado ?? "", v, false, nM);
                            var cm = sheet.Cell(renglon, 1);
                            cm.Style.Font.Bold = true;
                            if (m.en_catalogo == 0)
                            {
                                cm.Style.Fill.BackgroundColor = Resaltado;
                                cm.Style.Font.FontColor = Rojo;
                                if (!string.IsNullOrEmpty(m.advertencia)) cm.CreateComment().AddText(m.advertencia);
                            }
                            renglon++;
                        }
                    }

                    // ---- total general (viene de SQL) ----
                    var vt = DeTotales(totalGeneral, totalesMesGeneral, meses);
                    var rt = sheet.Range(renglon, 1, renglon, colTotal);
                    rt.Style.Fill.BackgroundColor = Gris;
                    rt.Style.Font.Bold = true;
                    rt.Style.Border.TopBorder = XLBorderStyleValues.Medium;
                    EscribirFila(sheet, renglon, "Total general", null, vt, true, nM);

                    // ---- formato general ----
                    sheet.Range(primerRenglonDatos, 3, renglon, colTotal).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    sheet.Range(primerRenglonDatos, 1, renglon, colTotal).Style.Border.BottomBorder = XLBorderStyleValues.Hair;
                    foreach (int c in new[] { 2, 7, 10, 14, 14 + nM })
                    {
                        if (c <= colTotal)
                        {
                            sheet.Range(encGrupos, c, renglon, c).Style.Border.RightBorder = XLBorderStyleValues.Medium;
                            sheet.Range(encGrupos, c, renglon, c).Style.Border.RightBorderColor = VerdeOscuro;
                        }
                    }

                    sheet.Columns().AdjustToContents();
                    sheet.Column(1).Width = 30;
                    sheet.Column(2).Width = 16;
                    for (int c = 3; c <= colTotal; c++) if (sheet.Column(c).Width < 11) sheet.Column(c).Width = 11;
                    sheet.Row(1).Height = 50;
                    sheet.SheetView.FreezeRows(encCols);
                    sheet.SheetView.FreezeColumns(2);

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        return Task.FromResult(new DocResult
                        {
                            documento = Convert.ToBase64String(stream.ToArray()),
                            filename = sheetname
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Excepciones(System.Net.HttpStatusCode.InternalServerError, new { Mensaje = ex.Message });
            }
        }

        private static void EscribirFila(IXLWorksheet sheet, int r, string etiqueta, string? estado, Valores a, bool esResumen, int nM)
        {
            sheet.Cell(r, 1).Value = etiqueta;
            if (!string.IsNullOrEmpty(estado))
            {
                var ce = sheet.Cell(r, 2);
                ce.Value = estado;
                ce.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                switch (estado)
                {
                    case "Faltante": ce.Style.Fill.BackgroundColor = RojoClaro; ce.Style.Font.FontColor = Rojo; break;
                    case "Sin venta est.": ce.Style.Fill.BackgroundColor = XLColor.FromHtml("#FFF3CD"); ce.Style.Font.FontColor = XLColor.FromHtml("#8A6D00"); break;
                    case "Sin movimiento": ce.Style.Fill.BackgroundColor = Gris; ce.Style.Font.FontColor = XLColor.FromHtml("#495057"); break;
                    default: ce.Style.Fill.BackgroundColor = XLColor.FromHtml("#D1E7DD"); ce.Style.Font.FontColor = XLColor.FromHtml("#0F5132"); break; // En equilibrio
                }
            }

            Numero(sheet, r, 3, a.objetivo);
            Numero(sheet, r, 4, a.vc);
            Numero(sheet, r, 5, a.va);
            Dif(sheet, r, 6, a.dif);

            // Avance (viene de SQL): verde >= 70 %, ambar si es menor; NULL = "—"
            if (a.avance.HasValue)
            {
                var c = sheet.Cell(r, 7);
                c.Value = a.avance.Value / 100.0;
                c.Style.NumberFormat.Format = "0%";
                c.Style.Font.FontColor = a.avance.Value >= 70 ? Verde : Ambar;
            }
            else sheet.Cell(r, 7).Value = "—";

            Numero(sheet, r, 8, a.vcResto);
            Numero(sheet, r, 9, a.objResto);
            Dif(sheet, r, 10, a.difResto);

            Numero(sheet, r, 11, a.inv);
            if (!esResumen) sheet.Cell(r, 11).Style.Fill.BackgroundColor = Amarillo;
            Numero(sheet, r, 12, a.pedResto);
            Dif(sheet, r, 13, a.difStock);

            // Meses estimados: un decimal; rojo cuando SQL lo indica (meses_en_rojo = 1)
            if (a.meses.HasValue)
            {
                var c = sheet.Cell(r, 14);
                c.Value = a.meses.Value;
                c.Style.NumberFormat.Format = "0.0";
                if (a.mesesRojo) c.Style.Font.FontColor = Rojo;
            }
            else sheet.Cell(r, 14).Value = "—";

            for (int i = 0; i < nM; i++)
            {
                var ce = sheet.Cell(r, 15 + i);
                ce.Value = a.exist[i];
                ce.Style.NumberFormat.Format = FormatoNumero;
                if (a.exist[i] < 0)
                {
                    ce.Style.Font.FontColor = Rojo;
                    ce.Style.Fill.BackgroundColor = RojoClaro;
                }
                else if (a.exist[i] > 0 && !esResumen)
                {
                    ce.Style.Fill.BackgroundColor = VerdeExist;
                }

                var cp = sheet.Cell(r, 15 + nM + i);
                cp.Value = a.proy[i];
                cp.Style.NumberFormat.Format = esResumen ? "\"+\"#,##0;-#,##0;0" : FormatoNumero;
            }
        }

        private static void Numero(IXLWorksheet sheet, int r, int c, int valor)
        {
            var ce = sheet.Cell(r, c);
            ce.Value = valor;
            ce.Style.NumberFormat.Format = FormatoNumero;
        }

        private static void Dif(IXLWorksheet sheet, int r, int c, int valor)
        {
            var ce = sheet.Cell(r, c);
            ce.Value = valor;
            ce.Style.NumberFormat.Format = FormatoDif;
            if (valor > 0) ce.Style.Font.FontColor = Verde;
            else if (valor < 0) ce.Style.Font.FontColor = Rojo;
        }
    }
}
