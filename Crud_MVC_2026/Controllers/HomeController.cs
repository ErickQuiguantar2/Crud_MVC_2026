using Crud_MVC_2026.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Crud_MVC_2026.Models.ViewModels;

namespace Crud_MVC_2026.Controllers
{
    public class HomeController : Controller
    {
        private readonly DbempleadosContext _DBContext;

        public HomeController(DbempleadosContext contexto)
        {
            _DBContext = contexto;
        }
        
        public IActionResult Index()
        {
            List <Empleado> listaEmpleado = _DBContext.Empleados.Include(c => c.oCargo).ToList();
            return View(listaEmpleado);
        }

        [HttpGet]
        public IActionResult Empleado_Detalle(int IdEmpleado)
        {
            Empleado_VM oEmpleadoVM = new Empleado_VM()
            {
                oEmpleado = new Empleado(),
                oListaCargos = _DBContext.Cargos.Select(cargo => new SelectListItem()
                {
                    Text = cargo.Descripcion,
                    Value = cargo.IdCargo.ToString()
                }).ToList()
            };
            if (IdEmpleado != 0)
            {
                oEmpleadoVM.oEmpleado = _DBContext.Empleados.Find(IdEmpleado);
            }

            return View(oEmpleadoVM);
        }

        [HttpPost]
        public IActionResult Empleado_Detalle(Empleado_VM oEmpleadoVM)
        {
            if(oEmpleadoVM.oEmpleado.IdEmpleado == 0)
            {
                _DBContext.Empleados.Add(oEmpleadoVM.oEmpleado);
            }
            else
            {
                _DBContext.Empleados.Update(oEmpleadoVM.oEmpleado);
            }
            _DBContext.SaveChanges();

            return RedirectToAction("Index", "Home");
        }

        [HttpDelete]
        public IActionResult Eliminar(int IdEmpleado)
        {
            Empleado oEmpleado = _DBContext.Empleados.Include(c => c.oCargo).Where(e => e.IdEmpleado == IdEmpleado).FirstOrDefault();
            return View(oEmpleado);
        }

        [HttpPost]
        public IActionResult Eliminar(Empleado oEmpleado)
        {
            _DBContext.Empleados.Remove(oEmpleado);
            _DBContext.SaveChanges();

            return RedirectToAction("Index", "Home");
        }
    }
}

