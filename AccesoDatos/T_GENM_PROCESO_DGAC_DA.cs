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
    public class T_GENM_PROCESO_DGAC_DA : BaseConexion
    {
        public T_GENM_PROCESO_DGAC prd_proceso_correo(int In_Codigo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_SNSP.prd_proceso_correo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Codigo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Codigo);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Principal", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Correo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PROCESO_DGAC o_Proceso = new T_GENM_PROCESO_DGAC();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Proceso.ID_PROCESO_DGAC = DataUtil.ObjectToIntTryParse(dr["ID_PROCESO_DGAC"]);
                        o_Proceso.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Proceso.CODIGO = DataUtil.ObjectToIntTryParse(dr["CODIGO"]);
                        
                    }

                    List<T_GEND_CORREO_PROCESO_DGAC> l_GEND_CORREO_PROCESO_DGAC = new List<T_GEND_CORREO_PROCESO_DGAC>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_CORREO_PROCESO_DGAC o_Correo = new T_GEND_CORREO_PROCESO_DGAC();
                        o_Correo.ID_CORREO_PROCESO_DGAC = DataUtil.ObjectToIntTryParse(dr["ID_CORREO_PROCESO_DGAC"]);
                        o_Correo.CORREO = DataUtil.ObjectToStringTryParse(dr["CORREO"]);
                        l_GEND_CORREO_PROCESO_DGAC.Add(o_Correo);
                    }
                    o_Proceso.l_T_GEND_CORREO_PROCESO_MAIN = l_GEND_CORREO_PROCESO_DGAC;

                    l_GEND_CORREO_PROCESO_DGAC = new List<T_GEND_CORREO_PROCESO_DGAC>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GEND_CORREO_PROCESO_DGAC o_Correo = new T_GEND_CORREO_PROCESO_DGAC();
                        o_Correo.ID_CORREO_PROCESO_DGAC = DataUtil.ObjectToIntTryParse(dr["ID_CORREO_PROCESO_DGAC"]);
                        o_Correo.CORREO = DataUtil.ObjectToStringTryParse(dr["CORREO"]);
                        l_GEND_CORREO_PROCESO_DGAC.Add(o_Correo);
                    }
                    o_Proceso.l_T_GEND_CORREO_PROCESO_DGAC = l_GEND_CORREO_PROCESO_DGAC;

                    cn.Close();

                    return o_Proceso;
                }
            }
        }

        public List<T_GEND_CORREO_PROCESO_DGAC> prd_get_inspector_ipm_ipo(T_GENM_SUCESO_NO o_Suceso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_SNSP.prd_get_inspector_ipm_ipo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_Suceso.ID_SUCESO_NO;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_GEND_CORREO_PROCESO_DGAC> l_GEND_CORREO_PROCESO_DGAC = new List<T_GEND_CORREO_PROCESO_DGAC>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_CORREO_PROCESO_DGAC o_Correo = new T_GEND_CORREO_PROCESO_DGAC();
                        o_Correo.ID_CORREO_PROCESO_DGAC = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]);
                        o_Correo.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_Correo.CORREO = DataUtil.ObjectToStringTryParse(dr["CORREOS"]);
                        l_GEND_CORREO_PROCESO_DGAC.Add(o_Correo);
                    }
                    

                    cn.Close();

                    return l_GEND_CORREO_PROCESO_DGAC;
                }
            }
        }

    }
}
