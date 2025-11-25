using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_EVALUACION_COMPLEMENTARIA
    {
        public T_GENM_EVALUACION_COMPLEMENTARIA()
        {
        }

        [DataMember]
        public string XID_EVALUACION_COMPLEMENTARIA { get; set; }

        [DataMember]
        [Display(Name = "Giro")]
        public string DESC_GIRO { get; set; }

        [DataMember]
        [Display(Name = "Habilitación")]
        public string DESC_HABILITACION { get; set; }

        [DataMember]
        [Display(Name = "Lista Verificación")]
        public string DESC_LISTA_VERIFICACION { get; set; }

        [DataMember]
        [Display(Name = "Empresa")]
        public string DESC_EMPRESA { get; set; }

        [DataMember]
        public string XID_INSPECCION { get; set; }

        [DataMember]
        public bool FLG_EVALUACION { get; set; }

        [DataMember]
        public string DESC_TIPO_EVALUACION { get; set; }

        [DataMember]
        public string DESC_TIPO_CHEQUEO { get; set; }

        [DataMember]
        public string DESC_LISTA { get; set; }

        [DataMember]
        public string DESC_ANIO { get; set; }

        [DataMember]
        public string DESC_MES { get; set; }

        [DataMember]
        public string DESC_ESTADO { get; set; }

        [DataMember]
        public string NOMBRE_INSPECTOR { get; set; }

        [DataMember]
        public string DESC_AERODROMO_INICIO { get; set; }

        [DataMember]
        public string DESC_AERODROMO_FIN { get; set; }

        [DataMember]
        public string DESC_MATRICULA { get; set; }

        [DataMember]
        public string DESC_SERIE { get; set; }

        [DataMember]
        public string DESC_FABRICANTE { get; set; }

        [DataMember]
        public string DESC_MODELO { get; set; }

        [DataMember]
        public string DESC_FECHA_INSPECCION { get; set; }

        [DataMember]
        public string NOMBRE_INSTRUCTOR { get; set; }

        [DataMember]
        public int V_TIPO_CHEQUEO { get; set; }

        [DataMember]
        public string NOMBRE_EVALUADO { get; set; }

        [DataMember]
        public string DESC_ESTADO_EVALUACION { get; set; }

        [DataMember]
        public string XFECHA_PROGRAMACION { get; set; }

        [DataMember]
        public int ID_ESTADO_PROGRAMACION { get; set; }

        [DataMember]
        public string OBSERVACION_GENERAL { get; set; }

        [DataMember]
        public int ID_TIPO { get; set; }

        [DataMember]
        public string DESC_DIMENSION_IDE { get; set; }

        [DataMember]
        public string DESC_SUB_DIMENSION_IDE { get; set; }

        [DataMember]
        public string DESC_RESULTADO { get; set; }

        [DataMember]
        public int ID_TIPO_CONFIGURACION { get; set; }
        
    }
}
