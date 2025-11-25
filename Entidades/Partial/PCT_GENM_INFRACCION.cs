using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_INFRACCION
    {
        public T_GENM_INFRACCION()    { }

        [DataMember]
        public string XID_INFRACCION { get; set; }


        #region LISTAS UTILIZADAS

        public List<T_MAE_ANO> l_MAE_ANO { get; set; }

        public List<T_MAE_TIPO_INFRACTOR> l_MAE_TIPO_INFRACTOR { get; set; }

        public List<T_GENM_DEPARTAMENTO> l_GENM_DEPARTAMENTO { get; set; }

        public List<T_GENM_PROVINCIA> l_GENM_PROVINCIA { get; set; }

        public List<T_GENM_DISTRITO> l_GENM_DISTRITO { get; set; }

        public List<T_MAE_AERODROMO> l_MAE_AERODROMO { get; set; }

        public List<T_MAE_TIPO_SOLICITANTE> l_MAE_TIPO_SOLICITANTE { get; set; }

        public List<T_MAE_TIPO_DOC_TRAMITE> l_MAE_TIPO_DOC_TRAMITE { get; set; }

        public List<T_MAE_TIPO_INFRACCION> l_T_Mae_Tipo_Infraccion { get; set; }

        public List<T_MAE_INFRACTOR> l_Mae_Infractor { get; set; }

        public List<T_MAE_TIPO_ARCHIVO_JIAC> l_mae_Tipo_ArchivoJIAC { get; set; }

        public List<T_GEND_ARCHIVO_DIGITAL_JIAC> l_GendArchivoJIAC { get; set; }
        

        #endregion

        #region CAMPOS REFERENCIA

        [DataMember]
        public string XID_TIPO_INFRACCION { get; set; }

        public List<string> XID_TIPO_INFRACCION_2 { get; set; }

        [DataMember]
        public string XID_TIPO_DOC_TRAMITE { get; set; }

        [DataMember]
        public string DESC_DOC_TRAMITE { get; set; }

        [DataMember]
        public string DESC_T_INFRACCION { get; set; }

        [DataMember]
        public string XANO { get; set; }

        [DataMember]
        public string XID_TIPO_INFRACTOR { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public string XID_PERSONA_NATURAL { get; set; }

        [DataMember]
        public bool FLG_INFRACTOR { get; set; }

        [DataMember]
        public string DOC_INFRACTOR { get; set; }

        [DataMember]
        public string DOC_SOLICITANTE { get; set; }

        [DataMember]
        public string NOMBRE_INFRACTOR { get; set; }

        [DataMember]
        public string NOMBRE_SOLICITANTE { get; set; }

        [DataMember]
        public string TIPO_FUNCION_INFRACTOR { get; set; }

        [DataMember]
        public string XDEPARTAMENTO { get; set; }

        [DataMember]
        public string XPROVINCIA { get; set; }

        [DataMember]
        public string XDISTRITO { get; set; }

        [DataMember]
        public string XAERODROMO { get; set; }

        [DataMember]
        public string XID_UNIDAD_ORGANICA { get; set; }

        [DataMember]
        public string XID_TIPO_SOLICITANTE { get; set; }

        [DataMember]
        public string XID_PERSONAL_JURIDICA_SOL { get; set; }

        [DataMember]
        public string XID_PERSONAL_NATURAL_SOL { get; set; }

        [DataMember]
        public string XID_TIPO_DOC_ORIGEN_SOME { get; set; }


        [DataMember]
        public string XID_ANO_ORIGEN_SOM { get; set; }

        [DataMember]
        public string STR_FFEC_HECHO { get; set; }

        [DataMember]
        public string STR_FFEC_SOME { get; set; }

        [DataMember]
        public DateTime FEC_APROB { get; set; }

        [DataMember]
        public int ID_USUARIO_APROB { get; set; }

        #endregion

        #region CAMPOS DETALLE INFRACCION

        [DataMember]
        public string STR_T_INFRACTOR { get; set; }

        [DataMember]
        public int ID_FOTO { get; set; }

        [DataMember]
        public string STR_DOC_INFRACTOR { get; set; }

        [DataMember]
        public string STR_NOM_CONTACTO { get; set; }

        [DataMember]
        public string DISTRITO { get; set; }

        [DataMember]
        public string DESC_AERODROMO { get; set; }

        [DataMember]
        public string STR_TIPO_SOLICITANTE { get; set; }

        [DataMember]
        public string STR_NUM_EXPEDIENTE { get; set; }

        [DataMember]
        public string DESC_TRAMITE_SOM { get; set; }

        [DataMember]
        public string ARCHIVO_FOTO { get; set; }
        
        [DataMember]
        public string FOTO { get; set; }

        [DataMember]
        public string STR_CATEGORIA { get; set; }

        [DataMember]
        public string STR_REPRESENTANTE{ get; set; }

        [DataMember]
        public DateTime FEC_HECHO_INI { get; set; }

        [DataMember]
        public DateTime FEC_HECHO_FIN { get; set; }

        [DataMember]
        public string DIRECCION { get; set; }

        [DataMember]
        public string DIREC_PROCESAL { get; set; }

        #endregion


        #region CAMPOS PARA EL REPORTE

        //REGISTRO DEL DOCUMENTO
        [DataMember]
        public string NUM_DOC_INI { get; set; }

        [DataMember]
        public string NUM_DOC_EXP  { get; set; }

        //DATOS DEL INFRACTOR
        [DataMember]
        public string NOM_INFRACTOR { get; set; }

        [DataMember]
        public string CATEGORIA_INFRACTOR { get; set; }

        //INFRACCION
        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string LUGAR_INFRACCION { get; set; }

        [DataMember]
        public string STR_FECHA_HECHO { get; set; }

        //ORIGEN DEL SOMETIMIENTO
        [DataMember]
        public string AREA_SOLICITANTE { get; set; }

        [DataMember]
        public string NUM_DOCU_INICIO { get; set; }

        [DataMember]
        public string STR_FECHA_SOME { get; set; }

        [DataMember]
        public string DESC_ESTADO { get; set; }

        [DataMember]
        public string COLOR { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }

        [DataMember]
        public string STR_DOCUMENTO_SOMETIMIENTO { get; set; }

        #endregion


        [DataMember]
        public string XID_CATEGORIA_INFRACTOR { get; set; }

    }
}
