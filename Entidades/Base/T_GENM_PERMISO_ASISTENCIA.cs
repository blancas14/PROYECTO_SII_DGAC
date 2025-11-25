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
    public class T_GENM_PERMISO_ASISTENCIA : BEPaginacion
    {
        public T_GENM_PERMISO_ASISTENCIA()
        {
            this.FECHA_INICIO = DateTime.Now;
            this.FECHA_FINAL = DateTime.Now;
        }

        public int ID_PERMISO_ASISTENCIA { get; set; }

        [Display(Name = "Tipo Permiso")]
        public int ID_TIPO_PERMISO_ASISTENCIA { get; set; }

        public string TIPO_PERMISO_ASISTENCIA { get; set; }

        [Display(Name = "Trabajador")]
        public int ID_TRABAJADOR { get; set; }

        public string NOMBRE_PERSONAL { get; set; }

        //[Display(Name = "Fecha")]
        //public DateTime FECHA_TRAMITE { get; set; }

        public bool FLG_RANGO_FECHAS { get; set; }

        [Display(Name = "Fecha")]
        public DateTime FECHA_INICIO { get; set; }

        [Display(Name = "Fecha")]
        public DateTime FECHA_FINAL { get; set; }

        [Display(Name = "Hora Salida")]
        [MaxLength(20)]
        public string HORA_SALIDA { get; set; }

        [Display(Name = "Hora Retorno")]
        [MaxLength(20)]
        public string HORA_RETORNO { get; set; }

        [Display(Name = "Observaciones")]
        [MaxLength(500)]
        public string DESCRIPCION { get; set; }

        [Display(Name = "Con goce de haber ")]
        public bool FLG_GOCE_HABER { get; set; }

        [Display(Name = "A cuenta de vacaciones")]
        public bool FLG_CUENTA_VACACIONES { get; set; }

        [Display(Name = "Autoriza")]
        public int ID_RESPONSABLE_ASISTENCIA { get; set; }

        public string RESPONSABLE_ASISTENCIA { get; set; }

        [Display(Name = "Respuesta")]
        public string RESPUESTA { get; set; }

        public bool FLG_VALIDADO { get; set; }

        public bool FLG_AUTORIZADO { get; set; }

        [Display(Name = "Estado")]
        public bool FLG_ATENDIDO { get; set; }

        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        public DateTime FEC_REG { get; set; }

        public int ID_USUARIO_REG { get; set; }

        public DateTime FEC_ACT { get; set; }

        public int ID_USUARIO_ACT { get; set; }

        [Display(Name = "Coordinación")]
        public int ID_COORDINACION_TECNICA { get; set; }

        public string DESC_COORDINACION_TECNICA { get; set; }

        [Display(Name = "Dirección")]
        public int ID_DIRECCION_MTC { get; set; }

        public string DESC_DIRECCION_MTC { get; set; }

        [Display(Name = "Desde")]
        public string FECHA_DESDE { get; set; }

        [Display(Name = "Hasta")]
        public string FECHA_HASTA { get; set; }

        [Display(Name = "Evidencia")]
        public HttpPostedFileBase File { get; set; }

        public string ARCHIVO { get; set; }

        public string XFECHA_INICIO { get; set; }

        public string XFECHA_FINAL { get; set; }

        public int SALDO_DIAS { get; set; }
    }
}
