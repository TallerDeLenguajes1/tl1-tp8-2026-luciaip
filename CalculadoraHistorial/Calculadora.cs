namespace EspacioCalculadora;
using EspacioOperaciones;

public class Calculadora
{
    private double dato = 0;
    private List<Operacion> historial = new List<Operacion>();
    public void Sumar (double termino){
        Operacion op = new Operacion(dato, termino,TipoOperacion.Suma);
        dato = dato + termino;
        historial.Add(op);

    }
    public void Restar (double termino)
    {
        Operacion op = new Operacion(dato, termino, TipoOperacion.Resta);
        dato = dato - termino;
        historial.Add(op);
    }
    public void Multiplicar (double termino)
    {
        Operacion op = new Operacion(dato, termino,TipoOperacion.Multiplicacion);
        dato = dato * termino; 
        historial.Add(op);
    }
    public void Dividir (double termino)
    {
        Operacion op = new Operacion(dato, termino, TipoOperacion.Division);
        dato = dato / termino;
        historial.Add(op);
    }
    public void Limpiar()
    {
        Operacion op = new Operacion(dato, 0, TipoOperacion.Limpiar);
        dato = 0;
        historial.Add(op);
    }
    public double Resultado
    {
        get => dato;
        
    }



public void mostrarHistorial()
    {
        Console.WriteLine ("El historial de la calculadora es:  ");
        int longitud=historial.Count, i;
        for (i=0; i<longitud; i++)
        {
            //Console.WriteLine("Calculo "+i+ " : "+historial[i].Resultadoh);
            Console.WriteLine("Ticket " + i + ": Operación=" + historial[i].tipoop + 
                      " | Resultado=" + historial[i].Resultadoh);
        }
    }
}