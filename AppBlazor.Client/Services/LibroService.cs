using AppBlazor.Entities;

namespace AppBlazor.Client.Services
{
    public class LibroService
    {
        private List<LibroListCLS> lista;

        public LibroService()
        {
            lista = new List<LibroListCLS>();
            lista.Add(new LibroListCLS { idlibro = 1, titulo = "Libro 1" });
            lista.Add(new LibroListCLS { idlibro = 2, titulo = "Libro 2" });
        }

        public List<LibroListCLS> listarLibros()
        {
            return lista;
        }
        public void eliminarLibro(int idlibro)
        {
            var listaQueda = lista.Where(p => p.idlibro != idlibro).ToList();
            lista = listaQueda;
        }
    }
}
