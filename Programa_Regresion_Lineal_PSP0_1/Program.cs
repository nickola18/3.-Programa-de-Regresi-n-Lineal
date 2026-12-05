using System;
using System.Globalization;

namespace RegresionPSP
{
    /// <summary>Nodo de la lista enlazada: guarda un par de reales (x, y).</summary>
    public class NodoPar
    {
        /// <summary>Valor x del par (variable independiente).</summary>
        public double X { get; set; }

        /// <summary>Valor y del par (variable dependiente).</summary>
        public double Y { get; set; }

        /// <summary>Siguiente nodo de la lista; null en el último.</summary>
        public NodoPar Siguiente { get; set; }
    }

    /// <summary>Lista enlazada simple que almacena n pares de datos (x, y).</summary>
    public class ListaPares
    {
        /// <summary>Primer nodo de la lista; null si la lista está vacía.</summary>
        public NodoPar Primero { get; private set; }

        /// <summary>Cantidad n de pares almacenados enl programa.</summary>
        public int Cantidad { get; private set; }

        /// <summary>Agrega un par de datos (x, y) al final de la lista.</summary>
        /// <param name="x">Valor x del par.</param>
        /// <param name="y">Valor y del par.</param>
        public void Agregar(double x, double y)
        {
            if (double.IsNaN(x) || double.IsNaN(y))
            {
                throw new ArgumentException("Los datos deben ser números reales válidos.");
            }
            NodoPar nuevo = new NodoPar { X = x, Y = y };
            if (Primero == null)
            {
                // Lista vacía: el nuevo nodo es el primero.
                Primero = nuevo;
            }
            else
            {
                // Se recorre hasta el último nodo y se enlaza el nuevo al final.
                NodoPar actual = Primero;
                while (actual.Siguiente != null)
                {
                    actual = actual.Siguiente;
                }
                actual.Siguiente = nuevo;
            }
            Cantidad++;
        }
    }

    /// <summary>Calcula B0, B1, r, r2 y la predicción yk = B0 + B1 * xk.</summary>
    public class RegresionLineal
    {
        /// <summary>Parámetro B0: ordenada al origen de la recta.</summary>
        public double Beta0 { get; private set; }

        /// <summary>Parámetro B1: pendiente de la recta.</summary>
        public double Beta1 { get; private set; }

        /// <summary>Coeficiente de correlación r.</summary>
        public double R { get; private set; }

        /// <summary>Coeficiente de determinación r2 = r * r.</summary>
        public double R2 { get; private set; }

        /// <summary>Número de pares usados en el cálculo.</summary>
        public int N { get; private set; }

        /// <summary>Valida los datos y calcula la regresión.</summary>
        /// <param name="datos">Lista enlazada con los n pares (x, y).</param>
        /// <exception cref="ArgumentException">Lista nula, menos de 2 pares o datos sin variación.</exception>
        public RegresionLineal(ListaPares datos)
        {
            if (datos == null)
            {
                throw new ArgumentException("La lista de datos no puede ser nula.");
            }
            if (datos.Cantidad < 2)
            {
                throw new ArgumentException("Se requieren al menos 2 pares de datos.");
            }
            Calcular(datos);
        }

        /// <summary>Recorre la lista acumulando las sumatorias y aplica las fórmulas de la especificación.</summary>
        private void Calcular(ListaPares datos)
        {
            int n = datos.Cantidad;
            double sumaX = 0, sumaY = 0, sumaXY = 0, sumaX2 = 0, sumaY2 = 0;
            NodoPar actual = datos.Primero;
            while (actual != null)
            {
                sumaX += actual.X;
                sumaY += actual.Y;
                sumaXY += actual.X * actual.Y;
                sumaX2 += actual.X * actual.X;
                sumaY2 += actual.Y * actual.Y;
                actual = actual.Siguiente;
            }
            // Denominadores: n*Sx2 - (Sx)^2 y n*Sy2 - (Sy)^2. Si alguno es cero no hay regresión posible.
            double denomX = n * sumaX2 - sumaX * sumaX;
            double denomY = n * sumaY2 - sumaY * sumaY;
            if (Math.Abs(denomX) < 1e-12 || Math.Abs(denomY) < 1e-12)
            {
                throw new ArgumentException("Los datos no tienen variación: no se puede calcular la regresión.");
            }
            double numerador = n * sumaXY - sumaX * sumaY;
            double raiz = Math.Sqrt(denomX * denomY);
            N = n;
            Beta1 = numerador / denomX;
            Beta0 = (sumaY - Beta1 * sumaX) / n;
            R = numerador / raiz;
            R2 = R * R;
        }

        /// <summary>Calcula la predicción mejorada yk = B0 + B1 * xk.</summary>
        /// <param name="xk">Valor estimado de x.</param>
        public double Predecir(double xk) => Beta0 + Beta1 * xk;
    }

    /// <summary>Ejecuta las pruebas del kit de asignación (Tabla 1, xk = 386) y los casos límite.</summary>
    class Program
    {
        // Datos de la Tabla 1 del kit: tamaño proxy estimado, tamaño real, tamaño planeado y horas reales.
        static readonly double[] TamanoProxy = new double[] { 130, 650, 99, 150, 128, 302, 95, 945, 368, 961 };
        static readonly double[] TamanoReal = new double[] { 186, 699, 132, 272, 291, 331, 199, 1890, 788, 1601 };
        static readonly double[] TamanoPlan = new double[] { 163, 765, 141, 166, 137, 355, 136, 1206, 433, 1130 };
        static readonly double[] HorasReales = new double[] { 15.0, 69.9, 6.5, 22.4, 28.4, 65.9, 19.4, 198.7, 38.8, 138.2 };

        /// <summary>Corre las 4 pruebas del kit y los 3 casos límite de excepciones.</summary>
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Programa 3: regresión lineal y correlación (xk = 386)");
            Ejecutar("CP-01: tamaño proxy estimado vs. tamaño real", TamanoProxy, TamanoReal, 386);
            Ejecutar("CP-02: tamaño proxy estimado vs. horas reales", TamanoProxy, HorasReales, 386);
            Ejecutar("CP-03: tamaño planeado vs. tamaño real", TamanoPlan, TamanoReal, 386);
            Ejecutar("CP-04: tamaño planeado vs. horas reales", TamanoPlan, HorasReales, 386);
            Ejecutar("CP-05: lista vacía (n = 0)", new double[0], new double[0], 386);
            Ejecutar("CP-06: un solo par (n = 1)", new double[] { 5 }, new double[] { 8 }, 386);
            Ejecutar("CP-07: x constantes", new double[] { 5, 5, 5 }, new double[] { 1, 2, 3 }, 386);
        }

        /// <summary>Carga los pares en la lista enlazada, calcula la regresión e imprime los resultados.</summary>
        /// <param name="nombre">Nombre de la prueba.</param>
        /// <param name="x">Valores x.</param>
        /// <param name="y">Valores y.</param>
        /// <param name="xk">Estimación para la que se calcula la predicción yk.</param>
        static void Ejecutar(string nombre, double[] x, double[] y, double xk)
        {
            Console.WriteLine(nombre);
            try
            {
                if (x.Length != y.Length)
                {
                    throw new ArgumentException("Las listas x e y deben tener la misma cantidad de datos.");
                }
                ListaPares lista = new ListaPares();
                for (int i = 0; i < x.Length; i++)
                {
                    lista.Agregar(x[i], y[i]);
                }
                RegresionLineal regresion = new RegresionLineal(lista);
                Console.WriteLine("  n={0}; xk={1}", regresion.N, xk);
                Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "  β0={0:F4}; β1={1:F6}; r={2:F4}; r²={3:F4}; yk={4:F4}", regresion.Beta0, regresion.Beta1, regresion.R, regresion.R2, regresion.Predecir(xk)));
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("  Error en el cálculo: " + ex.Message);
            }
        }
    }
}
