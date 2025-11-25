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
    public class T_GENM_ASIGNA_SLOT_LN
    {
        public List<T_GENM_ASIGNA_SLOT> prd_pag_asigna_slot(int Id_Temporada_Slot, int Id_Aerolinea, int Id_Aeropuerto, int Id_Tipo_Operacion, string Flight, string Aircraft, int Id_Etiqueta_Slot, string str_fec_ini, string str_fec_fin, string str_fec_ini_LT, string str_fec_fin_LT, bool usarFechaLT, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_ASIGNA_SLOT_DA().prd_pag_asigna_slot(Id_Temporada_Slot, Id_Aerolinea, Id_Aeropuerto, Id_Tipo_Operacion, Flight, Aircraft, Id_Etiqueta_Slot, str_fec_ini, str_fec_fin, str_fec_ini_LT, str_fec_fin_LT, usarFechaLT,NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_slot(T_GENM_ASIGNA_SLOT o_Slot, XElement xFechasHoras, XElement xDatosSlot)
        {
            return new T_GENM_ASIGNA_SLOT_DA().prd_inserta_slot(o_Slot, xFechasHoras, xDatosSlot);
        }
        public List<T_GENM_ASIGNA_SLOT> prd_rpt_asigna_slot(int Id_Temporada_Slot, int Id_Aerolinea, int Id_Aeropuerto, int Id_Tipo_Operacion, string Flight, string Aircraft, int Id_Etiqueta_Slot, string str_fec_ini, string str_fec_fin, string str_fec_ini_LT, string str_fec_fin_LT, bool usarFechaLT)
        {
            return new T_GENM_ASIGNA_SLOT_DA().prd_rpt_asigna_slot(Id_Temporada_Slot, Id_Aerolinea, Id_Aeropuerto, Id_Tipo_Operacion, Flight, Aircraft, Id_Etiqueta_Slot, str_fec_ini, str_fec_fin, str_fec_ini_LT, str_fec_fin_LT, usarFechaLT);
        }
        public T_GENM_ASIGNA_SLOT prd_get_psa_season_asig_slot(int Id_Temporada_Slot)
        {
            return new T_GENM_ASIGNA_SLOT_DA().prd_get_psa_season_asig_slot(Id_Temporada_Slot);
        }
    }
}
