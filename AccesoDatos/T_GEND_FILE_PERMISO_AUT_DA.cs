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
    public class T_GEND_FILE_PERMISO_AUT_DA : BaseConexion
    {
        public T_GEND_FILE_PERMISO_AUT prd_detalle_documento(T_GEND_FILE_PERMISO_AUT o_Genm_Documento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_MSELECT_FILE_AUT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Documento.XID_FILE_PERMISO_AUT,VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_FILE_PERMISO_AUT obj_Genm_Documento = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Documento = new T_GEND_FILE_PERMISO_AUT();
                        obj_Genm_Documento.XID_FILE_PERMISO_AUT = CShrapEncryption.EncryptString(dr["ID_FILE_PERMISO_AUT"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Documento.NOMBRE_ARCHIVO = dr["NOMBRE_ARCHIVO"].ToString().Trim();
                        obj_Genm_Documento.DESC_FILE = dr["DESC_FILE"].ToString().Trim();
                        obj_Genm_Documento.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));
                    }

                    cn.Close();
                    return obj_Genm_Documento;
                }
            }
        }
    }
}
