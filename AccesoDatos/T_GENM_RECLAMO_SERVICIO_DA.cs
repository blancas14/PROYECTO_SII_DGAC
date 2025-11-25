using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_RECLAMO_SERVICIO_DA : BaseConexion
    {
        public List<T_GENM_RECLAMO_SERVICIO> PRD_PAG_MENSAJES_SERVICIOS(int PAGE, int PAGESIZE, T_GENM_RECLAMO_SERVICIO o_GENM_RECLAMO_SERVICIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PANEL_SERVICIO.PRD_PAG_MENSAJES_SERVICIOS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Registro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_RECLAMO_SERVICIO.XID_TIPO_REGISTRO_SERVICIO).Trim().Length == 0 ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_RECLAMO_SERVICIO.XID_TIPO_REGISTRO_SERVICIO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Servicio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_RECLAMO_SERVICIO.XID_PANEL_SERVICIO).Trim().Length == 0 ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_RECLAMO_SERVICIO.XID_PANEL_SERVICIO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Str_Notificador", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_RECLAMO_SERVICIO.NOMBRE_NOTIFICADOR).Trim().Length == 0 ? "" : o_GENM_RECLAMO_SERVICIO.NOMBRE_NOTIFICADOR.Trim();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = PAGE;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = PAGESIZE;
                    cmd.Parameters.Add("Out_Cur_Notificaciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RECLAMO_SERVICIO> l_GENM_RECLAMO_SERVICIO = new List<T_GENM_RECLAMO_SERVICIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RECLAMO_SERVICIO o_GEND_CONCEPTO_PAGO_ONLINE = new T_GENM_RECLAMO_SERVICIO();
                        o_GEND_CONCEPTO_PAGO_ONLINE.XID_RECLAMO_SERVICIO = CShrapEncryption.EncryptString(dr["ID_RECLAMO_SERVICIO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_CONCEPTO_PAGO_ONLINE.XID_TIPO_REGISTRO_SERVICIO = CShrapEncryption.EncryptString(dr["ID_TIPO_REGISTRO_SERVICIO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_CONCEPTO_PAGO_ONLINE.DESC_TIPO_REGISTRO = dr["DESC_TIPO_REGISTRO"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.XID_PANEL_SERVICIO = CShrapEncryption.EncryptString(dr["ID_PANNEL_SERVICIO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_CONCEPTO_PAGO_ONLINE.TITULO_ESPANOL = dr["TITULO_ESPANOL"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.NOMBRE_NOTIFICADOR = dr["NOMBRE_NOTIFICADOR"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.FEC_RECLAMO = Convert.ToDateTime(dr["FEC_RECLAMO"].ToString());
                        o_GEND_CONCEPTO_PAGO_ONLINE.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());
                        l_GENM_RECLAMO_SERVICIO.Add(o_GEND_CONCEPTO_PAGO_ONLINE);
                    }

                    cn.Close();
                    return l_GENM_RECLAMO_SERVICIO;
                }
            }
        }
    }
}
