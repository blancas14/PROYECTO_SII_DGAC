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
    public class T_GEND_ACCION_CONTROL_DGAC_DA : BaseConexion
    {
        public List<T_GEND_ACCION_CONTROL_DGAC> prd_sel_pag_DetAccionControl(string xid_accion_control, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_NFRACCIONES.prd_sel_pag_DetAccionControl", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_AccionControl", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xid_accion_control.Trim(),VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_AccionControl", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ACCION_CONTROL_DGAC> l_GEND_ACCION_CONTROL_DGAC = new List<T_GEND_ACCION_CONTROL_DGAC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACCION_CONTROL_DGAC o_T_GEND_ACCION_CONTROL_DGAC = new T_GEND_ACCION_CONTROL_DGAC();
                        o_T_GEND_ACCION_CONTROL_DGAC.XID_ACCION_CONTROL = CShrapEncryption.EncryptString(dr["ID_DACCION_CONTROL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_ACCION_CONTROL_DGAC.XID_DACCION_CONTROL = CShrapEncryption.EncryptString(dr["ID_ACCION_CONTROL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_ACCION_CONTROL_DGAC.TITULO = dr["TITULO"].ToString().Trim();
                        o_T_GEND_ACCION_CONTROL_DGAC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GEND_ACCION_CONTROL_DGAC.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        o_T_GEND_ACCION_CONTROL_DGAC.COLOR = dr["COLOR"].ToString().Trim();
                        o_T_GEND_ACCION_CONTROL_DGAC.FLG_CALENDARIO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CALENDARIO"].ToString().Trim()));
                        o_T_GEND_ACCION_CONTROL_DGAC.FLG_CORREO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CORREO"].ToString().Trim()));
                        o_T_GEND_ACCION_CONTROL_DGAC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_GEND_ACCION_CONTROL_DGAC.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GEND_ACCION_CONTROL_DGAC.Add(o_T_GEND_ACCION_CONTROL_DGAC);
                    }

                    cn.Close();
                    return l_GEND_ACCION_CONTROL_DGAC;
                }
            }
        }

        public T_GEND_ACCION_CONTROL_DGAC prd_det_DetAccionControl(T_GEND_ACCION_CONTROL_DGAC o_GEND_ACCION_CONTROL_DGAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_NFRACCIONES.prd_det_DetAccionControl", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_DAccionControl", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_ACCION_CONTROL_DGAC.XID_DACCION_CONTROL.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_AccionControl", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_ACCION_CONTROL_DGAC.XID_ACCION_CONTROL.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_DAccionControl", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_ACCION_CONTROL_DGAC obj_TGEND_ACCION_CONTROL_DGAC = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGEND_ACCION_CONTROL_DGAC = new T_GEND_ACCION_CONTROL_DGAC();
                        obj_TGEND_ACCION_CONTROL_DGAC.ID_DACCION_CONTROL = 0;
                        obj_TGEND_ACCION_CONTROL_DGAC.XID_DACCION_CONTROL = CShrapEncryption.EncryptString(dr["ID_DACCION_CONTROL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_ACCION_CONTROL_DGAC.XID_ACCION_CONTROL = CShrapEncryption.EncryptString(dr["ID_ACCION_CONTROL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_ACCION_CONTROL_DGAC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TGEND_ACCION_CONTROL_DGAC.CANT_DIAS = dr["CANT_DIAS"].ToString().Trim();
                        obj_TGEND_ACCION_CONTROL_DGAC.FLG_TIPO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_TIPO"].ToString().Trim()));
                        obj_TGEND_ACCION_CONTROL_DGAC.COLOR = dr["COLOR"].ToString().Trim();
                        obj_TGEND_ACCION_CONTROL_DGAC.FLG_CALENDARIO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CALENDARIO"].ToString().Trim()));
                        obj_TGEND_ACCION_CONTROL_DGAC.FLG_CORREO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CORREO"].ToString().Trim()));
                        obj_TGEND_ACCION_CONTROL_DGAC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TGEND_ACCION_CONTROL_DGAC;

                }
            }
        }

    }
}
