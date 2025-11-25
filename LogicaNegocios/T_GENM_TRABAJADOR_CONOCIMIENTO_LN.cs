using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_TRABAJADOR_CONOCIMIENTO_LN
    {
        public Dictionary<string, object> PRD_INSERT_KNOW_UNI(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_INSERT_KNOW_UNI(o_Conocimiento);
        }
        public Dictionary<string, object> PRD_UPDATE_KNOW_UNI(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_UPDATE_KNOW_UNI(o_Conocimiento);
        }
        public List<T_GENM_TRABAJADOR_CONOCIMIENTO> PRD_PAG_CONOCIMIENTO(T_GENM_TRABAJADOR_CONOCIMIENTO obj_COnocimiento)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_PAG_CONOCIMIENTO(obj_COnocimiento);
        }
        public T_GENM_TR_FILE_EXPERIENCIA PRD_MSELECT_FILE_KNOW(T_GENM_TR_FILE_EXPERIENCIA o_T_GENM_TR_FILE_EXPERIENCIA)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_MSELECT_FILE_KNOW(o_T_GENM_TR_FILE_EXPERIENCIA);
        }
        public Dictionary<string, object> PRD_REMOVE_CONOCIMIENTO_TR(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_REMOVE_CONOCIMIENTO_TR(o_Conocimiento);
        }
        public T_GENM_TRABAJADOR_CONOCIMIENTO PRD_MSELECT_CONOCIMIENTO(string XID_TRABAJADOR_CONOCIMIENTO)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_MSELECT_CONOCIMIENTO(XID_TRABAJADOR_CONOCIMIENTO);
        }

        public Dictionary<string, object> PRD_INSERT_KNOW_NO_UNI(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_INSERT_KNOW_NO_UNI(o_Conocimiento);
        }
        public Dictionary<string, object> PRD_UPDATE_KNOW_NO_UNI(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_UPDATE_KNOW_NO_UNI(o_Conocimiento);
        }

        public Dictionary<string, object> PRD_INSERT_ESCOLARES(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_INSERT_ESCOLARES(o_Conocimiento);
        }
        public Dictionary<string, object> PRD_UPDATE_ESCOLARES(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_UPDATE_ESCOLARES(o_Conocimiento);
        }

        public Dictionary<string, object> PRD_INSERT_ESPECIALIZACION(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_INSERT_ESPECIALIZACION(o_Conocimiento);
        }
        public Dictionary<string, object> PRD_UPDATE_ESPECIALIZACION(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_UPDATE_ESPECIALIZACION(o_Conocimiento);
        }

        public Dictionary<string, object> PRD_INSERT_SEMINARIO(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_INSERT_SEMINARIO(o_Conocimiento);
        }
        public Dictionary<string, object> PRD_UPDATE_SEMINARIO(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_UPDATE_SEMINARIO(o_Conocimiento);
        }

        public Dictionary<string, object> PRD_INSERT_PUBLICACION(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_INSERT_PUBLICACION(o_Conocimiento);
        }
        public Dictionary<string, object> PRD_UPDATE_PUBLICACION(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_UPDATE_PUBLICACION(o_Conocimiento);
        }

        public Dictionary<string, object> PRD_INSERT_INFORMATICA(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_INSERT_INFORMATICA(o_Conocimiento);
        }
        public Dictionary<string, object> PRD_UPDATE_INFORMATICA(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_UPDATE_INFORMATICA(o_Conocimiento);
        }

        public Dictionary<string, object> PRD_INSERT_IDIOMA(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_INSERT_IDIOMA(o_Conocimiento);
        }
        public Dictionary<string, object> PRD_UPDATE_IDIOMA(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_UPDATE_IDIOMA(o_Conocimiento);
        }

        public Dictionary<string, object> PRD_INSERT_ASOCIACION(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_INSERT_ASOCIACION(o_Conocimiento);
        }
        public Dictionary<string, object> PRD_UPDATE_ASOCIACION(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            return new T_GENM_TRABAJADOR_CONOCIMIENTO_DA().PRD_UPDATE_ASOCIACION(o_Conocimiento);
        }
    }
}
