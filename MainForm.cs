using ClosedXML.Excel;
using iText.Forms;
using iText.Forms.Fields;
using iText.Kernel.Pdf;
using System.Diagnostics;
using System.Text;

namespace FundaeReports
{
    public partial class MainForm : Form
    {
        private string _selectedFolder = string.Empty;

        private readonly List<InformeCurso> _informes = new();

        private const int MAX_PDFS = 30;

        private const string TEMPLATE_FILE = "template.xlsx";

        public MainForm()
        {
            InitializeComponent();

            button_Extraer.Enabled = false;

            dataGrid_Informes.AutoGenerateColumns = true;
        }

        private void Button_SelecionarCarpeta_Click(object sender, EventArgs e)
        {
            using FolderBrowserDialog dialog = new FolderBrowserDialog();

            dialog.Description = "Selecciona la carpeta que contiene los PDFs";

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            _selectedFolder = dialog.SelectedPath;

            CargarPdfs();
        }

        private void CargarPdfs()
        {
            _informes.Clear();

            dataGrid_Informes.DataSource = null;

            string[] files = Directory.GetFiles(
                _selectedFolder,
                "*.*",
                SearchOption.TopDirectoryOnly);

            if (files.Length == 0)
            {
                MessageBox.Show(
                    "No se encontraron archivos en la carpeta.",
                    "Información",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            if (files.Length > MAX_PDFS)
            {
                MessageBox.Show(
                    $"Se encontraron {files.Length} archivos.\n\n" +
                    $"El máximo permitido es {MAX_PDFS}.",
                    "Límite excedido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            foreach (string file in files)
            {
                string extension = Path
                    .GetExtension(file)
                    .ToLower();

                // Ignorar excels
                if (extension == ".xls" ||
                    extension == ".xlsx" ||
                    extension == ".xlsm" ||
                    extension == ".xlsb")
                {
                    continue;
                }

                try
                {
                    // No es PDF
                    if (extension != ".pdf")
                    {
                        _informes.Add(new InformeCurso
                        {
                            Archivo = Path.GetFileName(file),
                            Error = "No es un PDF válido"
                        });

                        continue;
                    }

                    InformeCurso informe = LeerPdf(file);

                    _informes.Add(informe);
                }
                catch (Exception ex)
                {
                    _informes.Add(new InformeCurso
                    {
                        Archivo = Path.GetFileName(file),
                        Error = ex.Message
                    });
                }
            }

            dataGrid_Informes.DataSource = _informes;

            button_Extraer.Enabled = _informes.Any();
        }

        private InformeCurso LeerPdf(string pdfPath)
        {
            using PdfReader reader = new PdfReader(pdfPath);

            using PdfDocument pdf = new PdfDocument(reader);

            PdfAcroForm form = PdfAcroForm.GetAcroForm(pdf, false);

            if (form == null)
                throw new Exception("El PDF no contiene formulario.");

            IDictionary<string, PdfFormField> fields =
                form.GetAllFormFields();

            string GetField(string fieldName)
            {
                if (fields.TryGetValue(fieldName, out PdfFormField field))
                    return field.GetValueAsString()?.Trim() ?? string.Empty;

                return string.Empty;
            }

            return new InformeCurso
            {
                Archivo = Path.GetRelativePath(_selectedFolder, pdfPath),

                Curso = GetField("D_ACCION_FORMATIVA"),

                // NUEVO
                NumeroAAFF = GetField("D_COD_AAFF"),

                Grupo = GetField("D_COD_GRUPO"),

                Edad = GetField("N_EDAD"),

                Sexo = ConverterSexo(GetField("ID_SEXO")),

                LugarTrabajo = ConverterProvincia(
                    GetField("D_LUGAR_DE_TRABAJO")),

                // 1
                P1_1 = ConverterValoracion(
                    GetField("ID_BUENA_ORGANIZACION")),

                P1_2 = ConverterValoracion(
                    GetField("ID_NUM_ALUMNOS_ADECUADO")),

                // 2
                P2_1 = ConverterValoracion(
                    GetField("ID_CONTENIDOS_SEGUN_NECESIDADES")),

                P2_2 = ConverterValoracion(
                    GetField("ID_CONTENIDOS_SEGUN_TEORIA_PRACTICA")),

                // 3
                P3_1 = ConverterValoracion(
                    GetField("ID_DURACION_SUFICIENTE")),

                P3_2 = ConverterValoracion(
                    GetField("ID_HORARIO_FAVORABLE")),

                // 4
                P4_1_F = ConverterValoracion(
                    GetField("ID_FORMADOR_FACILITADOR")),

                P4_1_T = ConverterValoracion(
                    GetField("ID_TUTOR_FACILITADOR")),

                P4_2_F = ConverterValoracion(
                    GetField("ID_FORMADOR_CONOCE_TEMA")),

                P4_2_T = ConverterValoracion(
                    GetField("ID_TUTOR_CONOCE_TEMA")),

                // 5
                P5_1 = ConverterValoracion(
                    GetField("ID_MEDIOS_COMPRENSIBLES")),

                P5_2 = ConverterValoracion(
                    GetField("ID_MEDIOS_ACTUALIZADOS")),

                // 6
                P6_1 = ConverterValoracion(
                    GetField("ID_INSTALACIONES_ADECUADAS")),

                P6_2 = ConverterValoracion(
                    GetField("ID_MEDIOS_TECNICOS_ADECUADOS")),

                // 7
                P7_1 = ConverterValoracion(
                    GetField("ID_TELEFORMACION_GUIA")),

                P7_2 = ConverterValoracion(
                    GetField("ID_TELEFORMACION_MEDIOS")),

                // 8
                P8_1 = ConverterSiNo(
                    GetField("ID_PRUEBAS_EVALUACION")),

                P8_2 = ConverterSiNo(
                    GetField("ID_ACREDITACION")),

                // 9
                P9_1 = ConverterValoracion(
                    GetField("ID_INCORPORACION_MERCADO")),

                P9_2 = ConverterValoracion(
                    GetField("Habilidades_trabajar_en_formado")),

                P9_3 = ConverterValoracion(
                    GetField("ID_CONOCIMIENTOS_PUESTO_TRABAJO")),

                P9_4 = ConverterValoracion(
                    GetField("ID_PROGRESAR_CARRERA")),

                P9_5 = ConverterValoracion(
                    GetField("ID_DESARROLLO_PERSONAL")),

                // 10
                P10_1 = ConverterValoracion(
                    GetField("ID_GRADO_SATISFACCION")),

                P10_2 = ConverterSiNo(
                    GetField("ID_RECOMENDARIA_CURSO")),

                Observaciones = GetField("D_OBSERVACION"),

                Fecha = GetField("F_CUMPLIMENTACION"),

                Error = string.Empty
            };
        }

        private void button_Extraer_Click(object sender, EventArgs e)
        {
            try
            {
                List<InformeCurso> informesExportar =
                    _informes.ToList();

                if (!informesExportar.Any())
                {
                    MessageBox.Show(
                        "No hay datos para exportar.",
                        "Información",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                // =========================================================
                // VALIDAR AAFF + GRUPO
                // =========================================================

                var gruposDetectados = _informes
                    .Where(x =>
                        string.IsNullOrWhiteSpace(x.Error) &&
                        !string.IsNullOrWhiteSpace(x.NumeroAAFF) &&
                        !string.IsNullOrWhiteSpace(x.Grupo))
                    .GroupBy(x => new
                    {
                        x.NumeroAAFF,
                        x.Grupo
                    })
                    .ToList();

                if (gruposDetectados.Count > 1)
                {
                    var mensaje = new StringBuilder();

                    mensaje.AppendLine(
                        "Se detectaron múltiples combinaciones de AAFF y Grupo.");

                    mensaje.AppendLine();

                    foreach (var grupo in gruposDetectados)
                    {
                        mensaje.AppendLine(
                            $"AAFF: {grupo.Key.NumeroAAFF} | Grupo: {grupo.Key.Grupo}");

                        foreach (var item in grupo)
                        {
                            mensaje.AppendLine(
                                $"   - {item.Archivo}");
                        }

                        mensaje.AppendLine();
                    }

                    mensaje.AppendLine(
                        "Esto puede indicar que se mezclaron cuestionarios distintos.");

                    mensaje.AppendLine();

                    mensaje.AppendLine(
                        "¿Desea continuar igualmente?");

                    DialogResult result = MessageBox.Show(
                        mensaje.ToString(),
                        "Posible mezcla de grupos",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result != DialogResult.Yes)
                        return;
                }

                // =========================================================
                // TEMPLATE
                // =========================================================

                string templatePath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    TEMPLATE_FILE);

                if (!File.Exists(templatePath))
                {
                    MessageBox.Show(
                        $"No se encontró el template:\n\n{templatePath}",
                        "Template no encontrado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                // =========================================================
                // OUTPUT
                // =========================================================

                string excelPath = Path.Combine(
                    _selectedFolder,
                    $"Informe_Fundae_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");

                // Copiar template
                File.Copy(templatePath, excelPath, true);

                // Abrir copia
                using XLWorkbook workbook =
                    new XLWorkbook(excelPath);

                // La worksheet debe existir en el template
                IXLWorksheet ws =
                    workbook.Worksheet("Datos");

                // =========================================================
                // LIMPIAR DATOS ANTERIORES
                // =========================================================

                if (ws.LastRowUsed() != null)
                {
                    int lastRow = ws.LastRowUsed().RowNumber();

                    if (lastRow > 1)
                    {
                        ws.Range(
                                2,
                                1,
                                lastRow,
                                ws.LastColumnUsed().ColumnNumber())
                            .Clear(XLClearOptions.Contents);
                    }
                }

                // =========================================================
                // EXPORTAR
                // =========================================================

                int row = 2;

                foreach (InformeCurso item in informesExportar)
                {
                    int c = 1;

                    ws.Cell(row, c++).Value = row - 1;

                    ws.Cell(row, c++).Value = item.Archivo;

                    ws.Cell(row, c++).Value = item.Curso;

                    ws.Cell(row, c++).Value = item.NumeroAAFF;

                    ws.Cell(row, c++).Value = item.Grupo;

                    ws.Cell(row, c++).Value = item.Edad;

                    ws.Cell(row, c++).Value = item.Sexo;

                    ws.Cell(row, c++).Value = item.LugarTrabajo;

                    ws.Cell(row, c++).Value = item.P1_1;
                    ws.Cell(row, c++).Value = item.P1_2;

                    ws.Cell(row, c++).Value = item.P2_1;
                    ws.Cell(row, c++).Value = item.P2_2;

                    ws.Cell(row, c++).Value = item.P3_1;
                    ws.Cell(row, c++).Value = item.P3_2;

                    ws.Cell(row, c++).Value = item.P4_1_F;
                    ws.Cell(row, c++).Value = item.P4_1_T;

                    ws.Cell(row, c++).Value = item.P4_2_F;
                    ws.Cell(row, c++).Value = item.P4_2_T;

                    ws.Cell(row, c++).Value = item.P5_1;
                    ws.Cell(row, c++).Value = item.P5_2;

                    ws.Cell(row, c++).Value = item.P6_1;
                    ws.Cell(row, c++).Value = item.P6_2;

                    ws.Cell(row, c++).Value = item.P7_1;
                    ws.Cell(row, c++).Value = item.P7_2;

                    ws.Cell(row, c++).Value = item.P8_1;
                    ws.Cell(row, c++).Value = item.P8_2;

                    ws.Cell(row, c++).Value = item.P9_1;
                    ws.Cell(row, c++).Value = item.P9_2;
                    ws.Cell(row, c++).Value = item.P9_3;
                    ws.Cell(row, c++).Value = item.P9_4;
                    ws.Cell(row, c++).Value = item.P9_5;

                    ws.Cell(row, c++).Value = item.P10_1;
                    ws.Cell(row, c++).Value = item.P10_2;

                    ws.Cell(row, c++).Value = item.Observaciones;

                    ws.Cell(row, c++).Value = item.Fecha;

                    ws.Cell(row, c++).Value = item.Error;

                    row++;
                }

                // =========================================================
                // GUARDAR
                // =========================================================

                workbook.Save();

                Process.Start(new ProcessStartInfo
                {
                    FileName = excelPath,
                    UseShellExecute = true
                });

                MessageBox.Show(
                    $"Informe generado correctamente:\n\n{excelPath}",
                    "OK",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private int? ConverterValoracion(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return null;

            valor = valor
                .Trim()
                .ToLower()
                .Replace("á", "a")
                .Replace("é", "e")
                .Replace("í", "i")
                .Replace("ó", "o")
                .Replace("ú", "u");

            return valor switch
            {
                "completamente en desacuerdo" => 1,
                "en desacuerdo" => 2,
                "de acuerdo" => 3,
                "completamente de acuerdo" => 4,
                "no contesta" => null,
                _ => null
            };
        }

        private int? ConverterSiNo(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return null;

            valor = valor
                .Trim()
                .ToLower()
                .Replace("í", "i");

            return valor switch
            {
                "si" => 4,
                "no" => 1,
                _ => null
            };
        }

        private string ConverterSexo(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return string.Empty;

            valor = valor.Trim().ToUpper();

            return valor switch
            {
                "1" => "M",
                "2" => "H",

                "HOMBRE" => "H",
                "MUJER" => "M",

                "H" => "H",
                "M" => "M",

                _ => valor
            };
        }

        private string ConverterProvincia(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                return string.Empty;

            codigo = codigo.Trim().PadLeft(2, '0');

            return codigo switch
            {
                "28" => "Madrid",
                "08" => "Barcelona",
                "46" => "Valencia",
                "41" => "Sevilla",
                "29" => "Málaga",
                _ => codigo
            };
        }
    }

    public class InformeCurso
    {
        public string Archivo { get; set; } = string.Empty;

        public string Curso { get; set; } = string.Empty;
        public string NumeroAAFF { get; set; } = string.Empty;
        public string Grupo { get; set; } = string.Empty;

        public string Edad { get; set; } = string.Empty;

        public string Sexo { get; set; } = string.Empty;

        public string LugarTrabajo { get; set; } = string.Empty;

        public int? P1_1 { get; set; }
        public int? P1_2 { get; set; }

        public int? P2_1 { get; set; }
        public int? P2_2 { get; set; }

        public int? P3_1 { get; set; }
        public int? P3_2 { get; set; }

        public int? P4_1_F { get; set; }
        public int? P4_1_T { get; set; }

        public int? P4_2_F { get; set; }
        public int? P4_2_T { get; set; }

        public int? P5_1 { get; set; }
        public int? P5_2 { get; set; }

        public int? P6_1 { get; set; }
        public int? P6_2 { get; set; }

        public int? P7_1 { get; set; }
        public int? P7_2 { get; set; }

        public int? P8_1 { get; set; }
        public int? P8_2 { get; set; }

        public int? P9_1 { get; set; }
        public int? P9_2 { get; set; }
        public int? P9_3 { get; set; }
        public int? P9_4 { get; set; }
        public int? P9_5 { get; set; }

        public int? P10_1 { get; set; }
        public int? P10_2 { get; set; }

        public string Observaciones { get; set; } = string.Empty;

        public string Fecha { get; set; } = string.Empty;

        public string Error { get; set; } = string.Empty;
    }
}