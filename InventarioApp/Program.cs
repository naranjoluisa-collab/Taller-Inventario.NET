// See https://aka.ms/new-console-template for more information
using System.Reflection;

Console.WriteLine("Hello, World!");

//1. La version de Sistema Operativo donde esta corriendo el programa
string sistemaOperativo = Environment.OSVersion.ToString();
Console.WriteLine($"Sistema Operativo: {sistemaOperativo}");

//2. El nombre del desarrollador del programa
String autor = "Luisa";
Console.WriteLine($"Desarrollado por: {autor}");

//3. La version registrada en el manifiesto del programa
var version = Assembly.GetExecutingAssembly().GetName().Version;
Console.WriteLine($"Version Registrada: {version}");

//4. La funcion principal del programa.
String funcionPrincipal = "Control de Inventario";
Console.WriteLine($"Funcion Principal: {funcionPrincipal}");

//5. Los modulos que va a incluir el programa.]
string modulos = "Autenticacion, Inventario, Reportes, Facturacion";
Console.WriteLine($"Modulos incluidos: {modulos}");

//6. El total de Endpoints que aproximadamente tendra la API del programa
int totalEndpoints = 25;
Console.WriteLine($"Total de Endpoints: {totalEndpoints}");

//========USUARIO=========//

//1. El nombre completo del usuario
string nombreUsuario = "Juan Perez";
Console.WriteLine($"Nombre del Usuario: {nombreUsuario}");

//2. La edad del Usuario
int edadUsuario = 30;
Console.WriteLine($"Edad del Usuario: {edadUsuario}");

//3. Su genero (expresado en M o F)
Console.Write("¿Cuál es tu genero? (M/F): ");
string genero = Console.ReadLine() ?? "";
Console.WriteLine($"Tu Genero es: {genero}");

//4. Su estado civil (si es falso o verdadero que sea Soltero)
Console.Write("¿Estás solter@ o casad@? (Soltero/Casado): ");
string estadoCivilTexto = Console.ReadLine() ?? "";
bool esCasado = estadoCivilTexto.Equals("Casado", StringComparison.OrdinalIgnoreCase);
Console.WriteLine($"Estado civil: {estadoCivilTexto} -> Es Casado = {esCasado}");

//El código declara la constante IVA, una variable con var y una con tipo explícito.
const double IVA = 0.19;
Console.WriteLine($"IVA aplicado: {IVA}");

/* ===== PREGUNTAS DE REFLEXION =====
1. ¿Cuál es la diferencia entre dotnet build y dotnet run?
   dotnet build solo compila el proyecto y genera los binarios en bin/,
   sin ejecutarlo. 
   dotnet run compila (si hay cambios) y ejecuta el programa inmediatamente,
   mostrando la salida en consola.

2. ¿Por qué es seguro eliminar bin/ y obj/, y qué archivo configurar
   antes de compartir el proyecto?
   Son carpetas generadas automaticamente por el compilador (binarios y
   archivos temporales de compilacion); dotnet las regenera con
   dotnet build o dotnet run, asi que no contienen codigo fuente propio.
   Antes de compartir el proyecto se debe revisar/configurar el archivo
   .gitignore para excluir bin/, obj/ y otros archivos temporales del
   control de versiones.
*/