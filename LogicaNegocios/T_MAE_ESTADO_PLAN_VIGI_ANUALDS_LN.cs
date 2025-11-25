using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN
    {
        public List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> prd_sel_pag_est_plaviganual_ds(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_DA().prd_sel_pag_est_plaviganual_ds(descripcion, NumPag, CantRegxPag);
        }
        public List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> prd_select_est_plaviganual_ds()
        {
            return new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_DA().prd_select_est_plaviganual_ds();
        }
        public T_MAE_ESTADO_PLAN_VIGI_ANUALDS prd_det_est_plaviganual_ds(T_MAE_ESTADO_PLAN_VIGI_ANUALDS o_TMAE_ESTADO_PLAN_VIGI_ANUALDS)
        {
            return new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_DA().prd_det_est_plaviganual_ds(o_TMAE_ESTADO_PLAN_VIGI_ANUALDS);
        }
        public Dictionary<string, object> prd_inserta_est_plaviganual_ds(T_MAE_ESTADO_PLAN_VIGI_ANUALDS o_TMAE_ESTADO_PLAN_VIGI_ANUALDS)
        {
            return new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_DA().prd_inserta_est_plaviganual_ds(o_TMAE_ESTADO_PLAN_VIGI_ANUALDS);
        }
        public Dictionary<string, object> prd_actual_est_plaviganual_ds(T_MAE_ESTADO_PLAN_VIGI_ANUALDS o_TMAE_ESTADO_PLAN_VIGI_ANUALDS)
        {
            return new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_DA().prd_actual_est_plaviganual_ds(o_TMAE_ESTADO_PLAN_VIGI_ANUALDS);
        }
        public List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> prd_get_Estado_Plan_Vig(string Id_Plan_Vigilancia, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_Habilitacion)
        {
            return new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_DA().prd_get_Estado_Plan_Vig(Id_Plan_Vigilancia, Id_Mes, Id_Inspector, Id_Giro, Id_Habilitacion); 
        }

        public List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> prd_get_Estado_Plan_Vig2(string Id_Plan_Vigilancia, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_Habilitacion, string Id_Tipo_Inspeccion)
        {
            return new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_DA().prd_get_Estado_Plan_Vig2(Id_Plan_Vigilancia, Id_Mes, Id_Inspector, Id_Giro, Id_Habilitacion, Id_Tipo_Inspeccion);
        }

        public List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> prd_get_Estado_Planifi_Vig(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion)
        {
            return new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_DA().prd_get_Estado_Planifi_Vig(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Habilitacion);
        }
        public List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> prd_get_Estado_Plan_Vigi(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Tipo_Inspeccion)
        {
            return new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_DA().prd_get_Estado_Plan_Vigi(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Habilitacion, Id_Tipo_Inspeccion);
        }
    }
}
