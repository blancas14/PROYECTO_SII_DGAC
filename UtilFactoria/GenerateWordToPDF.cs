using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Word = Microsoft.Office.Interop.Word;

namespace UtilFactoria
{
    public class GenerateWordToPDF
    {
        public bool GenerarWordToPDF(string RutaWord, string RutaPDF)
        {
            bool flag = false;
            try
            {
                object misValue = System.Reflection.Missing.Value;
                
                var WORD = new Word.Application();

                Word.Document doc = WORD.Documents.Open(RutaWord);
                doc.Activate();

                doc.SaveAs2(RutaPDF, Word.WdSaveFormat.wdFormatPDF, misValue, misValue, misValue,
                misValue, misValue, misValue, misValue, misValue, misValue, misValue);

                doc.Close();
                WORD.Quit();

                releaseObject(doc);
                releaseObject(WORD);

                flag = true;
            }
            catch (Exception)
            {
                flag = false;
            }

            return flag;
        }

        private void releaseObject(object obj)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                obj = null;
            }
            catch (Exception ex)
            {
                //TODO
            }
            finally
            {
                GC.Collect();
            }
        }

    }
}
