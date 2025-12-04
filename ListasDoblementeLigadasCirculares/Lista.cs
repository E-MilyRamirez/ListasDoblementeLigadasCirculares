using System;

namespace ListasDoblementeLigadasCirculares
{
    internal class Lista
    {
        private Nodo _nodoInicial;

        public Lista()
        {
            _nodoInicial = new Nodo();

            _nodoInicial.Siguiente = _nodoInicial;
            _nodoInicial.Anterior = _nodoInicial;
        }

        public void Agregar(string valor)
        {
            Nodo nuevoNodo = new Nodo(valor);
            Nodo ultimo = _nodoInicial.Anterior!;

            nuevoNodo.Siguiente = _nodoInicial;
            nuevoNodo.Anterior = ultimo;

            ultimo.Siguiente = nuevoNodo;
            _nodoInicial.Anterior = nuevoNodo;
        }

        public string ObtenerDatos()
        {
            string datos = "";
            Nodo actual = _nodoInicial.Siguiente!;

            while (actual != _nodoInicial)
            {
                datos += actual.Valor + Environment.NewLine;
                actual = actual.Siguiente!;
            }

            return datos;
        }

        public Nodo? Buscar(string dato)
        {
            Nodo actual = _nodoInicial.Siguiente!;

            while (actual != _nodoInicial)
            {
                if (actual.Valor == dato)
                    return actual;

                actual = actual.Siguiente!;
            }

            return null;
        }

        private Nodo? BuscarAnterior(string dato)
        {
            Nodo actual = _nodoInicial;

            while (actual.Siguiente != _nodoInicial)
            {
                if (actual.Siguiente!.Valor == dato)
                    return actual;

                actual = actual.Siguiente!;
            }

            return null;
        }

        public bool Eliminar(string dato)
        {
            Nodo? nodoAnterior = BuscarAnterior(dato);

            if (nodoAnterior != null)
            {
                Nodo nodoEliminar = nodoAnterior.Siguiente!;

                nodoAnterior.Siguiente = nodoEliminar.Siguiente;
                nodoEliminar.Siguiente!.Anterior = nodoAnterior;

                nodoEliminar.Siguiente = null;
                nodoEliminar.Anterior = null;

                return true;
            }

            return false;
        }

        public string ObtenerDatosReversa()
        {
            string datos = string.Empty;

            //Comenzamos desde el último nodo no el inicial
            Nodo nodoActual = _nodoInicial.Anterior!;

            while (nodoActual != _nodoInicial)
            {
                datos += nodoActual.Valor + Environment.NewLine;
                nodoActual = nodoActual.Anterior!;
            }

            return datos;
        }
    }
}