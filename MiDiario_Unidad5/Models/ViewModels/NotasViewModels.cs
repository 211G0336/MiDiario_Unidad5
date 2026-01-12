using MiDiario_Unidad5.Models.Entities;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace MiDiario_Unidad5.Models.ViewModels
{

    public class AgregarNotaViewModel
    {
        public int IdAutor { get; set; }

        [Required(ErrorMessage = "El titulo es requerido")]
        public string Titulo { get; set; } = null!;

        [StringLength(500, MinimumLength = 1, ErrorMessage = "El contenido no puede estar vacio")]

        public string Contenido { get; set; } = null!;
        public List<IFormFile>? Imagenes { get; set; } = null!;
    }

    public class IndexNotaViewModel
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = null!;
        public string Contenido { get; set; } = null!;
        public DateTime FechaCreacion { get; set; }
    }

    public class EditarNotaViewModel
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = null!;
        public string Contenido { get; set; } = null!;

        public List<ImageneViewModel> ImagenesActuales { get; set; } = new();

        public List<int> ImagenesEliminar { get; set; } = new();

        public List<IFormFile>? ImagenesNuevas { get; set; } = new();

    }

    public class EliminarNotaViewModel
    {
        public int Id { get; set; }
        public string? Titulo { get; set; }
    }

    public class VerViewModel
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = null!;
        public string Contenido { get; set; } = null!;

        public List<ImageneViewModel> Imagenes = new();
        public DateTime FechaCreacion { get; set; } 

    }

    public class IndexViewModel
    {
        public IEnumerable<IndexNotaViewModel>? Notas { get; set; } = null!;

        public AgregarNotaViewModel? Add { get; set; }

        public EditarNotaViewModel? Edit { get; set; }

        public EliminarNotaViewModel? Delete { get; set; }

        public VerViewModel? Ver { get; set; }

    }








}
