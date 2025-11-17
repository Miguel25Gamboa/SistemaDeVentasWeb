using SistemaVentasWebb.Models;

namespace SistemaVentasWebb.Utils
{
    public sealed class ConexionSingleton
    {
        private static SISTEMA_VENTASZSEntities1 _instance;

        private ConexionSingleton() { }

        public static SISTEMA_VENTASZSEntities1 GetInstance()
        {
            if (_instance == null)
            {
                _instance = new SISTEMA_VENTASZSEntities1();
            }
            return _instance;
        }
    }
}
