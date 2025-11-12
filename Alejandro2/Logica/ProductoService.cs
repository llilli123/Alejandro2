using System.Collections.Generic;
using System.Linq;
using Alejandro2.Datos.Entities;

namespace Alejandro.Logic
{
    public class ProductoService
    {
        public List<producto> ObtenerProductos()
        {
            using (var db = new InventarioDBEntities())
            {
                return db.productos
                 .AsNoTracking()  // opcional, mejora performance para solo lectura
                 .ToList();
            }
        }

        public void AgregarProducto(producto p)
        {
            using (var db = new InventarioDBEntities())
            {
                db.productos.Add(p);
                db.SaveChanges();
            }
        }

        public void EliminarProducto(string id)
        {
            using (var db = new InventarioDBEntities())
            {
                var prod = db.productos.Find(id);
                if (prod != null)
                {
                    db.productos.Remove(prod);
                    db.SaveChanges();
                }
            }
        }
    }
}
