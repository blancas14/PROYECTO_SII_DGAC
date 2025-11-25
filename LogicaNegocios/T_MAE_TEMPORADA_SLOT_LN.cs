using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_MAE_TEMPORADA_SLOT_LN
    {
        public List<T_MAE_TEMPORADA_SLOT> prd_select_temporada_slot()
        {
            return new T_MAE_TEMPORADA_SLOT_DA().prd_select_temporada_slot();
        }
        public T_MAE_TEMPORADA_SLOT prd_get_temporada_slot(int In_Temporada_Slot)
        {
            return new T_MAE_TEMPORADA_SLOT_DA().prd_get_temporada_slot(In_Temporada_Slot);
        }
        public Dictionary<string, object> prd_insertar_temporada_slot(T_MAE_TEMPORADA_SLOT o_Temporada)
        {
            return new T_MAE_TEMPORADA_SLOT_DA().prd_insertar_temporada_slot(o_Temporada);
        }
        public Dictionary<string, object> prd_update_temporada_slot(T_MAE_TEMPORADA_SLOT o_Temporada)
        {
            return new T_MAE_TEMPORADA_SLOT_DA().prd_update_temporada_slot(o_Temporada);
        }
        public List<T_MAE_TEMPORADA_SLOT> prd_pag_temporada_slot(string Id_Abreviatura, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TEMPORADA_SLOT_DA().prd_pag_temporada_slot(Id_Abreviatura, NumPag, CantRegxPag);
        }
        public T_MAE_TEMPORADA_SLOT prd_select_temporada_slot(int In_Temporada_Slot)
        {
            return new T_MAE_TEMPORADA_SLOT_DA().prd_select_temporada_slot(In_Temporada_Slot);
        }
        public List<T_MAE_TEMPORADA_SLOT> prd_get_temporada_psa_discus(int Id_Empresa)
        {
            return new T_MAE_TEMPORADA_SLOT_DA().prd_get_temporada_psa_discus(Id_Empresa);
        }
        public List<T_MAE_TEMPORADA_SLOT> prd_get_temporada_asig_slot()
        {
            return new T_MAE_TEMPORADA_SLOT_DA().prd_get_temporada_asig_slot();
        }
    }
}
