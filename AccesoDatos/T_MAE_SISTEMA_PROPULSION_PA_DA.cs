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
    public class T_MAE_SISTEMA_PROPULSION_PA_DA : BaseConexion
    {
        public List<T_MAE_SISTEMA_PROPULSION_PA> prd_ListaSistemaPropulsion(string descripcion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_ListaSistemaPropulsion", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Propulsion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                   

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_SISTEMA_PROPULSION_PA> l_MAE_SISTEMA_PROPULSION_PA = new List<T_MAE_SISTEMA_PROPULSION_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_SISTEMA_PROPULSION_PA o_T_MAE_SISTEMA_PROPULSION_PA = new T_MAE_SISTEMA_PROPULSION_PA();
                        o_T_MAE_SISTEMA_PROPULSION_PA.XID_SISTEMA_PROPULSION = CShrapEncryption.EncryptString(dr["ID_SISTEMA_PROPULSION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_SISTEMA_PROPULSION_PA.DESCRIPCION_ESPECIFICA = dr["DESCRIPCION_ESPECIFICA"].ToString().Trim();
                        l_MAE_SISTEMA_PROPULSION_PA.Add(o_T_MAE_SISTEMA_PROPULSION_PA);
                    }

                    cn.Close();
                    return l_MAE_SISTEMA_PROPULSION_PA;
                }
            }
        }
    }
}
