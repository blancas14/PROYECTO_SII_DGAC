using AccesoDatos.Base;
using Entidades.Helpers;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilFactoria;
using UtilesWeb;

namespace AccesoDatos
{
    public class T_MAE_ENCABEZADO_PVE_DA : BaseConexion
    {
        public List<T_MAE_ENCABEZADO_PVE> prd_Select_Encabezado_Pve()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BALOTARIO_PVE.PRD_SELECT_ENCABEZADO_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Encabezado_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ENCABEZADO_PVE> l_Mae_Encabezado_Pve = new List<T_MAE_ENCABEZADO_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ENCABEZADO_PVE o_Mae_Encabezado_Pve = new T_MAE_ENCABEZADO_PVE();
                        o_Mae_Encabezado_Pve.XID_ENCABEZADO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ENCABEZADO_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Encabezado_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Encabezado_Pve.Add(o_Mae_Encabezado_Pve);
                    }

                    cn.Close();

                    return l_Mae_Encabezado_Pve;
                }
            }
        }
    }
}
