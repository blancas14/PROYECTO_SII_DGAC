using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GENM_PV_PREVALIDAR_TIT_HAB_LN
    {
        public BEPrevalidacionPV Prd_Obtener_Perfil_Usuario(BEPrevalidacionPV o_BEPrevalidacionPV)
        {
            return new T_GENM_PV_PREVALIDAR_TIT_HAB_DA().Prd_Obtener_Perfil_Usuario(o_BEPrevalidacionPV);
        }
        public List<T_GENM_PV_PREVALIDAR_TIT_HAB> Prd_Select_Prevalidacion_Titulo_Habilitante_Pv(BEPrevalidacionPV o_BEPrevalidacionPV)
        {
            return new T_GENM_PV_PREVALIDAR_TIT_HAB_DA().Prd_Select_Prevalidacion_Titulo_Habilitante_Pv(o_BEPrevalidacionPV);
        }
        public List<T_GENM_PV_PREVALIDAR_TIT_HAB> Prd_Sel_Pag_Prevalidacion_Titulo_Habilitante_Pv(string descripcion, string xidPersonaJuridica, string xidUsuario, bool flgPerfilPrevalidacionAdmin, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_PV_PREVALIDAR_TIT_HAB_DA().Prd_Sel_Pag_Prevalidacion_Titulo_Habilitante_Pv(descripcion, xidPersonaJuridica, xidUsuario, flgPerfilPrevalidacionAdmin, NumPag, CantRegxPag);
        }
        public T_GENM_PV_PREVALIDAR_TIT_HAB Prd_Det_Prevalidacion_Titulo_Habilitante_Pv(T_GENM_PV_PREVALIDAR_TIT_HAB o_GENM_PV_PREVALIDAR_TIT_HAB)
        {
            return new T_GENM_PV_PREVALIDAR_TIT_HAB_DA().Prd_Det_Prevalidacion_Titulo_Habilitante_Pv(o_GENM_PV_PREVALIDAR_TIT_HAB);
        }
        public Dictionary<string, object> Prd_Insert_Prevalidacion_Titulo_Habilitante_Pv(T_GENM_PV_PREVALIDAR_TIT_HAB o_GENM_PV_PREVALIDAR_TIT_HAB)
        {
            return new T_GENM_PV_PREVALIDAR_TIT_HAB_DA().Prd_Insert_Prevalidacion_Titulo_Habilitante_Pv(o_GENM_PV_PREVALIDAR_TIT_HAB);
        }
        public Dictionary<string, object> Prd_Update_Prevalidacion_Titulo_Habilitante_Pv(T_GENM_PV_PREVALIDAR_TIT_HAB o_GENM_PV_PREVALIDAR_TIT_HAB)
        {
            return new T_GENM_PV_PREVALIDAR_TIT_HAB_DA().Prd_Update_Prevalidacion_Titulo_Habilitante_Pv(o_GENM_PV_PREVALIDAR_TIT_HAB);
        }
        public List<T_GENM_PV_PREVALIDAR_TIT_HAB> Prd_Trazabilidad_Titulo_Habilitante_Pv(BEPrevalidacionPV o_BEPrevalidacionPV, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_PV_PREVALIDAR_TIT_HAB_DA().Prd_Trazabilidad_Titulo_Habilitante_Pv(o_BEPrevalidacionPV, NumPag, CantRegxPag);
        }
    }
}
