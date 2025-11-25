using AccesoDatos.Base;
using Entidades;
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
    public class T_GEND_ITEM_GIRO_AREA_DA :BaseConexion
    {
        public List<T_GEND_ITEM_GIRO_AREA> prd_lista_ItemGiroArea(string xid_GiroAreaEval)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_lista_ItemGiroArea", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_GiroAreaEvaluacion", OracleDbType.Int32).Value = CShrapEncryption.DecryptString(xid_GiroAreaEval.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_ItemGiroArea", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ITEM_GIRO_AREA> l_T_GEND_ITEM_GIRO_AREA = new List<T_GEND_ITEM_GIRO_AREA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    DataTableReader reader = ds.Tables[0].CreateDataReader();

                    while (reader.Read())
                    {
                        T_GEND_ITEM_GIRO_AREA o_TMAE_UNIDAD_ORGANICA = new T_GEND_ITEM_GIRO_AREA(reader);
                        o_TMAE_UNIDAD_ORGANICA.XID_ITEM_GIRO_AREA = CShrapEncryption.EncryptString(o_TMAE_UNIDAD_ORGANICA.ID_ITEM_GIRO_AREA.ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_UNIDAD_ORGANICA.XID_ITEM_ORIGEN = CShrapEncryption.EncryptString(o_TMAE_UNIDAD_ORGANICA.ID_ITEM_ORIGEN.ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_GEND_ITEM_GIRO_AREA.Add(o_TMAE_UNIDAD_ORGANICA);
                    }

                    cn.Close();
                    return l_T_GEND_ITEM_GIRO_AREA;
                }
            }
        }

        public bool prd_ActualizarMovimiento_menu(string IN_ID_MENU_ORIGEN, string IN_ID_MENU_DESTINO,
            string IN_MODO, int IN_ID_USUARIO, DateTime IN_FECHA, string IN_COD_USUARIO = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_UpdateMove_ItemGiroArea", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("IN_ID_MENU_ORIGEN", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(IN_ID_MENU_ORIGEN, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("IN_ID_MENU_DESTINO", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(IN_ID_MENU_DESTINO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("IN_MODO", OracleDbType.Varchar2, ParameterDirection.Input).Value = IN_MODO;
                    cmd.Parameters.Add("IN_ID_USUARIO", OracleDbType.Int32, ParameterDirection.Input).Value = IN_ID_USUARIO;
                    cmd.Parameters.Add("IN_FECHA", OracleDbType.Date, ParameterDirection.Input).Value = IN_FECHA;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();
                    return true;
                }
            }
        }


        public T_GEND_ITEM_GIRO_AREA prd_det_Item(T_GEND_ITEM_GIRO_AREA o_GEND_ITEM_GIRO_AREA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_det_Item", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Item", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_ITEM_GIRO_AREA.XID_ITEM_GIRO_AREA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Item", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    DataTableReader reader = ds.Tables[0].CreateDataReader();

                    T_GEND_ITEM_GIRO_AREA obj_TGEND_ITEM_GIRO_AREA = new T_GEND_ITEM_GIRO_AREA();

                    while (reader.Read())
                    {
                        obj_TGEND_ITEM_GIRO_AREA = new T_GEND_ITEM_GIRO_AREA(reader);
                        obj_TGEND_ITEM_GIRO_AREA.XID_ITEM_GIRO_AREA = CShrapEncryption.EncryptString(obj_TGEND_ITEM_GIRO_AREA.ID_ITEM_GIRO_AREA.ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_ITEM_GIRO_AREA.XID_ITEM_ORIGEN = CShrapEncryption.EncryptString(obj_TGEND_ITEM_GIRO_AREA.ID_ITEM_ORIGEN.ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_ITEM_GIRO_AREA.ID_ITEM_GIRO_AREA = 0;
                        obj_TGEND_ITEM_GIRO_AREA.ID_ITEM_ORIGEN = 0;
                    }

                    cn.Close();
                    return obj_TGEND_ITEM_GIRO_AREA;

                }
            }
        }


        public Dictionary<string, object> prd_inserta_Item(T_GEND_ITEM_GIRO_AREA objItem)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_inserta_ItemGiroArea", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_GiroArea", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objItem.XID_GIRO_AREA_EVALUACION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = objItem.DESCRIPCION.ToUpper();
                    //cmd.Parameters.Add("In_flg_acordeon", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ORGANICA.FLG_ACORDEON == true ? "#" : "";
                    cmd.Parameters.Add("In_Orden", OracleDbType.Varchar2, ParameterDirection.Input).Value = objItem.ORDEN.ToString();
                    cmd.Parameters.Add("In_Id_Unidad_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = objItem.ID_ITEM_ORIGEN;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objItem.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objItem.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objItem.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objItem.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objItem.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[9].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[10].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_item(T_GEND_ITEM_GIRO_AREA objItem)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_actualiza_ItemGiroArea", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_ItemGiroArea", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(objItem.XID_ITEM_GIRO_AREA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_GiroArea", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(objItem.XID_GIRO_AREA_EVALUACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = objItem.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objItem.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objItem.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objItem.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objItem.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objItem.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GEND_ITEM_GIRO_AREA> prd_DSelectListaVerificacion(string xid_GiroAreaEval)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_DSelectListaVerificacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_GiroAreaEvaluacion", OracleDbType.Int32).Value = CShrapEncryption.DecryptString(xid_GiroAreaEval.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_ItemGiroArea", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ITEM_GIRO_AREA> l_T_GEND_ITEM_GIRO_AREA = new List<T_GEND_ITEM_GIRO_AREA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    DataTableReader reader = ds.Tables[0].CreateDataReader();

                    while (reader.Read())
                    {
                        T_GEND_ITEM_GIRO_AREA o_TMAE_UNIDAD_ORGANICA = new T_GEND_ITEM_GIRO_AREA(reader);
                        o_TMAE_UNIDAD_ORGANICA.XID_ITEM_GIRO_AREA = CShrapEncryption.EncryptString(o_TMAE_UNIDAD_ORGANICA.ID_ITEM_GIRO_AREA.ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_UNIDAD_ORGANICA.XID_ITEM_ORIGEN = CShrapEncryption.EncryptString(o_TMAE_UNIDAD_ORGANICA.ID_ITEM_ORIGEN.ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_GEND_ITEM_GIRO_AREA.Add(o_TMAE_UNIDAD_ORGANICA);
                    }

                    cn.Close();
                    return l_T_GEND_ITEM_GIRO_AREA;
                }
            }
        }

        public T_GEND_ITEM_GIRO_AREA prd_msSelectItemevaluacion(string xid_item)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_msSelectItemevaluacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_ItemEvaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xid_item.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Item", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_ITEM_GIRO_AREA obj_TGEND_ITEM_GIRO_AREA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGEND_ITEM_GIRO_AREA = new T_GEND_ITEM_GIRO_AREA();
                        obj_TGEND_ITEM_GIRO_AREA.XID_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_AREA_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_ITEM_GIRO_AREA.DESC_AREA_EVALUACION = dr["DESC_AREA"].ToString();
                        obj_TGEND_ITEM_GIRO_AREA.XID_ITEM_GIRO_AREA = CShrapEncryption.EncryptString(dr["ID_ITEM_GIRO_AREA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_ITEM_GIRO_AREA.DESC_ITEM = dr["DESC_ITEM"].ToString();
                    }

                    cn.Close();
                    return obj_TGEND_ITEM_GIRO_AREA;

                }
            }
        }


    }
}
