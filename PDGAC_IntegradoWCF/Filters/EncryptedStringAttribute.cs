using System;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using UtilFactoria;

namespace PDGAC_IntegradoWCF.Filters
{
    public class EncryptedStringAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            var stringValue = value as String;

            if (String.IsNullOrEmpty(stringValue))
            {
                return true;
            }

            try
            {
                Convert.ToInt32(CShrapEncryption.DecryptString(stringValue, ConfigurationManager.AppSettings["EncryptedText"]));
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
