using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", async () =>
{
    ConcurrentBag<string> resultados = new ConcurrentBag<string>();

    List<Task> tareas = new List<Task>();

    for (int i = 1; i <= 10; i++)
    {
        int numero = i;

        tareas.Add(Task.Run(async () =>
        {
            await Task.Delay(1000);

            int cuadrado = numero * numero;

            resultados.Add(
                $"Número: {numero} | Cuadrado: {cuadrado} | Thread: {Environment.CurrentManagedThreadId}"
            );
        }));
    }

    await Task.WhenAll(tareas);

    return string.Join("<br>", resultados);
});

app.Run();