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
    public class T_GENM_CONSOLIDADO_PI : BEPaginacion
    {
        public int ID_CONSOLIDADO_PI { get; set; }

        [Display(Name = "Proyecto")]
        public string NOMBRE { get; set; }

        [Display(Name = "Descripción")]
        [MaxLength(250, ErrorMessage = "La descripción no puede tener más de 250 caracteres.")]
        public string DESCRIPCION { get; set; }

        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        public DateTime FEC_REG { get; set; }

        [Display(Name = "Registrador")]
        public int ID_USUARIO_REG { get; set; }

        public DateTime FEC_ACT { get; set; }

        public int ID_USUARIO_ACT { get; set; }

        public string ESTADO { get; set; }

        [Display(Name = "Responsable")]
        public int ID_TRABAJADOR { get; set; }

        [Display(Name = "Prioridad")]
        public int ID_PRIORIDAD_PI { get; set; }

        [Display(Name = "Observación")]
        [MaxLength(250, ErrorMessage = "La observación no puede tener más de 250 caracteres.")]
        public string OBSERVACION { get; set; }

        public string USUARIO { get; set; }

        public string RESPONSABLE { get; set; }

        [Display(Name = "Macroregión")]
        public string MACROREGION { get; set; }

        public string REGION { get; set; }

        [Display(Name = "Región")]
        public string ID_DEPARTAMENTO { get; set; }

        public List<T_GENM_ACTIVIDAD_PI> lGenmActividadPI { get; set; }

        public int NUMERO { get; set; }

        [Display(Name = "Fecha Inicio")]
        public string FECHA_INICIO { get; set; }

        [Display(Name = "Fecha Fin")]
        public string FECHA_FINAL { get; set; }

        public string PRIORIDAD { get; set; }

        public int VERSION { get; set; }

        [Display(Name = "Lecciones Aprendidas")]
        [MaxLength(4000, ErrorMessage = "Lecciones Aprendidas no puede tener más de 3000 caracteres.")]
        public string LECCIONES { get; set; }

        [Display(Name = "Monto de inversión")]
        public decimal INVERSION { get; set; }

        [Display(Name = "Coordinador de validación")]
        public int ID_EVALUADOR { get; set; }

        public string EVALUADOR { get; set; }

        [Display(Name = "Aeródromo ")]
        public int ID_AERODROMO { get; set; }

        [Display(Name = "Explotador de Aeródromo ")]
        public int ID_PERSONA_JURIDICA { get; set; }

        [Display(Name = "Ubigeo ")]
        public string UBIGEO { get; set; }
    }
}
