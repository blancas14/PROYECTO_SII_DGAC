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
    public class T_MAE_SUB_CODIGO_ATA_DA : BaseConexion
    {
        public List<T_MAE_SUB_CODIGO_ATA> prd_sel_sub_cod_ata_ids()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_sel_sub_cod_ata_ids", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Ids", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_SUB_CODIGO_ATA> l_MAE_SUB_CODIGO_ATA = new List<T_MAE_SUB_CODIGO_ATA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_SUB_CODIGO_ATA o_TMAE_SUB_CODIGO_ATA = new T_MAE_SUB_CODIGO_ATA();
                        o_TMAE_SUB_CODIGO_ATA.XID_SUB_CODIGO_ATA = CShrapEncryption.EncryptString(dr["ID_SUB_CODIGO_ATA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_SUB_CODIGO_ATA.SUB_CODIGO = dr["SUB_CODIGO_ATA"].ToString().Trim();
                        o_TMAE_SUB_CODIGO_ATA.XID_CODIGO_ATA = CShrapEncryption.EncryptString(dr["ID_CODIGO_ATA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_MAE_SUB_CODIGO_ATA.Add(o_TMAE_SUB_CODIGO_ATA);
                    }

                    cn.Close();
                    return l_MAE_SUB_CODIGO_ATA;
                }
            }
        }

    }
}
