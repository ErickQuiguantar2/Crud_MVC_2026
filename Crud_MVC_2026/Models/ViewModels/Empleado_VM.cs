using Microsoft.AspNetCore.Mvc.Rendering;

namespace Crud_MVC_2026.Models.ViewModels
{
    public class Empleado_VM
    {
        public Empleado oEmpleado { get; set; }

        public List<SelectListItem> oListaCargos { get; set; }


    }
}
