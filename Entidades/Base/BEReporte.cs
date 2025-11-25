using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class BEReporte
    {
        public string NOMBRE_REPORTE { get; set; }
        public string PARAMETROS { get; set; }
        public string RUTA_REPORTE { get; set; }
        public byte[] REPORTE { get; set; }
        public string KEY1 { get; set; }
        public string KEY2 { get; set; }
        public string CONTADOR { get; set; }
        public string REPORT_VIEW { get; set; }
        public StringBuilder strHtml { get; set; }
        public int FLG_EXPORT { get; set; }
        public int FLG_PRINT { get; set; }
        public int ID_PAGO_ONLINE { get; set; }
    }
}
