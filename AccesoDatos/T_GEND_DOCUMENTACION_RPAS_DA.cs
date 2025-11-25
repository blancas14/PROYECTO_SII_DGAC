using AccesoDatos.Base;
using Entidades;
using Oracle.DataAccess.Client;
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
    public class T_GEND_DOCUMENTACION_RPAS_DA : BaseConexion
    {
        public List<T_GENM_DOCUMENTACION_RPAS> PRD_HSELEC_DOCUMENTACION(string XID_SOLICITUD_RPAS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_HSELEC_DOCUMENTACION", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Solicitud", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_SOLICITUD_RPAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_TDocumento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DOCUMENTACION_RPAS> l_GENM_DOCUMENTACION_RPAS = new List<T_GENM_DOCUMENTACION_RPAS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DOCUMENTACION_RPAS _GENM_DOCUMENTACION_RPAS = new T_GENM_DOCUMENTACION_RPAS();
                        _GENM_DOCUMENTACION_RPAS.XID_DOCUMENTACION = CShrapEncryption.EncryptString(dr["ID_DOCUMENTACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        _GENM_DOCUMENTACION_RPAS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_GENM_DOCUMENTACION_RPAS.Add(_GENM_DOCUMENTACION_RPAS);
                    }

                    List<T_GEND_DOCUMENTACION_RPAS> l_GEND_DOCUMENTACION_RPAS = new List<T_GEND_DOCUMENTACION_RPAS>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_DOCUMENTACION_RPAS _GEND_DOCUMENTACION_RPAS = new T_GEND_DOCUMENTACION_RPAS();
                        _GEND_DOCUMENTACION_RPAS.XID_ADJUNTO_RPAS = CShrapEncryption.EncryptString(dr["ID_ADJUNTO_RPAS"].ToString().Trim(), VariablesWeb.AuthKey);
                        _GEND_DOCUMENTACION_RPAS.XID_DOCUMENTACION = CShrapEncryption.EncryptString(dr["ID_DOCUMENTACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        _GEND_DOCUMENTACION_RPAS.NOM_FILE = dr["NOM_FILE"].ToString().Trim();
                        _GEND_DOCUMENTACION_RPAS.DESC_FILE = dr["DESC_FILE"].ToString().Trim();
                        l_GEND_DOCUMENTACION_RPAS.Add(_GEND_DOCUMENTACION_RPAS);
                    }

                    foreach (var item in l_GENM_DOCUMENTACION_RPAS)
                    {
                        item.l_GEND_DOCUMENTACION_RPAS = l_GEND_DOCUMENTACION_RPAS.Where(x => x.XID_DOCUMENTACION == item.XID_DOCUMENTACION).ToList();
                    }

                    cn.Close();
                    return l_GENM_DOCUMENTACION_RPAS;
                }
            }
        }
    }
}
