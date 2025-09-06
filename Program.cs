// See https://aka.ms/new-console-template for more information
using Examen_Castro_L.Context;
using Examen_Castro_L.Models;

List<Futbolista> futbolistas = new();
int siguienteId = 1;


void Menu()
{
    int opcion;
    do
    {
        Console.Clear();
        Console.WriteLine("MENÚ PRINCIPAL");
        Console.WriteLine("1. Crear Futbolista");
        Console.WriteLine("2. Consultar todos los Futbolistas");
        Console.WriteLine("3. Consultar Futbolista por Id");
        Console.WriteLine("4. Modificar Futbolista");
        Console.WriteLine("5. Eliminar Futbolista");
        Console.WriteLine("6. Salir");
        Console.Write("Seleccione una opción: ");
        opcion = int.Parse(Console.ReadLine());

        switch (opcion)
        {
            case 1: Crear(); break;
            case 2: ConsultarTodos(); break;
            case 3: ConsultarPorId(); break;
            case 4: Modificar(); break;
            case 5: Eliminar(); break;
            case 6: Console.WriteLine("Saliendo..."); break;
            default: Console.WriteLine("Opción inválida."); break;
        }

        Console.WriteLine("\nPresione una tecla para continuar...");
        Console.ReadKey();

    } while (opcion != 6);
}

void Crear()
{
    Console.Write("Nombre: ");
    string nombre = Console.ReadLine();

    Console.Write("Posición (Delantero, Mediocampista, Defensa, etc.): ");
    string posicion = Console.ReadLine();

    Console.Write("Edad: ");
    int edad = int.Parse(Console.ReadLine());

    Console.Write("Fecha de nacimiento (yyyy-mm-dd): ");
    DateTime fechaNacimiento = DateTime.Parse(Console.ReadLine());

    Console.Write("Valor de mercado: ");
    decimal valorMercado = decimal.Parse(Console.ReadLine());

    Console.Write("Nacionalidad: ");
    string nacionalidad = Console.ReadLine();

    // Crear el objeto usando el constructor que calcula automáticamente los valores
    var nuevo = new Futbolista(nombre, posicion, edad, fechaNacimiento, valorMercado, nacionalidad);

    // Guardar en la base de datos
    using (var context = new Futbolistacontext())
    {
        context.Futbolistas.Add(nuevo);
        context.SaveChanges();
        Console.WriteLine($"✅ Futbolista guardado con Id: {nuevo.Id}");
    }
}


void ConsultarTodos()
{
    using (var context = new Futbolistacontext())
    {
        var lista = context.Futbolistas.ToList();
        if (lista.Count == 0)
        {
            Console.WriteLine("⚠️ No hay futbolistas registrados.");
            return;
        }

        Console.WriteLine("📋 Lista de Futbolistas:");
        foreach (var f in lista)
        {
            Mostrar(f);
        }
    }
}


void ConsultarPorId()
{
    Console.Write("Ingrese el Id del futbolista: ");
    int id = int.Parse(Console.ReadLine());

    using (var context = new Futbolistacontext())
    {
        var futbolista = context.Futbolistas.Find(id);
        if (futbolista == null)
        {
            Console.WriteLine("❌ Futbolista no encontrado.");
        }
        else
        {
            Mostrar(futbolista);
        }
    }
}


void Modificar()
{
    Console.Write("Ingrese el Id del futbolista a modificar: ");
    int id = int.Parse(Console.ReadLine());

    using (var context = new Futbolistacontext())
    {
        var futbolista = context.Futbolistas.Find(id);
        if (futbolista == null)
        {
            Console.WriteLine("❌ Futbolista no encontrado.");
            return;
        }

        Console.WriteLine("🔧 Deje vacío si no desea modificar el campo.");

        Console.Write($"Nombre actual ({futbolista.Nombre}): ");
        string nombre = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(nombre)) futbolista.Nombre = nombre;

        Console.Write($"Posición actual ({futbolista.Posicion}): ");
        string posicion = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(posicion)) futbolista.Posicion = posicion;

        Console.Write($"Edad actual ({futbolista.Edad}): ");
        string edadStr = Console.ReadLine();
        if (int.TryParse(edadStr, out int edad)) futbolista.Edad = edad;

        Console.Write($"Fecha de nacimiento actual ({futbolista.FechaNacimiento.ToShortDateString()}): ");
        string fechaStr = Console.ReadLine();
        if (DateTime.TryParse(fechaStr, out DateTime fecha)) futbolista.FechaNacimiento = fecha;

        Console.Write($"Valor de mercado actual ({futbolista.ValorMercado}): ");
        string valorStr = Console.ReadLine();
        if (decimal.TryParse(valorStr, out decimal valor)) futbolista.ValorMercado = valor;

        Console.Write($"Nacionalidad actual ({futbolista.Nacionalidad}): ");
        string nacionalidad = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(nacionalidad)) futbolista.Nacionalidad = nacionalidad;

        // Recalcular estadísticas si cambió edad o posición
        futbolista.PartidosJugados = futbolista.Edad < 25 ? 20 : 10;
        futbolista.Goles = futbolista.Posicion.ToLower() == "delantero" ? 15 : 5;
        futbolista.Asistencias = futbolista.Posicion.ToLower() == "mediocampista" ? 8 : 3;

        context.SaveChanges();
        Console.WriteLine("✅ Futbolista modificado correctamente.");
    }
}


void Eliminar()
{
    Console.Write("Ingrese el Id del futbolista a eliminar: ");
    int id = int.Parse(Console.ReadLine());

    using (var context = new Futbolistacontext())
    {
        var futbolista = context.Futbolistas.Find(id);
        if (futbolista == null)
        {
            Console.WriteLine("❌ Futbolista no encontrado.");
            return;
        }

        context.Futbolistas.Remove(futbolista);
        context.SaveChanges();
        Console.WriteLine("🗑️ Futbolista eliminado correctamente.");
    }
}


void Mostrar(Futbolista f)
{
    Console.WriteLine($"Id: {f.Id}, Nombre: {f.Nombre}, Posición: {f.Posicion}, Edad: {f.Edad}, Nacimiento: {f.FechaNacimiento.ToShortDateString()}, Valor: {f.ValorMercado}, Nacionalidad: {f.Nacionalidad}, PJ: {f.PartidosJugados}, Goles: {f.Goles}, Asistencias: {f.Asistencias}");
}


Menu();









