using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public class T_GENM_DATOS_SINIOR : BEPaginacion
    {
        [DataMember]
        public int ID_DATOS_SINIOR { get; set; }

        [DataMember]
        public string CODIGO { get; set; }

        [DataMember]
        public string USUARIO { get; set; }

        [DataMember]
        public string NOTIFICADOR { get; set; }

        [DataMember]
        public string FECHAOCURRENCIA { get; set; }

        [DataMember]
        public string FECHA { get; set; }

        [DataMember]
        public string HORAOCURRENCIA { get; set; }

        [DataMember]
        public string AERODROMO { get; set; }

        [DataMember]
        public string CIUDAD { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string NUMEROGENERADO { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public bool FLG_RESPUESTA { get; set; }

        [DataMember]
        public bool FLG_BOTON { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public T_GEND_REGISTRO_SINOV o_T_GEND_REGISTRO_SINOV { get; set; }

        [DataMember]
        public List<T_GEND_REGISTRO_SINOV> l_T_GEND_REGISTRO_SINOV { get; set; }

        [DataMember]
        public int ID_ESTADO_ATENCION { get; set; }

        [DataMember]
        public string PORCENTAJE_ESTADO { get; set; }

        [DataMember] 
        public string PORCENTAJE_AVSEC { get; set; }

        [DataMember] 
        public string PORCENTAJE_AIR { get; set; }
        
        [DataMember] 
        public string PORCENTAJE_NAV { get; set; }

        [DataMember] 
        public string PORCENTAJE_AGA { get; set; }

        [DataMember] 
        public string PORCENTAJE_OPS { get; set; }

    }
}
