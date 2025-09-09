using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryFacturacion.Data
{
    public class DataHelper
    {
        private static DataHelper _instance;
        private string _cnnString;

        private DataHelper()
        { 
            _cnnString = Properties.Resources.conexionString;
        }

        public static DataHelper GetInstance()
        { 
            if (_instance == null)
                _instance = new DataHelper();

            return _instance;
        }

    }
}
