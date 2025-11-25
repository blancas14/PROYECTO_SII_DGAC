using AccesoDatos.Base;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_NOTIFICACION_SIIDGAC_DA : BaseConexion
    {
        public T_GENM_NOTIFICACION_SIIDGAC prd_det_notificacion(T_GENM_NOTIFICACION_SIIDGAC o_GENM_NOTIFICACION_SIIDGAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_det_notificacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Dependencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_NOTIFICACION_SIIDGAC.XID_DEPENDENCIA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_NOTIFICACION_SIIDGAC.ID_USUARIO_NOTIFICACION;
                    cmd.Parameters.Add("Out_Cur_Notificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_NOTIFICACION_SIIDGAC obj_GENM_NOTIFICACION_SIIDGAC = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_NOTIFICACION_SIIDGAC = new T_GENM_NOTIFICACION_SIIDGAC();
                        obj_GENM_NOTIFICACION_SIIDGAC.ID_NOTIFICACION_SII_DGAC = 0;
                        obj_GENM_NOTIFICACION_SIIDGAC.XID_NOTIFICACION_SII_DGAC = CShrapEncryption.EncryptString(dr["ID_NOTIFICACION_SII_DGAC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_NOTIFICACION_SIIDGAC.XID_DEPENDENCIA = CShrapEncryption.EncryptString(dr["ID_DEPENDENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_NOTIFICACION_SIIDGAC.XID_TIPO_NOTIFICACION = CShrapEncryption.EncryptString(dr["ID_TIPO_NOTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_NOTIFICACION_SIIDGAC.XID_SITUACION_NOTIFICACION = CShrapEncryption.EncryptString(dr["ID_SITUACION_NOTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_NOTIFICACION_SIIDGAC.FLG_RECEPCION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RECEPCION"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_GENM_NOTIFICACION_SIIDGAC;

                }
            }
        }
    }
}
