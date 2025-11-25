using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Entidades.Base;

namespace Entidades
{
    public class T_MAE_FIESTAS_ANO : BEPaginacion
    {
        public T_MAE_FIESTAS_ANO()
        {
            this.FECHA = DateTime.Now;
        }

        public int ID_FIESTA_ANO { get; set; }

        [Display(Name = "Fecha")]
        [Required]
        public DateTime FECHA { get; set; }

        [Display(Name = "Descripción")]
        [Required]
        public string DESCRIPCION { get; set; }

        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        public DateTime FEC_REG { get; set; }

        public int ID_USUARIO_REG { get; set; }

        public DateTime FEC_ACT { get; set; }

        public int ID_USUARIO_ACT { get; set; }

        [Display(Name = "Fecha Inicio")]
        public string FECHA_DESDE { get; set; }

        [Display(Name = "Fecha Final")]
        public string FECHA_HASTA { get; set; }
    }
}
