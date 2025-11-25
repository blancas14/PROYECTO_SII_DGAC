using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_REPORTE_JIAC
    {
        public T_GEND_REPORTE_JIAC() { }

        public List<T_GENM_INFRACCION> l_T_Genm_Infraccion { get; set; }

        public List<T_GEND_DETALLE_INFRACCION> l_T_Gend_Detalle_Infrac { get; set; }

        public List<T_GEND_DISPOSICION_INFRACCION> l_T_Gend_Disposicion_Infrac { get; set; }

        public List<T_MAE_UNIDAD_ORGANICA> l_Tmae_Unidad_Organica { get; set; }

        public List<T_MAE_UNIDAD_ACCION> l_Tmae_Unidad_Accion { get; set; }

        public List<T_GEND_PAGOS_INFRACCION> l_TGend_Pagos_Coactivo { get; set; }

    }
}
