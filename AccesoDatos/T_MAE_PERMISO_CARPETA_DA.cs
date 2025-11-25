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

namespace AccesoDatos
{
    public class T_MAE_PERMISO_CARPETA_DA : BaseConexion
    {
        public List<T_MAE_PERMISO_CARPETA> prd_lista_permiso_carpeta()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_OPS.prd_lista_permiso_carpeta", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_PERMISO_CARPETA> l_T_MAE_PERMISO_CARPETA = new List<T_MAE_PERMISO_CARPETA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_PERMISO_CARPETA o_TMAE_PERMISO_CARPETA = new T_MAE_PERMISO_CARPETA();
                        o_TMAE_PERMISO_CARPETA.ID_PERMISO_CARPETA = DataUtil.ObjectToIntTryParse(dr["ID_PERMISO_CARPETA"]);
                        o_TMAE_PERMISO_CARPETA.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_TMAE_PERMISO_CARPETA.ICONO = DataUtil.ObjectToStringTryParse(dr["ICONO"]);
                        o_TMAE_PERMISO_CARPETA.CLASE = DataUtil.ObjectToStringTryParse(dr["CLASE"]);
                        l_T_MAE_PERMISO_CARPETA.Add(o_TMAE_PERMISO_CARPETA);
                    }

                    cn.Close();
                    return l_T_MAE_PERMISO_CARPETA;

                }
            }

        }
    }
}
