using System.ComponentModel;
using System.Dynamic;

namespace EspacioOperaciones;
public class Operacion
{
    private double resultadoAnterior;
    private double nuevoValor;
    private TipoOperacion operacion;
    public Operacion(double anterior, double nuevo,TipoOperacion oper)
    {
        resultadoAnterior=anterior;
        nuevoValor=nuevo;
        operacion=oper;
    }
    public TipoOperacion tipoop
    {
        get=>operacion;
    }
    public double Resultadoanterior
    {
        get=> resultadoAnterior;
        set => resultadoAnterior= value;

    }

    public double NuevoValor
    {
        get=>nuevoValor;
        set=> nuevoValor=value;
    }

    public double Resultadoh
    {
        get{
            switch (operacion)
            {
                case TipoOperacion.Suma:
                    return resultadoAnterior+nuevoValor;

                case TipoOperacion.Resta:
                    return resultadoAnterior-nuevoValor;
                case TipoOperacion.Division:
                    return resultadoAnterior/nuevoValor;
                case TipoOperacion.Multiplicacion:
                    return resultadoAnterior*nuevoValor;
                case TipoOperacion.Limpiar:
                    return 0;
                default:
                    return -66666666666666;
            }
        }
    }

}
public enum TipoOperacion
    {
        Suma,
        Resta,
        Multiplicacion,
        Division,
        Limpiar //borrar el resultado 
    }
