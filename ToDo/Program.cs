using EspacioTareas;
string n;
int numero,i=0, ID=1; 
Random rnd = new Random();
List<Tareas> tareasPend= new List<Tareas>();
Console.WriteLine ("Ingrese la cantidad de tareas: ");
n =Console.ReadLine();


if (int.TryParse(n, out numero))
{
    for (i = 0; i < numero; i++)
{
    Tareas tarea = new Tareas();

    tarea.TareaId = ID;
    Console.WriteLine("Ingrese una descripcion de la tarea " + ID);
    tarea.Descripcion = Console.ReadLine();
    tarea.Duracion = rnd.Next(10, 101);

    tareasPend.Add(tarea);
    ID++;
}
       
    
}

List<Tareas> tareasRealizadas = new List<Tareas>();


Console.WriteLine("Ingrese el ID de la tarea que ya fue realizada, si no hay mas, ingrese 0: ");
string id;
id=Console.ReadLine();
    while(int.TryParse(id, out ID) && ID!=0){
        int indice = -1;
        for(i=0;i<numero; i++)
        {
            if (tareasPend[i].TareaId == ID)
            {
                indice = i;
            }
        }
        if(indice !=-1){
            tareasRealizadas[i].TareaId=ID;
            tareasRealizadas[i].Descripcion=tareasPend[indice].Descripcion;
            tareasRealizadas[i].Duracion=tareasPend[indice].Duracion;
            tareasPend.RemoveAt(indice);
        }
    Console.WriteLine("Ingrese el ID de la tarea que ya fue realizada, si no hay mas, ingrese 0: ");
    id=Console.ReadLine();
    }


Console.WriteLine("Ingrese la descripcion de la tarea que desea buscar: ");
string desc;
desc= Console.ReadLine();
for (i=0; i<numero; i++)
{
    int contador=0;
    if (tareasPend[i].Descripcion == desc)
    {
        Console.WriteLine("ID de la tarea: " + tareasPend[i].TareaId);
        Console.WriteLine("Duracion de la tarea: " + tareasPend[i].Duracion);
        contador=1;
    }
    if (contador == 0)
    {
        Console.WriteLine("No se encontraron coincidencias");
    }
}

