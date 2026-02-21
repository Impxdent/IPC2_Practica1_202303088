using System;
using System.Runtime.InteropServices;

namespace Biblioteca
{
    //clase principal de almacenamiento de datos
    abstract class MaterialBiblioteca
    {
        protected string titulo;
        protected string autor;
        protected string codigo;
        protected bool prestado;

        public string GetTitulo()
        {
            return titulo;
        }

        public void SetTitulo(string titulo)
        {
            this.titulo = titulo;
        }

        public string GetAutor()
        {
            return autor;
        }

        public void SetAutor(string autor)
        {
            this.autor = autor;
        }

        public string GetCodigo()
        {
            return codigo;
        }

        public void SetCodigo(string codigo)
        {
            this.codigo = codigo;
        }

        public bool GetPrestado()
        {
            return prestado;
        } 

        public void SetPrestado(bool prestado)
        {
            this.prestado = prestado;
        }

        public virtual void Prestar()
        {
            if (prestado)
            {
                Console.WriteLine("Error el material ya fue prestado");
            }
            else
            {
                prestado = true;
                Console.WriteLine("Si se presto el material exitosamente");
            }
        }

        public void Devolver()
        {
            if (!prestado)
            {
                Console.WriteLine("El material no fue prestado");
            }
            else
            {
                prestado = false;
                Console.WriteLine("El material fue devuelto exitosamente");
            }
        }

        public virtual void MostrarInfo()
        {
            Console.WriteLine($"Titulo: {titulo}");
            Console.WriteLine($"Autor: {autor}");
            Console.WriteLine($"Codigo unico: {codigo}");
            Console.WriteLine($"Estado del prestamo: {(prestado ? "Prestado" : "Disponible")}");
        }
    }

    //clase de libro físico (heredada de MaterialBiblioteca)
    class LibroFisico : MaterialBiblioteca 
    {
        private int numeroEjemplar;

        public int GetNumeroEjemplar()
        {
            return numeroEjemplar;
        }

        public void SetNumeroEjemplar(int numeroEjemplar)
        {
            this.numeroEjemplar = numeroEjemplar;
        }

        public override void Prestar()
        {
            base.Prestar();
            if (prestado)
            {
                Console.WriteLine("Se presto por un maximo de 7 dias");
                Console.WriteLine("Tipo: Libro fisico");
            }
        }
    }

    //clase de libro digital (también heredada de MaterialBiblioteca)
    class LibroDigital : MaterialBiblioteca
    {
        private double tamañoArchivo;

        public double GetTamañoArchivo()
        {
            return tamañoArchivo;
        }

        public void SetTamañoArchivo(double tamañoArchivo)
        {
            this.tamañoArchivo = tamañoArchivo;
        }

        public override void Prestar()
        {
            base.Prestar();
            if (prestado)
            {
                Console.WriteLine("Se presto por un maximo de tres dias");
            }
        }

        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine($"Tamaño del archivo: {tamañoArchivo} MB");
            Console.WriteLine("Tipo: Libro digital");
        }
    }

    //clase para mostrar el nodo de la lista
    class NodoMaterial
    {
        public MaterialBiblioteca dato;
        public NodoMaterial siguiente;

        public NodoMaterial(MaterialBiblioteca dato)
        {
            this.dato = dato;
            this.siguiente = null;
        }
    }

    //clase para mostrar la lista en el sistema principal
    class ListaMateriales
    {
        private NodoMaterial primerNodo;

        public ListaMateriales()
        {
            primerNodo = null;
        }

        public void Agregar(MaterialBiblioteca material)
        {
            NodoMaterial nuevo = new NodoMaterial(material);

            if (primerNodo == null)
            {
                primerNodo = nuevo;
            }
            else
            {
                NodoMaterial actual = primerNodo;
                while (actual.siguiente != null)
                {
                    actual = actual.siguiente;
                }
                actual.siguiente = nuevo;
            }
        }

        public MaterialBiblioteca BuscarPorCodigo(string codigo)
        {
            NodoMaterial actual = primerNodo;

            while (actual != null)
            {
                if (actual.dato.GetCodigo() == codigo)
                {
                    return actual.dato;
                }

                actual = actual.siguiente;
            }
            return null;
        }

        public void BuscarPorCodigoYTipo(string codigo, int tipo)
        {
            NodoMaterial actual = primerNodo;
            bool encontrado = false;

            while (actual != null)
            {
                if (actual.dato.GetCodigo() == codigo)
                {
                    if (tipo == 1 && actual.dato is LibroFisico)
                    {
                        actual.dato.MostrarInfo();
                        encontrado = true;
                    }
                    else if (tipo == 2 && actual.dato is LibroDigital)
                    {
                        actual.dato.MostrarInfo();
                        encontrado = true;
                    }
                }

                actual = actual.siguiente;
            }

            if (!encontrado)
            {
                Console.WriteLine("No se encontraron materiales con ese codigo y tipo");
            }
        }


    }
    //clase del sistema principal que se ejecutara en consola
    class Sistema
    {
        static ListaMateriales materiales = new ListaMateriales();

        static void Main(string[] args)
        {
            int opc;

            do
            {
                Console.WriteLine("\n BIENVENIDO A LA BIBLIOTECA UNIVERSITARIA");
                Console.WriteLine("1. Registrar libro fisico");
                Console.WriteLine("2. Registrar libro digital");
                Console.WriteLine("3. Prestar libro");
                Console.WriteLine("4. Devolver libro");
                Console.WriteLine("5. Consultar libros");
                Console.WriteLine("6. Salir del sistema");
                Console.WriteLine("\n Ingrese su opcion: ");
                opc = int.Parse(Console.ReadLine());

                switch (opc)
                {
                    case 1:
                        RegistrarLibroFisico();
                        break;
                    case 2:
                        RegistrarLibroDigital();
                        break;
                    case 3:
                        PrestarLibro();
                        break;
                    case 4: 
                        DevolverLibro();
                        break;
                    case 5: 
                        ConsultarLibro();
                        break;
                    case 6:
                        Console.WriteLine("Saliendo del programa");
                        break;
                }
            }
            while (opc !=6);

            static void RegistrarLibroFisico()
            {
                LibroFisico libro = new LibroFisico();

                Console.WriteLine("\n Ingrese el codigo: ");
                libro.SetCodigo(Console.ReadLine());

                Console.WriteLine("Ingrese el titulo: ");
                libro.SetTitulo(Console.ReadLine());

                Console.WriteLine("Ingrese el autor: ");
                libro.SetAutor(Console.ReadLine());

                Console.WriteLine("Ingrese el numero de ejemplar:");
                libro.SetNumeroEjemplar(int.Parse(Console.ReadLine()));

                libro.SetPrestado(false);

                materiales.Agregar(libro);
                Console.WriteLine("Se agrego exitosamente el libro fisico");
            }

            static void RegistrarLibroDigital()
            {
                LibroDigital libro = new LibroDigital();

                Console.WriteLine("\n Ingrese el codigo: ");
                libro.SetCodigo(Console.ReadLine());

                Console.WriteLine("Ingrese el titulo: ");
                libro.SetTitulo(Console.ReadLine());

                Console.WriteLine("Ingrese el autor: ");
                libro.SetAutor(Console.ReadLine());

                Console.WriteLine("Ingrese el tamaño del archivo:");
                libro.SetTamañoArchivo(double.Parse(Console.ReadLine()));

                libro.SetPrestado(false);

                materiales.Agregar(libro);
                Console.WriteLine("Se agrego exitosamente el libro digital");
            }

            static void PrestarLibro()
            {
                Console.WriteLine("\n Ingrese el codigo del material a prestar: ");
                string codigo = Console.ReadLine();

                MaterialBiblioteca material = materiales.BuscarPorCodigo(codigo);

                if (material != null)
                {
                    material.Prestar();
                }
                else
                {
                    Console.WriteLine("Error, el material no fue encontrado");
                }
            }

            static void DevolverLibro()
            {
                Console.WriteLine("\n Ingrese el codigo del material a devolver: ");
                string codigo = Console.ReadLine();

                MaterialBiblioteca material = materiales.BuscarPorCodigo(codigo);

                if (material != null)
                {
                    material.Devolver();
                }
                else
                {
                    Console.WriteLine("Error, el material no fue encontrado");
                }
            }

            static void ConsultarLibro()
            {
                Console.WriteLine("\n Seleccione el tipo de libro:");
                Console.WriteLine("1. Libro fisico");
                Console.WriteLine("2. Libro digital");
                int tipo = int.Parse(Console.ReadLine());

                Console.WriteLine("Ingrese el codigo del material: ");
                string codigo = Console.ReadLine();

                materiales.BuscarPorCodigoYTipo(codigo, tipo);
            }
        }
    }
}