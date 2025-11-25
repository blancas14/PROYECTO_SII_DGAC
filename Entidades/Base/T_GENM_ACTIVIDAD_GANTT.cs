using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Entidades.Base;
using System.Web;

namespace Entidades
{
    public class T_GENM_ACTIVIDAD_GANTT
    {
        public int ID_ACTIVIDAD_GANTT { get; set; }

        public int ID_PROYECTO_GANTT { get; set; }

        [MaxLength(255)]
        [Display(Name = "Descripción")]
        public string DESCRIPCION { get; set; }

        [Display(Name = "Fecha de inicio")]
        public DateTime FECHA_INICIO { get; set; }

        [Display(Name = "Duración")]
        public int DURACION { get; set; }

        [Display(Name = "Progreso")]
        public decimal PROGRESO { get; set; }
        [Display(Name = "Progreso Programado")]
        public decimal PROGRESOPROG { get; set; }

        public DateTime FECHA_FINAL { get; set; }

        public string TIPO { get; set; }

        public int ORDENADOR { get; set; }

        public string DESTINO { get; set; }

        public bool PROXIMO { get; set; }

        public int? P_ID_ACTIVIDAD_GANTT { get; set; }

        public int VERSION { get; set; }

        public bool FLG_ESTADO { get; set; }

        public DateTime FEC_REG { get; set; }

        public int ID_USUARIO_REG { get; set; }

        public DateTime FEC_ACT { get; set; }

        public int ID_USUARIO_ACT { get; set; }

        // ADD 18-07-2019
        public int ID_RECURSO_GANTT { get; set; }
        public Array XID_RECURSO_GANTT { get; set; }
        public string STR_RECURSO_GANTT { get; set; }

        //ADD 01/09/2020
        //GESTION DE COSTOS
        [Display(Name = "Avanzance Programado")]
        public decimal PORC_AVAN_PROG { get; set; }
        [Display(Name = "Monto Asignado")]
        public decimal MONTO_ASIGNADO { get; set; }
        [Display(Name = "Programado Real")]
        public decimal PORC_PROG_REAL { get; set; }
        [Display(Name = "Monto Programado")]
        public decimal MONTO_PROGRAMADO { get; set; }
        [Display(Name = "Monto Pagado")]
        public decimal MONTO_PAGADO { get; set; }
        [Display(Name = "Monto Real Avanzado")]
        public decimal MONTO_REAL_AVAN { get; set; }

    }
}
