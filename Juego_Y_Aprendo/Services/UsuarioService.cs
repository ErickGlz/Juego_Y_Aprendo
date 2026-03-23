using Juego_Y_Aprendo.Models.Entities;
using Juego_Y_Aprendo.Models.ViewModels;
using Juego_Y_Aprendo.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Juego_Y_Aprendo.Services
{
    public class UsuarioService
    {
        private readonly SistemaJuegosContext _context;
        private readonly Repository<Usuarios> _usuariosRepo;

        public UsuarioService(SistemaJuegosContext context, Repository<Usuarios> usuariosRepo)
        {
            _context = context;
            _usuariosRepo = usuariosRepo;
        }
        public (bool, string) RegistrarUsuario(RegisterViewModel model)
        {
            if (_usuariosRepo.GetAll().Any(u => u.CorreoElectronico == model.Correo))
                return (false, "El correo ya se encuentra registrado");
            Usuarios nuevo = new Usuarios()
            {

                Contrasena = Sha256Helper.ComputeHash(model.Contrasena ?? ""),
                CorreoElectronico = model.Correo ?? "",
                NombreCompleto = model.Nombre ?? ""
            };
            _usuariosRepo.Insert(nuevo);
            return (true, string.Empty);
        }
        public Usuarios? Login(LoginViewModel model)
        {
            var usuario = _usuariosRepo.GetAll().FirstOrDefault(u => u.CorreoElectronico == model.Correo && u.Contrasena ==
            Sha256Helper.ComputeHash(model.Contrasena ?? ""));

            return usuario;


        }
    }
}
