using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GEND_ACTIVIDAD_CARGO_LN
    {
        public List<T_GEND_ACTIVIDAD_CARGO> prd_Search_Actividad_Cargo(T_GEND_ACTIVIDAD_CARGO p_Gend_Actividad_Cargo)
        {
            return new T_GEND_ACTIVIDAD_CARGO_DA().prd_Search_Actividad_Cargo(p_Gend_Actividad_Cargo);
        }

        public Dictionary<string, object> prd_Insert_Actividad_Cargo(T_GEND_ACTIVIDAD_CARGO o_Gend_Actividad_Cargo)
        {
            return new T_GEND_ACTIVIDAD_CARGO_DA().prd_Insert_Actividad_Cargo(o_Gend_Actividad_Cargo);
        }

        public Dictionary<string, object> prd_Update_Actividad_Cargo(T_GEND_ACTIVIDAD_CARGO o_Gend_Actividad_Cargo)
        {
            return new T_GEND_ACTIVIDAD_CARGO_DA().prd_Update_Actividad_Cargo(o_Gend_Actividad_Cargo);
        }

        public List<T_GEND_ACTIVIDAD_CARGO> prd_Select_Actividad_Cargo(string XID_CARGO_DGAC)
        {
            return new T_GEND_ACTIVIDAD_CARGO_DA().prd_Select_Actividad_Cargo(XID_CARGO_DGAC);
        }

        public Dictionary<string, object> prd_Order_Actividad_Cargo(List<T_GEND_ACTIVIDAD_CARGO> l_Gend_Actividad_Cargo)
        {
            return new T_GEND_ACTIVIDAD_CARGO_DA().prd_Order_Actividad_Cargo(l_Gend_Actividad_Cargo);
        }
    }
}
