using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using SistemaVentasWebb.Utils;
using SistemaVentasWebb.Interfaces;
using SistemaVentasWebb.Repositories;
using SistemaVentasWebb.Services;
using SistemaVentasWebb.Models;
using SistemaVentasWebb.Repositories.Interfaces;

namespace SistemaVentasWebb
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // --- REGISTRO DE SERVICIOS Y PATRONES ---
            var context = ConexionSingleton.GetInstance();

            // Registro de los repositorios
            ServiceLocator.Register<IProductoRepository>(new ProductoRepository(context));
            ServiceLocator.Register<IUnitOfWork>(new UnitOfWork(context));

            // Registro del servicio ProductoService
            ServiceLocator.Register<IProductoService>(new ProductoService(
                ServiceLocator.Resolve<IProductoRepository>(),
                ServiceLocator.Resolve<IUnitOfWork>()
            ));

            // --- REGISTRO DE IUSUARIO SERVICE ---
            ServiceLocator.Register<IUsuarioService>(new UsuarioService(
                ServiceLocator.Resolve<IUnitOfWork>()
            ));

            // --- REGISTRO DE ICLIENTE SERVICE ---
            ServiceLocator.Register<IClienteService>(new ClienteService(
                ServiceLocator.Resolve<IUnitOfWork>()
            ));

            // --- REGISTRO DE IVENTA SERVICE ---
            ServiceLocator.Register<IVentaService>(new VentaService(
                ServiceLocator.Resolve<IUnitOfWork>()
            ));

            // --- REGISTRO DEL REPOSITORIO DE VENTAS ---
            ServiceLocator.Register<IVentaRepository>(new VentaRepository(context));

            // --- REGISTRO DE IROL SERVICE ---
            ServiceLocator.Register<IRolService>(new RolService(
                ServiceLocator.Resolve<IUnitOfWork>()
            ));

            // --- REGISTRO DEL REPOSITORIO DE ROLES ---
            ServiceLocator.Register<IRolRepository>(new RolRepository(context));

            // Registro del servicio de Roles
            ServiceLocator.Register<IRolService>(new RolService(
                ServiceLocator.Resolve<IUnitOfWork>()
            ));

            // Registro del repositorio de Roles
            ServiceLocator.Register<IRolRepository>(new RolRepository(context));

        }
    }
}
