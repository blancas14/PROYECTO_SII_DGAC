using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    
    public partial class T_GENM_DISCREPANCIA
    {
        public T_GENM_DISCREPANCIA() 
        { 
        }

        [DataMember]
        public string XDISCREPANCIA { get; set; }
        [DataMember]
        public string XINSPECCION { get; set; }
        [DataMember]
        public string XACTIVIDAD_DS { get; set; }
        [DataMember]
        public string XTIPO_ACTIVIDAD_DS { get; set; }
        [DataMember]
        public string XPERSONA_JURIDICA { get; set; }
        [DataMember]
        public string XESTADO_DISCREPANCIA_DS { get; set; }
        [DataMember]
        public string XTIPO_SUSTENTO { get; set; }
        [DataMember]
        public string XDISCREP_CRI_COORDI_DS { get; set; }
        [DataMember]
        public string XFECHA_VENCIMIENTO { get; set; }
        [DataMember]
        public string DESCRIPCION_ESTADO_DISC { get; set; }
        [DataMember]
        public string DESCRIPCION_CRIPTICIDAD { get; set; }
        [DataMember]
        public string ACCION { get; set; }

        [DataMember]
        public int XVALIDA_LEVANTAMIENTO { get; set; }
        [DataMember]
        public int XVALIDA_VENCIMIENTO { get; set; }
        [DataMember]
        public int XVALIDA_DISCREPANCIA { get; set; }
        [DataMember]
        public int XVALIDA_ESTADO { get; set; }

        
        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string DESCRIPCION_COORDINACION { get; set; }

        
        [DataMember]
        public string DESCRIPCION_NORMA { get; set; }
        

        [DataMember]
        public string VALOR_FECHA { get; set; }

        [DataMember]
        public string NUM_ORDEN { get; set; }

        [DataMember]
        public int ID_TIPO_INSP_AVSEC { get; set; }

        [DataMember]
        public string DES_TIPO_INSP_AVSEC { get; set; }

        [DataMember]
        public int ID_OFICIO_INSPECCION { get; set; }

        [DataMember]
        public string XFECHA_REGISTRO { get; set; }

        [DataMember]
        public string USUARIO_REG_DISCREP { get; set; }

        [DataMember]
        public string OBSERVACION_RESUMEN { get; set; }

        [DataMember]
        public string FLG_DISCREPANCIA { get; set; }

        [DataMember]
        public string DES_CIUDAD { get; set; }

        [DataMember]
        public string DES_GIRO { get; set; }

        [DataMember]
        public string DES_EMPRESA { get; set; }

        [DataMember]
        public int CANT_INSPECCIONES { get; set; }

        [DataMember]
        public int PESO_TOTAL { get; set; }

        [DataMember]
        public string DES_RATIO { get; set; }

        [DataMember]
        public string XID_INSPECCION_LISTA_DSA { get; set; }

        [DataMember]
        public int ID_CONTENIDO_LISTA_DSA { get; set; }

        [DataMember]
        public int INDICE { get; set; }

        [DataMember]
        public string XFECHA_INSPECCION { get; set; }

    }
}
