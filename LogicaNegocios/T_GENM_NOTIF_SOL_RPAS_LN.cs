using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_NOTIF_SOL_RPAS_LN
    {
        public Dictionary<string, object> PRD_INSERTA_NOTIF_RPAS(T_GENM_NOTIF_SOL_RPAS o_GENM_NOTIF_SOL_RPAS)
        {
            return new T_GENM_NOTIF_SOL_RPAS_DA().PRD_INSERTA_NOTIF_RPAS(o_GENM_NOTIF_SOL_RPAS);
        }
        public List<T_GENM_NOTIF_SOL_RPAS> PRD_SELECT_NOTIFICACION_RPAS(string XCONT_SOLICITUD)
        {
            List<T_GENM_NOTIF_SOL_RPAS> L_NOTIFICACION = new T_GENM_NOTIF_SOL_RPAS_DA().PRD_SELECT_NOTIFICACION_RPAS(XCONT_SOLICITUD);

            if (L_NOTIFICACION.Count>0)
            {
                List<T_GENM_NOTIF_SOL_RPAS> L_NOTIFICACION_RESULT = new List<T_GENM_NOTIF_SOL_RPAS>();
                foreach (T_GENM_NOTIF_SOL_RPAS dr in L_NOTIFICACION)
                {
                    T_GENM_NOTIF_SOL_RPAS o_GENM_NOTIF_SOL_RPAS = new T_GENM_NOTIF_SOL_RPAS();
                    o_GENM_NOTIF_SOL_RPAS.XID_NOTIF_SOL_RPAS = dr.XID_NOTIF_SOL_RPAS;
                    o_GENM_NOTIF_SOL_RPAS.XCONT_SOLICITUD = dr.XCONT_SOLICITUD;
                    var Fecha_Notificacion = dr.FEC_NOTIFICA;
                    if (Fecha_Notificacion.Year != DateTime.Now.Year)
                        o_GENM_NOTIF_SOL_RPAS.STR_FEC_NOTIFICA = dr.FEC_NOTIFICA.ToString("dd/MM/yyyy");
                    else
                        o_GENM_NOTIF_SOL_RPAS.STR_FEC_NOTIFICA = dr.FEC_NOTIFICA.ToString("ddMMyyyy").Equals(DateTime.Now.ToString("ddMMyyyy")) ? dr.FEC_NOTIFICA.ToString("hh:mm tt") : dr.FEC_NOTIFICA.ToString("dd MMMM");

                    o_GENM_NOTIF_SOL_RPAS.ASUNTO_NOTIF = dr.ASUNTO_NOTIF;
                    o_GENM_NOTIF_SOL_RPAS.DETALLE_NOTIF = dr.DETALLE_NOTIF;
                    o_GENM_NOTIF_SOL_RPAS.CORREO_PARA = dr.CORREO_PARA;
                    o_GENM_NOTIF_SOL_RPAS.COLOR = dr.COLOR;
                    o_GENM_NOTIF_SOL_RPAS.DESC_ESTADO = dr.DESC_ESTADO;
                    o_GENM_NOTIF_SOL_RPAS.FLG_ADJUNTO_NOTIF = dr.FLG_ADJUNTO_NOTIF;
                    o_GENM_NOTIF_SOL_RPAS.FLG_ADJUNTO_OFICIO = dr.FLG_ADJUNTO_OFICIO;
                    L_NOTIFICACION_RESULT.Add(o_GENM_NOTIF_SOL_RPAS);
                }

                L_NOTIFICACION = L_NOTIFICACION_RESULT;
            }
            return L_NOTIFICACION;
        }
        public T_GENM_NOTIF_SOL_RPAS PRD_MSELECT_NOTIFICACION_RPAS(string XID_NOTIF_SOL_RPAS)
        {
            return new T_GENM_NOTIF_SOL_RPAS_DA().PRD_MSELECT_NOTIFICACION_RPAS(XID_NOTIF_SOL_RPAS);
        }
    }
}
