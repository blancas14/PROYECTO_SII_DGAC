using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GEND_ITEM_EVAL_CLINICA_FICHA
    {
        public T_GEND_ITEM_EVAL_CLINICA_FICHA(){}
        [DataMember]
        public int ORDEN { get; set; }
        [DataMember]
        public string DESCRIPCION { get; set; }
        [DataMember]
        public string XID_ITEM_EVAL_CLINICA_FICHA { get; set; }
        [DataMember]
        public string XID_FICHA_EXAMEN { get; set; }    
        [DataMember]
        public string XID_EVALUACION_CLINICA { get; set; }
        [DataMember]
        public string XID_ITEM_EVALUACION_CLINICA { get; set; }
        [DataMember]
        public string XID_TIPO_RESULTADO_EXAMEN { get; set; }
        [DataMember]
        public string XID_TIPO_CONTROL_MEDICO { get; set; }
        [DataMember]
        public string XID_MEDICO_EXA_ESP { get; set; }
        [DataMember]
        public string NOMBRE_REFERENCIAL { get; set; }
        [DataMember]
        public string NOMBRE_FILE { get; set; }
        [DataMember]
        public string RUTA_FILE { get; set; }
        [DataMember]
        public string FLG_ACTUALIZAR_FILE { get; set; }
    }
}
