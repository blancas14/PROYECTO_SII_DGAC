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
    public enum TipoProyectoGantt
    {
        Infraestructura,
        General
    }

    public class T_GENM_PROYECTO_GANTT : BEPaginacion
    {
        public T_GENM_PROYECTO_GANTT()
        {
            VERSIONES = new List<int>();
            FECHA_INICIO = DateTime.Now;
            FECHA_FINAL = DateTime.Now.AddDays(1);
            DIAS_NOTIFICACION = 5;
            TIPO = "general";
        }

        public int ID_PROYECTO_GANTT { get; set; }

        [Display(Name = "Prioridad")]
        public int ID_PRIORIDAD_GANTT { get; set; }

        [MaxLength(255)]
        [Display(Name = "Título")]
        public string TITULO { get; set; }

        [Display(Name = "Descripción")]
        [MaxLength(500, ErrorMessage = "La descripción no puede tener más de 500 caracteres.")]
        public string DESCRIPCION { get; set; }

        public int VERSION { get; set; }

        [Display(Name = "Monto de inversión")]
        public decimal INVERSION { get; set; }

        [Display(Name = "Fecha Inicio")]
        public DateTime FECHA_INICIO { get; set; }

        [Display(Name = "Fecha Final")]
        public DateTime FECHA_FINAL { get; set; }

        [Display(Name = "Descripción")]
        [MaxLength(500, ErrorMessage = "La descripción no puede tener más de 500 caracteres.")]
        public string OBSERVACION { get; set; }

        [Display(Name = "Lecciones Aprendidas")]
        [MaxLength(4000, ErrorMessage = "Lecciones Aprendidas no puede tener más de 3000 caracteres.")]
        public string LECCIONES { get; set; }

        public bool FLG_APROBADO { get; set; }

        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        public DateTime FEC_REG { get; set; }

        public int ID_USUARIO_REG { get; set; }

        public DateTime FEC_ACT { get; set; }

        public int ID_USUARIO_ACT { get; set; }

        public string USUARIO { get; set; }

        public string PRIORIDAD { get; set; }

        public string PRIORIDAD_COLOR { get; set; }

        public string PRIORIDAD_FONDO { get; set; }

        public int ID_TRABAJADOR { get; set; }

        public List<int> VERSIONES { get; set; }

        public string TIPO_RECURSO { get; set; }

        public int H_VERSION { get; set; }

        public string MOTIVO { get; set; }

        [Display(Name = "Tipo Notificación")]
        public string TIPO_NOTIFICACION { get; set; }

        [Display(Name = "N° Días")]
        public int DIAS_NOTIFICACION { get; set; }

        [Display(Name = "Tipo")]
        public string TIPO { get; set; }

        public int ID_PROYECTO_INFRA_GANTT { get; set; }

        // Add 18/11/2019
        [MaxLength(255)]
        [Display(Name = "Código O.A.C.I")]
        public string CODIGO_OACI { get; set; }

        //Add 23706/2020
        public string XDEPARTAMENTO { get; set; }
        public string XPROVINCIA { get; set; }
        public string XDISTRITO { get; set; }
    }
}
