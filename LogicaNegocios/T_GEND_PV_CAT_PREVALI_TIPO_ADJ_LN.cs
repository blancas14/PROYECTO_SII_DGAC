using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GEND_PV_CAT_PREVALI_TIPO_ADJ_LN
    {
        public List<T_GEND_PV_CAT_PREVALI_TIPO_ADJ> Prd_Select_Categoria_Prevalidacion_Tipo_Adjunto(int categoriaPrevalidacion)
        {
            return new T_GEND_PV_CAT_PREVALI_TIPO_ADJ_DA().Prd_Select_Categoria_Prevalidacion_Tipo_Adjunto(categoriaPrevalidacion);
        }
        //public List<T_GENM_PREVALIDAR_AERONAVE_PV> Prd_Sel_Pag_Prevalidacion_Aeronave_Pv(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        //{
        //    return new T_GENM_PREVALIDAR_AERONAVE_PV_DA().Prd_Sel_Pag_Prevalidacion_Aeronave_Pv(descripcion, NumPag, CantRegxPag);
        //}
        /*public T_GENM_PREVALIDAR_AERONAVE_PV Prd_Det_Verificacion_Aeronave_Pv(T_GENM_PREVALIDAR_AERONAVE_PV o_GENM_VERIFICA_AERONAVE_PV)
        {
            return new T_GENM_PREVALIDAR_AERONAVE_PV_DA().Prd_Det_Verificacion_Aeronave_Pv(o_GENM_VERIFICA_AERONAVE_PV);
        }*/
        //public Dictionary<string, object> Prd_Inserta_Verificacion_Aeronave_Pv(T_GENM_PREVALIDAR_AERONAVE_PV o_GENM_VERIFICA_AERONAVE_PV)
        //{
        //    return new T_GENM_PREVALIDAR_AERONAVE_PV_DA().Prd_Inserta_Verificacion_Aeronave_Pv(o_GENM_VERIFICA_AERONAVE_PV);
        //}
        /*public Dictionary<string, object> Prd_Actualiza_Verificacion_Aeronave_Pv(T_GENM_PREVALIDAR_AERONAVE_PV o_GENM_VERIFICA_AERONAVE_PV)
        {
            return new T_GENM_PREVALIDAR_AERONAVE_PV_DA().Prd_Actualiza_Verificacion_Aeronave_Pv(o_GENM_VERIFICA_AERONAVE_PV);
        }*/
    }
}
