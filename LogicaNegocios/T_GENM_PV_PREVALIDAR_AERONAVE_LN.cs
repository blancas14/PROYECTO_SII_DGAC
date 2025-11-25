using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GENM_PV_PREVALIDAR_AERONAVE_LN
    {
        public List<T_GENM_PV_PREVALIDAR_AERONAVE> Prd_Sel_Pag_Prevalidacion_Aeronave_Pv(string descripcion, string xidPersonaJuridica, string xidUsuario, bool flgPerfilPrevalidacionAdmin, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_PV_PREVALIDAR_AERONAVE_DA().Prd_Sel_Pag_Prevalidacion_Aeronave_Pv(descripcion, xidPersonaJuridica, xidUsuario, flgPerfilPrevalidacionAdmin, NumPag, CantRegxPag);
        }
        public T_GENM_PV_PREVALIDAR_AERONAVE Prd_Det_Prevalidacion_Aeronave_Pv(T_GENM_PV_PREVALIDAR_AERONAVE o_GENM_PV_PREVALIDAR_AERONAVE)
        {
            return new T_GENM_PV_PREVALIDAR_AERONAVE_DA().Prd_Det_Prevalidacion_Aeronave_Pv(o_GENM_PV_PREVALIDAR_AERONAVE);
        }
        public Dictionary<string, object> Prd_Inserta_Prevalidacion_Aeronave_Pv(T_GENM_PV_PREVALIDAR_AERONAVE o_GENM_PV_PREVALIDAR_AERONAVE)
        {
            return new T_GENM_PV_PREVALIDAR_AERONAVE_DA().Prd_Inserta_Prevalidacion_Aeronave_Pv(o_GENM_PV_PREVALIDAR_AERONAVE);
        }
        public Dictionary<string, object> Prd_Update_Prevalidacion_Aeronave_Pv(T_GENM_PV_PREVALIDAR_AERONAVE o_GENM_PV_PREVALIDAR_AERONAVE)
        {
            return new T_GENM_PV_PREVALIDAR_AERONAVE_DA().Prd_Update_Prevalidacion_Aeronave_Pv(o_GENM_PV_PREVALIDAR_AERONAVE);
        }
        public T_GENM_PV_PREVALIDAR_AERONAVE Prd_Obtener_Info_Aeronave(string Matricula, string Usuario_SIIDGAC, string Fecha_Permiso_Inicio, string Fecha_Permiso_Fin)
        {
            return new T_GENM_PV_PREVALIDAR_AERONAVE_DA().Prd_Obtener_Info_Aeronave(Matricula, Usuario_SIIDGAC, Fecha_Permiso_Inicio, Fecha_Permiso_Fin);
        }
        public List<T_GENM_PV_PREVALIDAR_AERONAVE> Prd_Obtener_Info_Lista_Aeronave(string idModeloTipoAeronavePa, string Usuario_SIIDGAC, string Fecha_Permiso_Inicio, string Fecha_Permiso_Fin)
        {
            return new T_GENM_PV_PREVALIDAR_AERONAVE_DA().Prd_Obtener_Info_Lista_Aeronave(idModeloTipoAeronavePa, Usuario_SIIDGAC, Fecha_Permiso_Inicio, Fecha_Permiso_Fin);
        }
        public List<T_GENM_PV_PREVALIDAR_AERONAVE> Prd_Trazabilidad_Aeronave_Pv(BEPrevalidacionPV o_BEPrevalidacionPV, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_PV_PREVALIDAR_AERONAVE_DA().Prd_Trazabilidad_Aeronave_Pv(o_BEPrevalidacionPV, NumPag, CantRegxPag);
        }
        public T_GEND_PV_AERONAVE Prd_Obtener_Info_Aeronave(string Matricula)
        {
            return new T_GENM_PV_PREVALIDAR_AERONAVE_DA().Prd_Obtener_Info_Aeronave(Matricula);
        }
    }
}
