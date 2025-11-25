using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_CIUDAD_LN
    {
        public List<T_GENM_CIUDAD> prd_sel_pag_ciudad(string txtDescripcion, string txtPais, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_CIUDAD_DA().prd_sel_pag_ciudad(txtDescripcion, txtPais, NumPag, CantRegxPag);
        }
        public T_GENM_CIUDAD prd_select_ciudad(T_GENM_CIUDAD o_T_Genm_Ciudad)
        {
            return new T_GENM_CIUDAD_DA().prd_select_ciudad(o_T_Genm_Ciudad);
        }
        public Dictionary<string, object> prd_inserta_ciudad(T_GENM_CIUDAD o_T_Genm_Ciudad)
        {
            return new T_GENM_CIUDAD_DA().prd_inserta_ciudad(o_T_Genm_Ciudad);
        }
        public Dictionary<string, object> prd_actualiza_ciudad(T_GENM_CIUDAD o_T_Genm_Ciudad)
        {
            return new T_GENM_CIUDAD_DA().prd_actualiza_ciudad(o_T_Genm_Ciudad);
        }
        public List<T_GENM_CIUDAD> prd_select_cb_ciudad(string id_pais)
        {
            return new T_GENM_CIUDAD_DA().prd_select_cb_ciudad(id_pais);
        }
        public List<T_GENM_CIUDAD> prd_select_pais_ciudad_ds()
        {
            return new T_GENM_CIUDAD_DA().prd_select_pais_ciudad_ds();
        }
        public List<T_GENM_CIUDAD> prd_select_pais_ciudad_ds_insp( string XMES, int DESCRIPCION_ANO, string XID_INSPECTOR )
        {
            return new T_GENM_CIUDAD_DA().prd_select_pais_ciudad_ds_insp(XMES, DESCRIPCION_ANO, XID_INSPECTOR );
        }
        public List<T_GENM_CIUDAD> prd_select_pais_ciudad_Cumplimiento(int In_Id_Plan_Vigilancia)
        {
            return new T_GENM_CIUDAD_DA().prd_select_pais_ciudad_Cumplimiento(In_Id_Plan_Vigilancia);
        }
        public List<T_GENM_CIUDAD> prd_select_pais_ciudad_Cumplimiento_Inspector(int In_Id_Plan_Vigilancia, int In_Id_Inspector)
        {
            return new T_GENM_CIUDAD_DA().prd_select_pais_ciudad_Cumplimiento_Inspector(In_Id_Plan_Vigilancia, In_Id_Inspector);
        }
        public List<T_GENM_CIUDAD> prd_select_pais_ciudad_X_insp(string XID_INSPECTOR, string XANO)
        {
            return new T_GENM_CIUDAD_DA().prd_select_pais_ciudad_X_insp(XID_INSPECTOR, XANO);
        }
        public List<T_GENM_CIUDAD> prd_get_pais_ciudad_ds(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes)
        {
            return new T_GENM_CIUDAD_DA().prd_get_pais_ciudad_ds( Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes);
        }
        public List<T_GENM_CIUDAD> prd_get_ciudad_discrep(string Id_Plan_Vigilancia)
        {
            return new T_GENM_CIUDAD_DA().prd_get_ciudad_discrep(Id_Plan_Vigilancia);
        }
        public List<T_GENM_CIUDAD> prd_get_ciudad_aprobado(string Id_Plan_Vigilancia, string Id_Mes, int Id_Estado_Aprobado, int Id_Estado_Programado)
        {
            return new T_GENM_CIUDAD_DA().prd_get_ciudad_aprobado(Id_Plan_Vigilancia, Id_Mes, Id_Estado_Aprobado, Id_Estado_Programado);
        }

    }
}
