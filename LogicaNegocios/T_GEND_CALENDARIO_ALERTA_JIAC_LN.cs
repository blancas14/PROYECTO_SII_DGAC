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
    public class T_GEND_CALENDARIO_ALERTA_JIAC_LN
    {
        public Dictionary<string, object> prd_ValidaInsertAlerta(T_GEND_CALENDARIO_ALERTA_JIAC objCalendarioJIAC, XElement xEleInfraccion)
        {
            return new T_GEND_CALENDARIO_ALERTA_JIAC_DA().prd_ValidaInsertAlerta(objCalendarioJIAC, xEleInfraccion);
        }

        public Dictionary<string, object> prd_InsertAlertaJIAc(T_GEND_CALENDARIO_ALERTA_JIAC objCalendarioJIAC, XElement xEleInfraccion)
        {
            return new T_GEND_CALENDARIO_ALERTA_JIAC_DA().prd_InsertAlertaJIAc(objCalendarioJIAC, xEleInfraccion);
        }

        public List<T_GEND_CALENDARIO_ALERTA_JIAC> prd_sel_AlertasJIAc(string XID_ANO, string XID_MES)
        {
            return new T_GEND_CALENDARIO_ALERTA_JIAC_DA().prd_sel_AlertasJIAc(XID_ANO, XID_MES);
        }
        public T_GEND_CALENDARIO_ALERTA_JIAC prd_det_Alerta(T_GEND_CALENDARIO_ALERTA_JIAC o_GEND_CALENDARIO_ALERTA_JIAC)
        {
            return new T_GEND_CALENDARIO_ALERTA_JIAC_DA().prd_det_Alerta(o_GEND_CALENDARIO_ALERTA_JIAC);
        }
        public Dictionary<string, object> prd_UpdateAlertaJIAc(T_GEND_CALENDARIO_ALERTA_JIAC objAlertaJIAC)
        {
            return new T_GEND_CALENDARIO_ALERTA_JIAC_DA().prd_UpdateAlertaJIAc(objAlertaJIAC);
        }

        public Dictionary<string, object> prd_InsertaEventoExtra(T_GEND_CALENDARIO_ALERTA_JIAC objCalendarioAlerta)
        {
            return new T_GEND_CALENDARIO_ALERTA_JIAC_DA().prd_InsertaEventoExtra(objCalendarioAlerta);
        }
        public Dictionary<string, object> prd_UpdateEventoExtra(T_GEND_CALENDARIO_ALERTA_JIAC objCalendarioAlerta)
        {
            return new T_GEND_CALENDARIO_ALERTA_JIAC_DA().prd_UpdateEventoExtra(objCalendarioAlerta);
        }
        public T_GEND_CALENDARIO_ALERTA_JIAC prd_det_AlertaExtra(T_GEND_CALENDARIO_ALERTA_JIAC o_GEND_CALENDARIO_ALERTA_JIAC)
        {
            return new T_GEND_CALENDARIO_ALERTA_JIAC_DA().prd_det_AlertaExtra(o_GEND_CALENDARIO_ALERTA_JIAC);
        }
        public List<T_GEND_CALENDARIO_ALERTA_JIAC> prd_sel_AlertasJIAT(string XID_ANO, string XID_MES)
        {
            return new T_GEND_CALENDARIO_ALERTA_JIAC_DA().prd_sel_AlertasJIAT(XID_ANO, XID_MES);
        }
    }
}
