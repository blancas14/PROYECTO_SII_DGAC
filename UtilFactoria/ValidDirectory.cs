using System;
using System.Collections.Generic;
using System.Configuration;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilFactoria
{
    public class ValidDirectory
    {
        public static DirectoryEntry valDominio(string strUser, string strPass)
        {
            try
            {
                DirectoryEntry rootDSE = new DirectoryEntry("LDAP://RootDSE");
                string configurationNamingContext = ((string)rootDSE.Properties["configurationNamingContext"].Value);
                string defaultNamingContext = ((string)rootDSE.Properties["defaultNamingContext"].Value);
                string strDominio = "";
                int i;
                string strAux = ConfigurationManager.AppSettings.Get("NameDomain").ToString().Trim();
                string[] strArrayMtc = strAux.Split('.');
                strDominio = "LDAP://DC=" + strArrayMtc[0];

                for (i = 0 + 1; i <= strArrayMtc.Length - 1; i++)
                {
                    strDominio = strDominio + ",DC=" + strArrayMtc[i];
                }
                DirectoryEntry objUser;
                DirectoryEntry objDirectoryEntry = new DirectoryEntry(strDominio, strUser, strPass);
                DirectorySearcher objDirectorySearcher = new DirectorySearcher(objDirectoryEntry);
                SearchResult objSearchResult;
                objDirectorySearcher.Filter = "(SAMAccountName=" + strUser.ToLower() + ")";
                try
                {
                    objSearchResult = objDirectorySearcher.FindOne();
                }
                catch (Exception e)
                {
                    throw e;
                }
                objUser = objSearchResult.GetDirectoryEntry();

                return objUser;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static bool UserExists(string UserName)
        {
            string strDominio = "";
            int i;
            string strAux = ConfigurationManager.AppSettings.Get("NameDomain").ToString().Trim();
            string[] strArrayMtc = strAux.Split('.');
            strDominio = "LDAP://DC=" + strArrayMtc[0];

            for (i = 0 + 1; i <= strArrayMtc.Length - 1; i++)
            {
                strDominio = strDominio + ",DC=" + strArrayMtc[i];
            }
            DirectoryEntry de = new DirectoryEntry(strDominio);
            DirectorySearcher deSearch = new DirectorySearcher(de);
            deSearch.Filter = "(sAMAccountName=" + UserName + ")";
            
            SearchResultCollection results = deSearch.FindAll();

            if (results.Count == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        #region USER ENTRY
        public static string _Path = "LDAP://DC=mtc,DC=gob,DC=pe";

        public static DirectoryEntry GetDirectoryEntry()
        {
            DirectoryEntry de = new DirectoryEntry();
            de.Path = _Path;
            return de;
        }

        public static DirectoryEntry UserEntry(string username)
        {
            DirectoryEntry de = ValidDirectory.GetDirectoryEntry();
            DirectorySearcher deSearch = new DirectorySearcher(de);
            deSearch.Filter = "(sAMAccountName=" + username + ")";

            DirectoryEntry userEntry = null;

            try
            {
                SearchResult result = deSearch.FindOne();
                userEntry = result?.GetDirectoryEntry();
            }
            catch (Exception ex)
            {
                string strError = ex.Message;
            }

            return userEntry;
        }

        #endregion USER ENTRY

    }
}
