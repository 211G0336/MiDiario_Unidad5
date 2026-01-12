using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiDiario_Unidad5.Models.ViewModels;
using MiDiario_Unidad5.Services;
using System.Security.Claims;

namespace MiDiario_Unidad5.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        public HomeController(NotasService notasService)
        {
            NotasService = notasService;
        }

        public NotasService NotasService { get; }

        public IActionResult Index()
        {
            IndexViewModel vm = GetIndexData();
            return View(vm);
        }

        public IActionResult Agregar()
        {
            var vm = GetIndexData();
            vm.Add = new();
            return View("Index", vm);
        }


        [HttpPost]
        public IActionResult Agregar(IndexViewModel vm)
        {
            if (ModelState.IsValid && vm.Add != null)
            {
                var id = int.Parse(User.Claims.First(x => x.Type ==
                ClaimTypes.NameIdentifier).Value);
                NotasService.AgregarNota(vm.Add, id);
                return RedirectToAction("Index");
            }
            var vm2 = GetIndexData();
            vm2.Add = vm.Add;
            return View("Index", vm2);
        }



        public IActionResult Editar(int id)
        {
            var idusuario = int.Parse(User.Claims.First(x => x.Type ==
                        ClaimTypes.NameIdentifier).Value);
            var model = NotasService.GetEditar(id, idusuario);
            if (model == null)
            {
                var vm = GetIndexData();
                return View("Index", vm);
            }
            else
            {
                var vm = GetIndexData();
                vm.Edit = model;
                return View("Index", vm);
            }
        }


        [HttpPost]
        public IActionResult Editar(IndexViewModel vm)
        {
            if (ModelState.IsValid && vm.Edit != null)
            {
                var id = int.Parse(User.Claims.First(x => x.Type ==
                ClaimTypes.NameIdentifier).Value);
                NotasService.EditarNota(vm.Edit, id);
                return RedirectToAction("Index");
            }
            var vm2 = GetIndexData();
            vm2.Edit = vm.Edit;
            return View("Index", vm2);
        }

        public IActionResult Eliminar(int id)
        {
            var idusuario = int.Parse(User.Claims.First(x => x.Type ==
                        ClaimTypes.NameIdentifier).Value);
            var model = NotasService.GetEliminar(id, idusuario);
            if (model == null)
            {
                var vm = GetIndexData();
                return View("Index", vm);
            }
            else
            {
                var vm = GetIndexData();
                vm.Delete = model;
                return View("Index", vm);
            }
        }


        [HttpPost]
        public IActionResult Eliminar(IndexViewModel vm)
        {
            if (ModelState.IsValid && vm.Delete != null)
            {
                var id = int.Parse(User.Claims.First(x => x.Type ==
                ClaimTypes.NameIdentifier).Value);
                NotasService.EliminarNota(vm.Delete, id);
                return RedirectToAction("Index");
            }
            var vm2 = GetIndexData();
         
            return View("Index", vm2);
        }

        public IActionResult Ver(int id)
        {
            var idusuario = int.Parse(User.Claims.First(x => x.Type ==
                        ClaimTypes.NameIdentifier).Value);
            var model = NotasService.GetVer(id, idusuario);
            if (model == null)
            {
                var vm = GetIndexData();
                return View("Index", vm);
            }
            else
            {
                var vm = GetIndexData();
                vm.Ver = model;
                return View("Index", vm);
            }
        }



        private IndexViewModel GetIndexData()
        {
            var idusuario = int.Parse(User.Claims.First(x => x.Type ==
                        ClaimTypes.NameIdentifier).Value);
            IndexViewModel vm= new IndexViewModel();
            vm.Notas = NotasService.GetNotasPorAutor(idusuario);
            return vm;
        }



       


    }
}
