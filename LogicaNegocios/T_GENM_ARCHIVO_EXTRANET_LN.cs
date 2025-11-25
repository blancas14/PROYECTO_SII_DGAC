using AccesoDatos;
using Entidades;
using Entidades.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GENM_ARCHIVO_EXTRANET_LN
    {
        public Dictionary<string, object> prd_inserta_archivo_extranet(T_GENM_ARCHIVO_EXTRANET o_T_GENM_ARCHIVO_EXTRANET)
        {
            return new T_GENM_ARCHIVO_EXTRANET_DA().prd_inserta_archivo_extranet(o_T_GENM_ARCHIVO_EXTRANET);
        }

        public T_GENM_ARCHIVO_EXTRANET prd_listar_archivo_exranet(string Id_Persona_Juridica, string Id_Usuario, bool flg_usuario)
        {
            return new T_GENM_ARCHIVO_EXTRANET_DA().prd_listar_archivo_exranet(Id_Persona_Juridica, Id_Usuario, flg_usuario);
        }

        public bool prd_get_flg_confidencialidad(string Id_Persona_Juridica, string Id_Usuario)
        {
            return new T_GENM_ARCHIVO_EXTRANET_DA().prd_get_flg_confidencialidad(Id_Persona_Juridica, Id_Usuario);
        }

        public Dictionary<string, object> prd_update_arch_confiden(T_GENM_ARCHIVO_EXTRANET o_T_GENM_ARCHIVO_EXTRANET)
        {
            return new T_GENM_ARCHIVO_EXTRANET_DA().prd_update_arch_confiden(o_T_GENM_ARCHIVO_EXTRANET);
        }

        public List<BEAutocomplete> prd_get_archivo_pj(string Filtro)
        {
            return new T_GENM_ARCHIVO_EXTRANET_DA().prd_get_archivo_pj(Filtro);
        }

        public List<T_GENM_USUARIO> prd_mail_archivos_avsec(int In_Id_Coordinacion_Tecnica)
        {
            return new T_GENM_ARCHIVO_EXTRANET_DA().prd_mail_archivos_avsec(In_Id_Coordinacion_Tecnica);
        }

        public int prd_get_rows_confidencialidad(string Id_Persona_Juridica, string Id_Usuario)
        {
            return new T_GENM_ARCHIVO_EXTRANET_DA().prd_get_rows_confidencialidad(Id_Persona_Juridica, Id_Usuario);
        }

        public T_GENM_ARCHIVO_EXTRANET prd_mail_archivos_avsec_cc(int Id_Coordinacion_Tecnica, int Id_Usuario)
        {
            return new T_GENM_ARCHIVO_EXTRANET_DA().prd_mail_archivos_avsec_cc(Id_Coordinacion_Tecnica, Id_Usuario);
        }

        public Dictionary<string, object> prd_eliminar_archivo_masiva(XElement xEleArchivos)
        {
            return new T_GENM_ARCHIVO_EXTRANET_DA().prd_eliminar_archivo_masiva(xEleArchivos);
        }
        public List<T_GENM_USUARIO> prd_mail_noti_avsec(int In_Id_Coordinacion_Tecnica)
        {
            return new T_GENM_ARCHIVO_EXTRANET_DA().prd_mail_noti_avsec(In_Id_Coordinacion_Tecnica);
        }
        public Dictionary<string, object> prd_inserta_oficio_extranet(T_GENM_ARCHIVO_EXTRANET o_T_GENM_ARCHIVO_EXTRANET, string Index)
        {
            return new T_GENM_ARCHIVO_EXTRANET_DA().prd_inserta_oficio_extranet(o_T_GENM_ARCHIVO_EXTRANET, Index);
        }

        public Dictionary<string, object> prd_inserta_oficio_empresa(T_GEND_OFICIO_PS_EXTRANET o_T_GEND_OFICIO_PS_EXTRANET)
        {
            return new T_GENM_ARCHIVO_EXTRANET_DA().prd_inserta_oficio_empresa(o_T_GEND_OFICIO_PS_EXTRANET);
        }
        public T_GENM_ARCHIVO_EXTRANET prd_get_archivo(int Id_Det_Archivo)
        {
            return new T_GENM_ARCHIVO_EXTRANET_DA().prd_get_archivo(Id_Det_Archivo);
        }
    }
}
