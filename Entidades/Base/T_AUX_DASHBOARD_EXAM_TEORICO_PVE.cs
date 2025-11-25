using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_AUX_DASHBOARD_EXAM_TEORICO_PVE
    {
        public int ID_CATEGORIA { get; set; }
        public int ID_ANO { get; set; }
        public int ID_MES { get; set; }
        public int ID_ESCUELA { get; set; }
        public int ID_TIEMPO_LICENCIA { get; set; }
        public int ID_USUARIO { get; set; }
        public bool FLG_APROBADO { get; set; }
    }
}
