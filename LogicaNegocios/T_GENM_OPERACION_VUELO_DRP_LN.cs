using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_OPERACION_VUELO_DRP_LN
    {
        public Dictionary<string, object> PRD_INSERT_OPERACION_VUELO(T_GENM_OPERACION_VUELO_DRP o_TGENM_OPERACION_VUELO_DRP)
        {
            return new T_GENM_OPERACION_VUELO_DRP_DA().PRD_INSERT_OPERACION_VUELO(o_TGENM_OPERACION_VUELO_DRP);
        }
        public Dictionary<string, object> PRD_INSERT_OPERACION_VUELO_NO_REG(T_GENM_OPERACION_VUELO_DRP o_TGENM_OPERACION_VUELO_DRP)
        {
            return new T_GENM_OPERACION_VUELO_DRP_DA().PRD_INSERT_OPERACION_VUELO_NO_REG(o_TGENM_OPERACION_VUELO_DRP);
        }
        public Dictionary<string, object> PRD_INSERT_OPERACION_VUELO_TURISTICO(T_GENM_OPERACION_VUELO_DRP o_TGENM_OPERACION_VUELO_DRP)
        {
            return new T_GENM_OPERACION_VUELO_DRP_DA().PRD_INSERT_OPERACION_VUELO_TURISTICO(o_TGENM_OPERACION_VUELO_DRP);
        }
        public Dictionary<string, object> PRD_INSERT_OPERACION_VUELO_HELICOPTERO(T_GENM_OPERACION_VUELO_DRP o_TGENM_OPERACION_VUELO_DRP)
        {
            return new T_GENM_OPERACION_VUELO_DRP_DA().PRD_INSERT_OPERACION_VUELO_HELICOPTERO(o_TGENM_OPERACION_VUELO_DRP);
        }
        public T_GENM_OPERACION_VUELO_DRP PRD_MSELECT_HISTORIAL_CARGA()
        {
            return new T_GENM_OPERACION_VUELO_DRP_DA().PRD_MSELECT_HISTORIAL_CARGA();
        }
        public List<T_GENM_OPERACION_VUELO_DRP> PRD_PAGINA_HISTORIAL_CARGA(string XPERSONA_JURIDICA, string XID_TIPO_FORMATO, string XANO, string XMES, int Num_Pag, int CantRegxPag)
        {
            return new T_GENM_OPERACION_VUELO_DRP_DA().PRD_PAGINA_HISTORIAL_CARGA(XPERSONA_JURIDICA, XID_TIPO_FORMATO, XANO,XMES,Num_Pag,CantRegxPag);
        }
        public Dictionary<string, object> PRD_REMOVE_OPERACION_DRP(T_GENM_FILE_OPERA_VUELO_DRP o_TGENM_FILE_OPERA_VUELO_DRP)
        {
            return new T_GENM_OPERACION_VUELO_DRP_DA().PRD_REMOVE_OPERACION_DRP(o_TGENM_FILE_OPERA_VUELO_DRP);
        }
        public Dictionary<string, object> PRD_VALID_CARGA_OPERACION(T_GENM_OPERACION_VUELO_DRP o_TGENM_OPERACION_VUELO_DRP)
        {
            return new T_GENM_OPERACION_VUELO_DRP_DA().PRD_VALID_CARGA_OPERACION(o_TGENM_OPERACION_VUELO_DRP);
        }
    }
}
