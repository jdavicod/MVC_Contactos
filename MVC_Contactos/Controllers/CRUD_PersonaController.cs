using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using MVC_Contactos.Models;

namespace MVC_Contactos.Controllers
{
    public class CRUD_PersonaController : Controller
    {
        // creamos la variable de almacenamiento de la lista de personas

        public static List<ModeloPersona> listaPersonas = new List<ModeloPersona>()
        {
            new ModeloPersona() { PersonaId = 1, Nombre = "Juan Perez", Telefono = "555234", Email = "juanP@gmail.com" },
            new ModeloPersona() { PersonaId = 2, Nombre = "Andre Mazo", Telefono = "111123", Email = "Andres@gmail.com" },
            new ModeloPersona() { PersonaId = 3, Nombre = "Jorge hoyos", Telefono = "7777", Email = "JorgeH@gmail.com" },
            new ModeloPersona() { PersonaId = 4, Nombre = "Melany Bravo", Telefono = "315489", Email = "MElaB12@gmail.com" }
        };

        //get: CRUD_Persona

        public IActionResult Index()
        {
            return View(listaPersonas);
        }

        //get: NUEVO REGISTRO - FORMULARIO EN BLANCO

        public IActionResult Nuevo()
        {
            return View();
        }

        [HttpPost] // Metodo para recibir lso datos para ingreso de nuevo registro
        public IActionResult Nuevo(IFormCollection collection)
        {
            Random rnd = new Random();

            var Persona = new ModeloPersona
            {
                PersonaId = rnd.Next(10, 99),
                Nombre = collection["Nombre"],
                Telefono = collection["Telefono"],
                Email = collection["Email"]
            };

            listaPersonas.Add(Persona);

            return RedirectToAction("Index");
        }

        //get: EDITAR REGISTRO - FORMULARIO CON DATOS

        public IActionResult Editar(int id)
        {
            var Persona = listaPersonas.Single(p => p.PersonaId == id);
            return View(Persona);
        }


        //post: EDITAR REGISTRO - ACTUALIZAR DATOS
        [HttpPost]
        public IActionResult Editar(int id, IFormCollection collection)
        {
            var Persona = listaPersonas.FirstOrDefault(p => p.PersonaId == id);

            if (Persona != null)
            {
                Persona.Nombre = collection["Nombre"];
                Persona.Telefono = collection["Telefono"];
                Persona.Email = collection["Email"];

            }
            return RedirectToAction("Index");
        }

        //get: ELIMINAR REGISTRO - CONFIRMAR ELIMINACION

        public IActionResult Borrar(int id)
        {
            var Persona = listaPersonas.Single(p => p.PersonaId == id);
            return View(Persona);
        }

        //post: ELIMINAR REGISTRO - ELIMINAR DEFINITIVAMENTE
        [HttpPost] // Metodo para borrar registro despues de confirmar
        public IActionResult Borrar(int id, IFormCollection collection)
        {
            var Persona = listaPersonas.FirstOrDefault(p => p.PersonaId == id);
            if (Persona != null)
            {
                listaPersonas.Remove(Persona);
            }
            return RedirectToAction("Index");




        }
    }
}