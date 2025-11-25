using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Entidades.Base;

namespace Entidades
{
    public class T_MAE_PRIORIDAD_GANTT : BEPaginacion
    {
        public int ID_PRIORIDAD_GANTT { get; set; }

        [Display(Name = "Descripción")]
        public string DESCRIPCION { get; set; }

        [Display(Name = "Orden")]
        public int ORDEN { get; set; }

        [Display(Name = "Color")]
        public string COLOR { get; set; }

        [Display(Name = "Fondo")]
        public string FONDO { get; set; }

        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        public DateTime FEC_REG { get; set; }

        public int ID_USUARIO_REG { get; set; }

        public DateTime FEC_ACT { get; set; }

        public int ID_USUARIO_ACT { get; set; }
    }
}
