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
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_PELIGRO_RBS_DA : BaseConexion
    {
        public List<T_GENM_PELIGRO_RBS> prd_get_peligro_rbs()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VIGILANCIA_RBS.prd_get_peligro_rbs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PELIGRO_RBS> l_Peligro_RBS = new List<T_GENM_PELIGRO_RBS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PELIGRO_RBS o_Peligro = new T_GENM_PELIGRO_RBS();
                        o_Peligro.ID_PELIGRO_RBS = DataUtil.ObjectToIntTryParse(dr["ID_PELIGRO_RBS"]);
                        o_Peligro.XID_PELIGRO_RBS = CShrapEncryption.EncryptString(dr["ID_PELIGRO_RBS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Peligro.ID_TIPO_PELIGRO_RBS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_PELIGRO_RBS"]);
                        o_Peligro.ID_TIPO_ACTIVIDAD_RBS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_RBS"]);
                        o_Peligro.CODIGO = DataUtil.ObjectToStringTryParse(dr["CODIGO"]);
                        o_Peligro.TEXTO = DataUtil.ObjectToStringTryParse(dr["TEXTO"]);
                        l_Peligro_RBS.Add(o_Peligro);
                    }

                    cn.Close();
                    return l_Peligro_RBS;
                }
            }
        }
    }
}
