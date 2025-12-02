using System.Reflection;
using System.Runtime.Loader;

ShowAssemblies();
LibExample();

GC.Collect();
GC.WaitForPendingFinalizers();

ShowAssemblies();

void ShowAssemblies()
{
    Console.WriteLine("Assemblies in current domain:");
    foreach(var assembly in AppDomain.CurrentDomain.GetAssemblies())
        Console.WriteLine($"\t{assembly.GetName().Name}");
}

void LibExample()
{
    var context = new AssemblyLoadContext("Person", true);
    context.Unloading += Context_Unloading;

    var libPath = Path.Combine(Directory.GetCurrentDirectory(), "MyLib.dll");
    Assembly libAssambly = context.LoadFromAssemblyPath(libPath);

    var personType = libAssambly.GetType("MyLib.Person");
    if(personType is not null)
    {
        var sayHelloMethod
            = personType.GetMethod("SayHello",
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
        sayHelloMethod?.Invoke(null, null);
    }

    ShowAssemblies();
    context.Unload();
}

void Context_Unloading(AssemblyLoadContext obj)
{
    Console.WriteLine("Library uploaded");
}


