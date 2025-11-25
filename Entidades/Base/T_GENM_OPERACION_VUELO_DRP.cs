using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_OPERACION_VUELO_DRP : BEPaginacion
    {
        [DataMember]
        public int ID_OPERACION_VUELO { get; set; }
        [DataMember]
        public int ID_FILE_OPERACION { get; set; }
        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public DateTime FEC_OPERACION { get; set; }
        [DataMember]
        public int ID_ANO { get; set; }
        [DataMember]
        public int ID_MES { get; set; }
        [DataMember]
        public string OACI_ORIGEN { get; set; }
        [DataMember]
        public string OACI_DESTINO { get; set; }
        [DataMember]
        public int PASJ_PAG_DIR { get; set; }
        [DataMember]
        public int PASJ_CONEX { get; set; }
        [DataMember]
        public int PASJ_NO_PAG { get; set; }
        [DataMember]
        public int PASJ_TRANSITO { get; set; }
        [DataMember]
        public int TOT_PASJ { get; set; }
        [DataMember]
        public int TOT_INFAN { get; set; }
        [DataMember]
        public decimal CARGA_DIR { get; set; }
        [DataMember]
        public decimal CARGA_CONEX {get;set;}
        [DataMember]
        public decimal TOT_CARGA { get; set; }
        [DataMember]
        public decimal CORREO_DIR { get; set; }
        [DataMember]
        public decimal CORREO_CONEX { get; set; }
        [DataMember]
        public decimal TOT_CORREO { get; set; }
        [DataMember]
        public int VUEL_REALI {get;set;}
        [DataMember]
        public decimal DISTANCIA { get; set; }
        [DataMember]
        public int CAP_ASIEN {get;set;}
        [DataMember]
        public decimal FAC_OCU_PASJ { get; set; }
        [DataMember]
        public decimal CAP_CARGA { get; set; }
        [DataMember]
        public decimal FAC_OCU_CARGA { get; set; }
        [DataMember]
        public string NUM_VUELO {get;set;}
        [DataMember]
        public string MATRICULA { get; set; }
        [DataMember]
        public string FAB_AERONAVE { get; set; }
        [DataMember]
        public string MOD_AERONAVE { get; set; }
        [DataMember]
        public string ESTADO {get;set;}
        [DataMember]
        public string OBSERVACION {get;set;}
        [DataMember]
        public bool FLG_ESTADO {get;set;}
        [DataMember]
        public int ID_USUARIO_REG {get;set;}
        [DataMember]
        public DateTime FEC_REG {get;set;}
        [DataMember]
        public int ID_USUARIO_ACT {get;set;}
        [DataMember]
        public DateTime FEC_ACT {get;set;}

        [DataMember]
        public string CONTENINTE { get; set; }
        [DataMember]
        public string PAIS { get; set; }
        [DataMember]
        public string ORIGEN { get; set; }
        [DataMember]
        public string DESTINO { get; set; }

        [DataMember]
        public string DESIGNADOR_OACI { get; set; }
        [DataMember]
        public decimal PESO_MAXIMO { get; set; }

    }
}
