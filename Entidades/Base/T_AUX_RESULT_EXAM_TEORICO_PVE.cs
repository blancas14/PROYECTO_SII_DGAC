using dotless.Core.Parser.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class T_AUX_RESULT_EXAM_TEORICO_PVE
    {
        public string DESCRIPCION { get; set; }
        public int VALOR { get; set; }
        public string COLOR { get; set; }
        public string CATEGORIA { get; set; }
        public bool FLG_APROBADO { get; set; }
        public int TOTAL_APROBADO { get; set; }
        public int TOTAL_DESAPROBADO { get; set; }
        public int TOTAL_EXAMEN_TEORICO { get; set; }
        public int TOTAL_USUARIO { get; set; }
        public int TOTAL_ESCUELA { get; set; }
        public int APROBADO { get; set; }
        public int DESAPROBADO { get; set; }
        public string DESC_CATEGORIA { get; set; }
    }
}
