using System;

class Nodo
{
    public int Valor;
    public Nodo Izquierdo;
    public Nodo Derecho;

    public Nodo(int valor)
    {
        Valor = valor;
        Izquierdo = null;
        Derecho = null;
    }
}

class ArbolBST
{
    private Nodo raiz;

    public void Insertar(int valor)
    {
        raiz = InsertarRec(raiz, valor);
    }

    private Nodo InsertarRec(Nodo nodo, int valor)
    {
        if (nodo == null) return new Nodo(valor);

        if (valor < nodo.Valor)
            nodo.Izquierdo = InsertarRec(nodo.Izquierdo, valor);
        else if (valor > nodo.Valor)
            nodo.Derecho = InsertarRec(nodo.Derecho, valor);

        return nodo;
    }

    public bool Buscar(int valor)
    {
        return BuscarRec(raiz, valor);
    }

    private bool BuscarRec(Nodo nodo, int valor)
    {
        if (nodo == null) return false;
        if (valor == nodo.Valor) return true;

        return valor < nodo.Valor
            ? BuscarRec(nodo.Izquierdo, valor)
            : BuscarRec(nodo.Derecho, valor);
    }

    public void Eliminar(int valor)
    {
        raiz = EliminarRec(raiz, valor);
    }

    private Nodo EliminarRec(Nodo nodo, int valor)
    {
        if (nodo == null) return nodo;

        if (valor < nodo.Valor)
            nodo.Izquierdo = EliminarRec(nodo.Izquierdo, valor);
        else if (valor > nodo.Valor)
            nodo.Derecho = EliminarRec(nodo.Derecho, valor);
        else
        {
            if (nodo.Izquierdo == null) return nodo.Derecho;
            if (nodo.Derecho == null) return nodo.Izquierdo;

            Nodo sucesor = MinimoNodo(nodo.Derecho);
            nodo.Valor = sucesor.Valor;
            nodo.Derecho = EliminarRec(nodo.Derecho, sucesor.Valor);
        }

        return nodo;
    }

    private Nodo MinimoNodo(Nodo nodo)
    {
        while (nodo.Izquierdo != null)
            nodo = nodo.Izquierdo;
        return nodo;
    }

    public void Inorden()
    {
        InordenRec(raiz);
        Console.WriteLine();
    }

    private void InordenRec(Nodo nodo)
    {
        if (nodo != null)
        {
            InordenRec(nodo.Izquierdo);
            Console.Write(nodo.Valor + " ");
            InordenRec(nodo.Derecho);
        }
    }

    public void Preorden()
    {
        PreordenRec(raiz);
        Console.WriteLine();
    }

    private void PreordenRec(Nodo nodo)
    {
        if (nodo != null)
        {
            Console.Write(nodo.Valor + " ");
            PreordenRec(nodo.Izquierdo);
            PreordenRec(nodo.Derecho);
        }
    }

    public void Postorden()
    {
        PostordenRec(raiz);
        Console.WriteLine();
    }

    private void PostordenRec(Nodo nodo)
    {
        if (nodo != null)
        {
            PostordenRec(nodo.Izquierdo);
            PostordenRec(nodo.Derecho);
            Console.Write(nodo.Valor + " ");
        }
    }

    public int Minimo()
    {
        Nodo actual = raiz;
        while (actual.Izquierdo != null)
            actual = actual.Izquierdo;
        return actual.Valor;
    }

    public int Maximo()
    {
        Nodo actual = raiz;
        while (actual.Derecho != null)
            actual = actual.Derecho;
        return actual.Valor;
    }

    public int Altura()
    {
        return AlturaRec(raiz);
    }

    private int AlturaRec(Nodo nodo)
    {
        if (nodo == null) return -1;

        return Math.Max(AlturaRec(nodo.Izquierdo), AlturaRec(nodo.Derecho)) + 1;
    }

    public void Limpiar()
    {
        raiz = null;
    }
}

class Program
{
    static void Main()
    {
        ArbolBST arbol = new ArbolBST();
        int opcion;

        do
        {
            Console.WriteLine("\n--- MENU BST ---");
            Console.WriteLine("1. Insertar");
            Console.WriteLine("2. Buscar");
            Console.WriteLine("3. Eliminar");
            Console.WriteLine("4. Inorden");
            Console.WriteLine("5. Preorden");
            Console.WriteLine("6. Postorden");
            Console.WriteLine("7. Minimo");
            Console.WriteLine("8. Maximo");
            Console.WriteLine("9. Altura");
            Console.WriteLine("10. Limpiar");
            Console.WriteLine("0. Salir");

            Console.Write("Opcion: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Valor: ");
                    arbol.Insertar(int.Parse(Console.ReadLine()));
                    break;

                case 2:
                    Console.Write("Buscar: ");
                    Console.WriteLine(arbol.Buscar(int.Parse(Console.ReadLine())) ? "Sí existe" : "No existe");
                    break;

                case 3:
                    Console.Write("Eliminar: ");
                    arbol.Eliminar(int.Parse(Console.ReadLine()));
                    break;

                case 4:
                    arbol.Inorden();
                    break;

                case 5:
                    arbol.Preorden();
                    break;

                case 6:
                    arbol.Postorden();
                    break;

                case 7:
                    Console.WriteLine("Min: " + arbol.Minimo());
                    break;

                case 8:
                    Console.WriteLine("Max: " + arbol.Maximo());
                    break;

                case 9:
                    Console.WriteLine("Altura: " + arbol.Altura());
                    break;

                case 10:
                    arbol.Limpiar();
                    Console.WriteLine("Árbol limpio");
                    break;
            }

        } while (opcion != 0);
    }
}