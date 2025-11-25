using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_PV_EMISION_PERMIS_VUELO : BEPaginacion
    {
        [DataMember]
        public int ID_PV_EMISION_PERMIS_VUELO { get; set; }
        [DataMember]
        public int ID_PV_SOLICITUD_PERMISO { get; set; }
        [DataMember]
        public int CONT_PERMISO_GLOBAL { get; set; }
        [DataMember]
        public int CONT_PERMISO_VUELO_NACIONAL { get; set; }
        [DataMember]
        public int CONT_PERMISO_VUELO_INTERNACI { get; set; }
        [DataMember]
        public int CONT_PERMISO_PVN { get; set; }
        [DataMember]
        public int CONT_PERMISO_PVI { get; set; }
        [DataMember]
        public int CONT_PERMISO_PVO { get; set; }
        [DataMember]
        [Display(Name = "Código del permiso")]
        public string TIPO_CODIGO { get; set; }
        [DataMember]
        [Display(Name="Numeración del permiso")]
        public string NUMERACION { get; set; }
        [DataMember]
        public int ID_ANO { get; set; }
        [DataMember]
        public string CORRELATIVO { get; set; }
        [DataMember]
        public string FECHA_EMISION { get; set; }
        [DataMember]
        public string FECHA_PERMISO_INICIO { get; set; }
        [DataMember]
        public string FECHA_PERMISO_FIN { get; set; }
        [DataMember]
        [Display(Name = "Notas adicionales al permiso de vuelo a emitir:")]
        public string OBSERVACION_EMISION { get; set; }
        [DataMember]
        public bool FLG_ACTUALIZACION { get; set; }
        [DataMember]
        public int NUM_ACTUALIZACION { get; set; }
        [DataMember]
        public int ID_PV_FILE_EMISION_PERMISO { get; set; }
        [DataMember]
        public string CORREO_PARA { get; set; }
        [DataMember]
        public string CORREO_CC { get; set; }
        [DataMember]
        public string COMENTARIO_CORREO { get; set; }
        [DataMember]
        public bool FLG_ACTIVO { get; set; }
        [DataMember]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}
