using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_INICIO_LV
    {
        public T_MAE_INICIO_LV() { }

        public string XID_INICIO_LV { get; set; }

        [Display(Name = "Coordinación Técnica")]
        public string XID_COORDINACION_TECNICA { get; set; }

        public string DESC_CT { get; set; }
    }
}
