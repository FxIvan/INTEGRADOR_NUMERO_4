using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace INTEGRADOR_NUMERO_4
{
    public class Product : ICloneable, IEnumerable, IComparer
    {
        // --- Propiedades ---
        public string Id { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }

        // --- Campos privados ---
        private string[] _partesId;

        // --- Constructor ---
        public Product(string id, string descripcion, decimal precio, int stock)
        {
            if (!ValidarId(id))
                throw new ArgumentException("El formato del Id no es válido. Ejemplo: 001-L01-OP200-02/10/2018");

            Id = id;
            Descripcion = descripcion;
            Precio = precio;
            Stock = stock;
            _partesId = Id.Split('-');
        }

        // --- Validación de ID ---
        private bool ValidarId(string id)
        {
            string pattern = @"^\d{3}-L\d{2}-OP\d{3}-\d{2}/\d{2}/\d{4}$";
            return Regex.IsMatch(id, pattern);
        }

        // --- ICloneable ---
        public object Clone()
        {
            return new Product(Id, Descripcion, Precio, Stock);
        }

        // --- IEnumerable ---
        public IEnumerator GetEnumerator()
        {
            // devuelve un enumerador nuevo e independiente
            return new PartesIdEnumerator(_partesId);
        }

        // --- Clase interna que implementa IEnumerator ---
        private class PartesIdEnumerator : IEnumerator
        {
            private readonly string[] _partes;
            private int _posicion = -1;

            public PartesIdEnumerator(string[] partes)
            {
                _partes = partes;
            }

            public bool MoveNext()
            {
                _posicion++;
                return _posicion < _partes.Length;
            }

            public void Reset()
            {
                _posicion = -1;
            }

            public object Current
            {
                get
                {
                    if (_posicion < 0 || _posicion >= _partes.Length)
                        throw new InvalidOperationException("Posición fuera del rango del enumerador.");
                    return _partes[_posicion];
                }
            }
        }

        // --- IComparer ---
        public int Compare(object x, object y)
        {
            Product p1 = (Product)x;
            Product p2 = (Product)y;

            return p1.Id.CompareTo(p2.Id);
        }

        public override string ToString()
        {
            return $"{Id} - {Descripcion} - ${Precio} - Stock: {Stock}";
        }
    }
}
