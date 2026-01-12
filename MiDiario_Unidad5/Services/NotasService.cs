using Microsoft.EntityFrameworkCore;
using MiDiario_Unidad5.Models.Entities;
using MiDiario_Unidad5.Models.ViewModels;
using MiDiario_Unidad5.Repositories;
using static System.Net.Mime.MediaTypeNames;

namespace MiDiario_Unidad5.Services
{
    public class NotasService
    {
        private readonly Repository<Notas> repository;
        private readonly Repository<Imagenes> imagenesRepository;

        public NotasService(Repository<Notas> repository, Repository<Imagenes> imagenesRepository) 
        {
            this.repository = repository;
            this.imagenesRepository = imagenesRepository;
        }

        public IEnumerable<IndexNotaViewModel> GetNotasPorAutor(int idAutor)
        {
            return repository.GetAll().Where(x => x.Idusuario == idAutor)
                .Select(x => new IndexNotaViewModel()
                {
                    Id = x.Id,
                    Titulo = x.Titulo,
                    Contenido = x.Contenido,
                    FechaCreacion = x.FechaCreacion
                });
        }

        public void AgregarNota(AgregarNotaViewModel vm, int id)
        {
            // Crear la nota primero
            var nuevaNota = new Notas()
            {
                Idusuario = id,
                Titulo = vm.Titulo,
                Contenido = vm.Contenido,
                FechaCreacion = DateTime.Now
            };

            repository.Insert(nuevaNota);

            if (vm.Imagenes == null || !vm.Imagenes.Any())
                return;

            GuardarImagenes(vm.Imagenes,nuevaNota.Id);

        }

        public void EditarNota(EditarNotaViewModel vm, int idusuario)
        {
            var nota = repository.Get(vm.Id);

            if (nota == null)
            {
                return;
            }

            nota.Titulo = vm.Titulo;
            nota.Contenido = vm.Contenido;

            repository.Update(nota);

            // 🗑️ Eliminar imágenes marcadas
            if (vm.ImagenesEliminar.Any())
            {
                foreach (var imgId in vm.ImagenesEliminar)
                {
                    var img = imagenesRepository.Get(imgId);
                    if (img == null)
                    {
                        continue;
                    }

                    var rutaFisica = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        img.Ruta.TrimStart('/')
                    );

                    if (System.IO.File.Exists(rutaFisica))
                        System.IO.File.Delete(rutaFisica);

                    imagenesRepository.Delete(img.Id);
                }
            }

            // ➕ Guardar nuevas imágenes
            if (vm.ImagenesNuevas != null)
            {
                GuardarImagenes(vm.ImagenesNuevas, nota.Id);
            }


        }
        public void EliminarNota(EliminarNotaViewModel vm, int idusuario)
        {
            var nota = repository.GetAll().AsQueryable().Include(x => x.Imagenes).FirstOrDefault(x => x.Id == vm.Id && x.Idusuario == idusuario);




            if (nota != null)
            {
                if (nota.Imagenes.Any())
                {
                    var imgstodelete = nota.Imagenes.ToList();
                    foreach (var img in imgstodelete)
                    {
                        if (img == null)
                        {
                            continue;
                        }

                        var rutaFisica = Path.Combine(
                            Directory.GetCurrentDirectory(),
                            "wwwroot",
                            img.Ruta.TrimStart('/')
                        );

                        if (System.IO.File.Exists(rutaFisica))
                            System.IO.File.Delete(rutaFisica);

                        imagenesRepository.Delete(img.Id);
                    }
                }


                repository.Delete(nota.Id);
            }



        }

        

        public EditarNotaViewModel? GetEditar(int idNota, int idusuario)
        {
            var nota = repository.GetAll().AsQueryable().Include(x => x.Imagenes).FirstOrDefault(x => x.Id == idNota && x.Idusuario==idusuario);
            if (nota == null)
            {
                return null;
            }
            return new EditarNotaViewModel()
            {
                Id = nota.Id,
                Titulo = nota.Titulo,
                Contenido = nota.Contenido,
                ImagenesActuales = nota.Imagenes.Select(x => new ImageneViewModel()
                {
                    Id=x.Id,
                    src = x.Ruta
                }).ToList()
            };
        }

        public VerViewModel? GetVer(int idNota, int idusuario)
        {
            var nota = repository.GetAll().AsQueryable().Include(x=>x.Imagenes).FirstOrDefault(x => x.Id == idNota && x.Idusuario == idusuario);
            if (nota == null)
            {
                return null;
            }
            return new VerViewModel()
            {
                Id = nota.Id,
                Titulo = nota.Titulo,
                Contenido = nota.Contenido,
                FechaCreacion = nota.FechaCreacion,
                Imagenes=nota.Imagenes.Select(x=>new ImageneViewModel()
                {
                    src=x.Ruta
                }).ToList()
            };
        }

       
        public EliminarNotaViewModel? GetEliminar(int idNota, int idusuario)
        {
            var nota = repository.GetAll().FirstOrDefault(x => x.Id == idNota && x.Idusuario == idusuario);
            if (nota == null)
            {
                return null;
            }
            return new EliminarNotaViewModel()
            {
                Id = nota.Id,
                Titulo = nota.Titulo,
            };

        }


        private void GuardarImagenes(List<IFormFile> imagenes, int idNota)
        {
            if (!imagenes.Any()) return;

            string ruta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "imagenes");

            if (!Directory.Exists(ruta))
                Directory.CreateDirectory(ruta);

            string[] tiposPermitidos = { "image/jpeg", "image/png", "image/webp" };
            long maxSize = 5 * 1024 * 1024; // 5 MB


            foreach (var img in imagenes)
            {
                if (img.Length == 0)
                    continue;

                if (img.Length > maxSize)
                    continue;

                if (!tiposPermitidos.Contains(img.ContentType))
                    continue;

                string nombre = $"{Guid.NewGuid()}{Path.GetExtension(img.FileName)}";
                string path = Path.Combine(ruta, nombre);

                using var fs = new FileStream(path, FileMode.Create);
                img.CopyTo(fs);



                imagenesRepository.Insert(new Imagenes
                {
                    IdNota = idNota,
                    Ruta = "/imagenes/" + nombre
                });
            }
        }









    }
}
