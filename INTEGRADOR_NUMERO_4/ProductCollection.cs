using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INTEGRADOR_NUMERO_4
{
    public class ProductCollection : IEnumerable
    {
        private List<Product> productos = new List<Product>();

        public void Add(Product p) => productos.Add(p);
        public void Remove(Product p) => productos.Remove(p);
        public List<Product> ToList() => new List<Product>(productos);
        public IEnumerator GetEnumerator() => productos.GetEnumerator();

        public void OrdenarPorId(bool asc = true)
        {
            productos.Sort((a, b) => asc ? a.Id.CompareTo(b.Id) : b.Id.CompareTo(a.Id));
        }

        public void OrdenarPorPrecio(bool asc = true)
        {
            productos.Sort((a, b) => asc ? a.Precio.CompareTo(b.Precio) : b.Precio.CompareTo(a.Precio));
        }
    }
}
