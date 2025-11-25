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
    public class T_MAE_PV_TIPO_AMBITO_DA : BaseConexion
    {
        public List<T_MAE_PV_TIPO_AMBITO> Prd_Lista_Tipo_Ambito (string DESCRIPCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_WEB_SERVICE.PRD_LISTA_AMBITO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("IN_DESCRIPCION", OracleDbType.Varchar2,ParameterDirection.Input).Value= DataUtil.NullString(DESCRIPCION);
                    cmd.Parameters.Add("OUT_CUR_AMBITO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    cn.Close();

                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_PV_TIPO_AMBITO> l__MAE_TIPO_AMBITO_AUT = new List<T_MAE_PV_TIPO_AMBITO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_PV_TIPO_AMBITO o_MAE_TIPO_AMBITO_AUT = new T_MAE_PV_TIPO_AMBITO();
                        o_MAE_TIPO_AMBITO_AUT.XID_PV_TIPO_AMBITO = CShrapEncryption.EncryptString(dr["ID_PV_TIPO_AMBITO"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_AMBITO_AUT.DESCRIPCION = DataUtil.NullString(dr["DESCRIPCION"]);
                        o_MAE_TIPO_AMBITO_AUT.DESCRIPCION_ENG = DataUtil.NullString(dr["DESCRIPCION_ENG"]);
                        l__MAE_TIPO_AMBITO_AUT.Add(o_MAE_TIPO_AMBITO_AUT);
                    }

                    return l__MAE_TIPO_AMBITO_AUT;
                }
            }
        }
            
    }
}
