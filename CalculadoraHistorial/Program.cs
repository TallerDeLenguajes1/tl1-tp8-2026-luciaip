using EspacioCalculadora;
using EspacioOperaciones;

Calculadora calc = new Calculadora();
Console.WriteLine("Ingrese el tipo de operacion que desea realizar segun el menu: \n 1: Suma  \n 2: Resta \n 3: Multiplicacion \n 4: Division \n 0: Fin  ");
string? op= Console.ReadLine();
int operacion;
int.TryParse(op, out operacion);
while (operacion!=0)
{   
    if ( int.TryParse(op, out operacion) && operacion<=4 && operacion>=1){
        Console.WriteLine("Ingrese el numero con el que desea operar: \n ");
        string? numero_a = Console.ReadLine ();
        double a;
        if (double.TryParse(numero_a, out a)){
            switch (operacion)
            {
                case 1: 
                    calc.Sumar(a);
                break;
                case 2: 
                    calc.Restar(a);
                break;
                case 3:
                    calc.Multiplicar(a);
                break;
                case 4: 
                    calc.Dividir(a);
                break;
                case 5: 
                    calc.Limpiar();
                break;
            }
            
            Console.WriteLine("El resultado es: " +calc.Resultado);
            
        }
    }
    Console.WriteLine("Ingrese el tipo de operacion que desea realizar segun el menu: \n 1: Suma  \n 2: Resta \n 3: Multiplicacion \n 4: Division \n 5: Limpiar \n 0: Fin  ");
    op= Console.ReadLine();
    int.TryParse(op, out operacion);
}    
calc.mostrarHistorial();
