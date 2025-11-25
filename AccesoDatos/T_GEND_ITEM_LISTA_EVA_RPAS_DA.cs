using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_ITEM_LISTA_EVA_RPAS_DA : BaseConexion
    {
        public List<T_GEND_ITEM_LISTA_EVA_RPAS> PRD_SELECT_ITEM_BY_FORMATO(string XID_FORMATO_LISTA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_SELECT_ITEM_BY_FORMATO", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Formato", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_FORMATO_LISTA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Item", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ITEM_LISTA_EVA_RPAS> l_GEND_ITEM_LISTA_EVA_RPA = new List<T_GEND_ITEM_LISTA_EVA_RPAS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ITEM_LISTA_EVA_RPAS o_GEND_ITEM_LISTA_EVA_RPAS = new T_GEND_ITEM_LISTA_EVA_RPAS();
                        o_GEND_ITEM_LISTA_EVA_RPAS.XID_FORMATO_LISTA = CShrapEncryption.EncryptString(dr["ID_FORMATO_LISTA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_ITEM_LISTA_EVA_RPAS.XID_ITEM_LISTA_EVA_RPAS = CShrapEncryption.EncryptString(dr["ID_ITEM_LISTA_EVA_RPAS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_ITEM_LISTA_EVA_RPAS.XID_ITEM_ORIGEN_LISTA_EVA = CShrapEncryption.EncryptString(dr["ID_ITEM_ORIGEN_LISTA_EVA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_ITEM_LISTA_EVA_RPAS.ITEM = DataUtil.NullString(dr["ITEM"]);
                        o_GEND_ITEM_LISTA_EVA_RPAS.NORMA = DataUtil.NullString(dr["NORMA"]);
                        o_GEND_ITEM_LISTA_EVA_RPAS.DETALLE = DataUtil.NullString(dr["DETALLE"]);
                        o_GEND_ITEM_LISTA_EVA_RPAS.FLG_CALIFICACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CALIFICACION"]));

                        l_GEND_ITEM_LISTA_EVA_RPA.Add(o_GEND_ITEM_LISTA_EVA_RPAS);
                    }

                    cn.Close();
                    return l_GEND_ITEM_LISTA_EVA_RPA;
                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_LISTA_VERIFICACION_RPAS(T_GEND_ITEM_LISTA_EVA_RPAS objItem, XElement xEleItem)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_INSERT_LISTA_VERIF_RPAS", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Formato", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(objItem.XID_FORMATO_LISTA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objItem.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objItem.FEC_REG;
                    cmd.Parameters.Add("In_Xml_Item", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleItem.ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters["Out_Flg_Result"].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters["Out_Message"].Value.ToString().Trim());

                    return result;

                }
            }
        }

    }
}
