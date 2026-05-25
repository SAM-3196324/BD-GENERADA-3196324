using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BD_GENERADA_3196324
{
    class CONEXION
    {
        //PARAMETROS PARA LA CADENA DE CONEXION
        public string Servidor, usurario, clave, db;
        public string cadena;

        //FUNCION QUE TENDRA LA CADENA DE CONEXION 

        public void conec()
        {
            Servidor = "SAM\\SQLEXPRESS";
            db = "DB_Avanzada";
            usurario = "sa";
            clave = "123456";
            cadena = "Server=" + Servidor + ";uid=" + usurario + ";pwd=" + clave + ";database=" + db;
        }
    }

}
