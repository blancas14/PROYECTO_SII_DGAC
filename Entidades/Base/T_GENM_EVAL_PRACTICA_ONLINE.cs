using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_EVAL_PRACTICA_ONLINE
    {
        [DataMember]
        public int ID_EVAL_PRACTICA_ONLINE { get; set; }

        [DataMember]
        public int ID_CONCEPTO_EVAL_PRACTICA { get; set; }

        [DataMember]
        public int ID_SOLICITANTE_EVALUACION { get; set; }

        [DataMember]
        public int ID_ESTADO_SOLICITUD_EVAL { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FECHA_SOLICITUD { get; set; }

        /*DATOS DEL CONCEPTO*/
        public T_GENM_CONCEPTO_EVAL_PRACTICA o_GENM_CONCEPTO_EVAL_PRACTICA { get; set; }

        /*DATOS DEL SOLICITANTE*/
        [DataMember]
        public T_GENM_SOLICITANTE_EVALUACION o_GENM_SOLICITANTE_EVALUACION { get; set; }

        /*DATOS DEL REQUISITO*/
        public T_GENM_REQUISITO_EVALUACION o_GENM_REQUISITO_EVALUACION { get; set; }

        /*FILES ADJUNTADOS*/
        [DataMember]
        public List<T_GEND_FILE_EVAL_PRACTICA> l_GEND_FILE_EVAL_PRACTICA { get; set; }

        /*REQUISITOS*/
        [DataMember]
        public List<T_GENM_REQUISITO_EVALUACION> l_GENM_REQUISITO_EVALUACION { get; set; }

        /*CONCEPTO_TUPA*/
        [DataMember]
        public T_GENM_CONCEPTO_TUPA o_GENM_CONCEPTO_TUPA { get; set; }

        /*DETALLE CONCEPTO_TUPA*/
        [DataMember]
        public T_GEND_CONCEPTO_PAGO_TUPA o_GEND_CONCEPTO_PAGO_TUPA { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public bool FLG_PAGO_TUPA { get; set; }

        [DataMember]
        public int ID_NACIONALIDAD { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }

        [DataMember]
        public string OBSERVACION_DESA { get; set; }

    }
}
