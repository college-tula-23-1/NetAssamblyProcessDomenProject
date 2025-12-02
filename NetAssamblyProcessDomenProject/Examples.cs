using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace NetAssamblyProcessDomenProject
{
    static class Examples
    {
        static public void ProcessExample()
        {
            var process = Process.GetCurrentProcess();
            Console.WriteLine($"Id: {process.Id}");
            Console.WriteLine($"Process Name: {process.ProcessName}");
            Console.WriteLine($"Memory: {process.PagedMemorySize64}");
            Console.WriteLine($"Virtual Memory: {process.VirtualMemorySize64}");
            Console.WriteLine();

            //foreach(var p in Process.GetProcesses())
            //    Console.WriteLine($"Id: {p.Id}, Name: {p.ProcessName}");

            //Process[] vsProcesses = Process.GetProcessesByName("devenv");
            //foreach (var p in vsProcesses)
            //    Console.WriteLine($"Id: {p.Id}, Name: {p.ProcessName}");

            //Process.Start(@"calc.exe");

            var npProcess = Process.GetProcessesByName("notepad");
            npProcess[0].Kill();
        }

        static public void DomainExample()
        {
            AppDomain domain = AppDomain.CurrentDomain;

            Console.WriteLine($"Name: {domain.FriendlyName}");
            Console.WriteLine($"Current Directory: {domain.BaseDirectory}");
            Console.WriteLine();

            Assembly[] assemblies = domain.GetAssemblies();
            foreach (Assembly assembly in assemblies)
                Console.WriteLine(assembly.GetName().Name);
        }

        static public void AssamblyLoadExample()
        {
            AppDomain domain = AppDomain.CurrentDomain;

            Assembly[] assemblies = domain.GetAssemblies();
            foreach (Assembly assembly in assemblies)
                Console.WriteLine(assembly.GetName().Name);
            Console.WriteLine();

            Assembly assamblyLib = Assembly.LoadFrom("MyLib.dll");

            assemblies = domain.GetAssemblies();
            foreach (Assembly assembly in assemblies)
                Console.WriteLine(assembly.GetName().Name);
            Console.WriteLine();

            Console.WriteLine($"Assambly info: {assamblyLib.FullName}");

            Type[] types = assamblyLib.GetTypes();
            foreach (Type type in types)
                Console.WriteLine($"\t{type.Name}");
        }
    }
}
