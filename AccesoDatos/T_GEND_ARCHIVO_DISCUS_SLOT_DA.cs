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

namespace AccesoDatos
{
    public class T_GEND_ARCHIVO_DISCUS_SLOT_DA : BaseConexion
    {
        public T_GEND_ARCHIVO_DISCUS_SLOT prd_det_file_discusion(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_det_file_discusion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo_Discusion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Index);
                    cmd.Parameters.Add("Out_Cur_File", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_ARCHIVO_DISCUS_SLOT obj_l_T_Gend_Archivo = null;
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_l_T_Gend_Archivo = new T_GEND_ARCHIVO_DISCUS_SLOT();
                        obj_l_T_Gend_Archivo.ID_ARCHIVO_DISCUS_SLOT = DataUtil.ObjectToIntTryParse(dr["ID_ARCHIVO_DISCUS_SLOT"]);
                        obj_l_T_Gend_Archivo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        obj_l_T_Gend_Archivo.ARCHIVO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);
                    }

                    cn.Close();
                    return obj_l_T_Gend_Archivo;
                }
            }
        }
    }
}
