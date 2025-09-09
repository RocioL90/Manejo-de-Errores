using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
   public class Archivos
    {
        public static string LeerArchivoSeguro(string path)
        {
            StreamReader reader = null;
            try
            {
                reader = new StreamReader(path);
                return reader.ReadToEnd();
            }
            catch (IOException ex)
            {
                Console.WriteLine("Error de lectura: " + ex.Message);
                return "";
            }
            finally
            {
                if(reader != null)
                    reader.Close();
            }
        }
    }
}
