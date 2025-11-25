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
    public class T_GEND_ACCESO_WWSS_SERVICE_DA : BaseConexion
    {
        //LISTAR LOS ACCESOS (PIDE) DEL USUARIO
        public List<T_GEND_ACCESO_WWSS_SERVICE> PRD_MSELECT_ACCESOS (int ID_USUARIO)
        {
            using(OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ACCESO_WWSS_SERVICE.PRD_MSELECT_ACCESOS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = ID_USUARIO;
                    cmd.Parameters.Add("Out_Cur_Accesos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ACCESO_WWSS_SERVICE> l_GEND_ACCESO_WWSS_SERVICE = new List<T_GEND_ACCESO_WWSS_SERVICE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACCESO_WWSS_SERVICE o_T_GEND_ACCIDENTES_AEREO_PA = new T_GEND_ACCESO_WWSS_SERVICE();
                        o_T_GEND_ACCIDENTES_AEREO_PA.XID_DACCESO_WWSS_SERVICE = CShrapEncryption.EncryptString(dr["ID_DACCESO_WWSS_SERVICE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_ACCIDENTES_AEREO_PA.XID_WWSS_SERVICE = CShrapEncryption.EncryptString(dr["ID_WWSS_SERVICE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_ACCIDENTES_AEREO_PA.DESC_SERVICE = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GEND_ACCIDENTES_AEREO_PA.XDESC_SERVICE = dr["DESCRIPCION"].ToString().Trim().Replace(" ","_");
                        o_T_GEND_ACCIDENTES_AEREO_PA.ID_WWSS_SERVICE = Convert.ToInt32(dr["ID_WWSS_SERVICE"].ToString());
                        
                        l_GEND_ACCESO_WWSS_SERVICE.Add(o_T_GEND_ACCIDENTES_AEREO_PA);
                    }

                    cn.Close();
                    return l_GEND_ACCESO_WWSS_SERVICE;
                }
            }
        }
    }
}
