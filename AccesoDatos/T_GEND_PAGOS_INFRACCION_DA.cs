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
    public class T_GEND_PAGOS_INFRACCION_DA : BaseConexion
    {
        public List<T_GEND_PAGOS_INFRACCION> prd_sel_pag_pagos_coactivo(string xid_detalle_infrac, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_sel_pag_pago_coactivo", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xid_detalle_infrac.Trim(),VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Pago_Coactivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_PAGOS_INFRACCION> l_GEND_PAGOS_INFRACCION = new List<T_GEND_PAGOS_INFRACCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PAGOS_INFRACCION o_T_GEND_PAGOS_INFRACCION = new T_GEND_PAGOS_INFRACCION();
                        o_T_GEND_PAGOS_INFRACCION.XID_DETALLE_INFRACCION = CShrapEncryption.EncryptString(dr["ID_DETALLE_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_PAGOS_INFRACCION.XID_PAGO_INFRACCION = CShrapEncryption.EncryptString(dr["ID_PAGO_INFRACCION"].ToString().Trim(),VariablesWeb.AuthKey);
                        o_T_GEND_PAGOS_INFRACCION.DESC_DOCPAGO = dr["DESC_DOC"].ToString().Trim();
                        o_T_GEND_PAGOS_INFRACCION.STR_MONTO = dr["MONTO"].ToString().Trim();
                        o_T_GEND_PAGOS_INFRACCION.NRO_RECIBO = dr["NRO_RECIBO"].ToString().Trim();
                        o_T_GEND_PAGOS_INFRACCION.FEC_PAGO = Convert.ToDateTime(dr["FEC_PAGO"].ToString().Trim()).Date;
                        o_T_GEND_PAGOS_INFRACCION.STRFEC_PAGO = dr["FEC_PAGO"].ToString().Trim();
                        
                        o_T_GEND_PAGOS_INFRACCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_GEND_PAGOS_INFRACCION.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GEND_PAGOS_INFRACCION.Add(o_T_GEND_PAGOS_INFRACCION);
                    }

                    cn.Close();
                    return l_GEND_PAGOS_INFRACCION;
                }
            }
        }

        public T_GEND_PAGOS_INFRACCION prd_det_pagos_coactivo(T_GEND_PAGOS_INFRACCION o_TGEND_PAGOS_INFRACCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_det_pago_coactivo", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_PAGOS_INFRACCION.XID_DETALLE_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Detalle_Pago", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_PAGOS_INFRACCION.XID_PAGO_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Pago_Coactivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                   

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_PAGOS_INFRACCION  o_GEND_PAGOS_INFRACCION = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GEND_PAGOS_INFRACCION = new T_GEND_PAGOS_INFRACCION();
                        o_GEND_PAGOS_INFRACCION.XID_DETALLE_INFRACCION = CShrapEncryption.EncryptString(dr["ID_DETALLE_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PAGOS_INFRACCION.XID_PAGO_INFRACCION = CShrapEncryption.EncryptString(dr["ID_PAGO_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PAGOS_INFRACCION.XID_TIPO_DOC = CShrapEncryption.EncryptString(dr["ID_TIPO_DOC"].ToString().Trim(),VariablesWeb.AuthKey);
                        o_GEND_PAGOS_INFRACCION.NUM_DOC = dr["NUM_DOC"].ToString().Trim();
                        o_GEND_PAGOS_INFRACCION.XID_ANO = CShrapEncryption.EncryptString( dr["ID_ANO"].ToString().Trim(),VariablesWeb.AuthKey);
                        o_GEND_PAGOS_INFRACCION.MONTO = Convert.ToDecimal(dr["MONTO"].ToString().Trim());
                        o_GEND_PAGOS_INFRACCION.NRO_RECIBO = dr["NRO_RECIBO"].ToString().Trim();
                        o_GEND_PAGOS_INFRACCION.FEC_PAGO = Convert.ToDateTime(dr["FEC_PAGO"].ToString().Trim()).Date;
                        o_GEND_PAGOS_INFRACCION.STRFEC_PAGO = dr["FEC_PAGO"].ToString().Trim();

                    }

                    cn.Close();
                    return o_GEND_PAGOS_INFRACCION;
                }
            }
        }


        public Dictionary<string, object> prd_elimina_pago(T_GEND_PAGOS_INFRACCION objDetalePago)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_remove_pago_coactivo", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(objDetalePago.XID_DETALLE_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Detalle_Pago", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(objDetalePago.XID_PAGO_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDetalePago.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDetalePago.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[5].Value.ToString().Trim());

                    return result;
                }
            }
        }

    }
}
