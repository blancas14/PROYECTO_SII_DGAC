using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_MOTOR_AERONAVE_PA
    {
        public T_GENM_MOTOR_AERONAVE_PA() { }

        [DataMember]
        public string XMOTOR_AERONAVE_PA { get; set; }

        [DataMember]
        public string XAERONAVE_PA { get; set; }

        [DataMember]
        public string XITEM { get; set; }

        [DataMember]
        public string XPOSICION_MOTOR_PA { get; set; }

        [DataMember]
        public string XMODELO_PA { get; set; }

        [DataMember]
        public string XFABRICANTE_PA { get; set; }

        [DataMember]
        public string DESCRIPCION_FABRICANTE { get; set; }

        [DataMember]
        public string DESCRIPCION_MODELO { get; set; }

        [DataMember]
        public string DESCRIPCION_POSICION { get; set; }

        [DataMember]
        public string DESCRIPCION_SITUACION { get; set; }

        [DataMember]
        public List<T_GEND_POSICION_MOTOR_PA> PosicionMotor { get; set; }
        [DataMember]
        public List<T_GEND_MOT_AERO_IDEN_DIS_LI_PA> IdentificadorDisco { get; set; }
        [DataMember]
        public string XIDENTIFICADOR_DISCO_LIMITANTE { get; set; }
        [DataMember]
        public string MATRICULA { get; set; }
        [DataMember]
        public int CONTREGISTRO { get; set; }

        [DataMember]
        public string XFECHA_TURNM { get; set; }

        [DataMember]
        public string XFECHA_CURM { get; set; }

        [DataMember]
        public string XUNIDAD_MEDIDA_CALENDARIO { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public int ROWN { get; set; }

        [DataMember]
        public string DESCRIPCION_INSPECCION { get; set; }

        [DataMember]
        public string XID_SITUACION_MOTOR_LAST_PARTE { get; set; }

        [DataMember]
        public string XMES { get; set; }

        [DataMember]
        public string XANO { get; set; }

        [DataMember]
        public string XNUMERO_SERIE { get; set; }

        [DataMember]
        public string XID_PROPULSION { get; set; }

        [DataMember]
        public string DESC_PROPULSION { get; set; }

        [DataMember]
        public int ITEM { get; set; }
    }
}
