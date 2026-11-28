# PROMPT: Proyecto TiendaWeb (réplica del proyecto del profesor)

Actúa como mi asistente de programación. Mi tarea escolar es reproducir el proyecto que mi profesor construye en 5 videos. Debe quedar IGUAL o MUY SIMILAR a su código. Trabajamos en **VS Code** (no en Visual Studio) sobre Windows. Te adjunto el PDF con las transcripciones y el PDF "Correcciones de los videos". No supongas que viste los videos.

**Prioridad:** si las correcciones contradicen a los videos, ganan las correcciones. Esta especificación ya las incluye.

## Reglas
1. No mejores, no refactorices y no agregues funciones, capas, patrones, ViewModels, validaciones ni librerías que el profesor no use.
2. Usa el código que generan las plantillas y el scaffolding de la versión de .NET elegida en la etapa 0 y modifica solo lo indicado.
3. La transcripción es de voz: tiene errores y no muestra mayúsculas ni símbolos. Esta especificación ya interpreta varios. Lo marcado con [VERIFICAR] es una deducción: coméntalo en el código con `// VERIFICAR EN VIDEO` (usa el tipo de comentario que corresponda al archivo).
4. Si mis capturas muestran que esta especificación interpretó mal un video, gana lo que se ve en el video, salvo en lo que cambian las correcciones. Avísame del cambio.
5. Si ves un error o necesitas un ajuste para compilar o ejecutar, explícalo, haz el cambio mínimo y márcalo con un comentario `AJUSTE`.
6. Trabaja UNA etapa a la vez. Al terminar cada una, muestra los archivos cambiados (ruta y contenido completo), cómo probarla y espera mi "continúa".
7. Los menús de Visual Studio que aparecen en los videos no existen aquí. Usa la terminal integrada de VS Code (PowerShell, Ctrl+ñ) y el CLI `dotnet`. Muestra cada comando y pide mi aprobación antes de ejecutarlo. Si no puedes ejecutarlo, dámelo para que lo haga yo. No escribas a mano lo que genera el scaffolding ni las migraciones.
8. Ejecuta los comandos de la etapa 0 en la carpeta que contendrá el proyecto. Todos los demás, en la carpeta donde está `TiendaWeb.csproj`.
9. Antes de cualquier comando que sobrescriba archivos (`-f`), pídeme guardar una copia o un commit.
10. No cambies configuraciones de seguridad de Windows.

## ETAPA 0: Preparación en VS Code
**Versión de .NET.** Los videos usan **.NET 6**, que ya no tiene soporte de Microsoft desde noviembre de 2024. El error `PendingModelChangesWarning` que citan las correcciones corresponde a EF Core 9 o posterior, así que quien las escribió podría usar una versión más nueva; las correcciones no la indican. Antes de crear nada, ejecuta `dotnet --list-sdks` y pregúntame qué versión pide el profesor. Si no pide otra, usa .NET 6. En los comandos, `<N>` es la versión elegida (6, 8, 9...). El SDK de esa versión debe estar instalado; si falta, dímelo y detente.

**Requisitos:** extensión C# Dev Kit y SQL Server LocalDB. VS Code no instala LocalDB: compruébalo con `sqllocaldb info`. Si falta, se instala aparte (con SQL Server Express).

**Crear el proyecto** (en una carpeta donde todavía no exista `TiendaWeb`):
- Si hay varios SDK instalados, fija el elegido en esa carpeta con `dotnet new globaljson --sdk-version <versión exacta de la lista>`.
- `dotnet new mvc -n TiendaWeb -au Individual -uld -f net<N>.0`
- `-uld` es obligatorio: sin él, las cuentas individuales usan SQLite en lugar de LocalDB.
- No cambies la cadena de conexión generada en `appsettings.json`.
- Pídeme abrir la carpeta `TiendaWeb` en VS Code (Archivo > Abrir carpeta). Confirma que Copilot conserve estas instrucciones y los PDF; si abre un chat nuevo, volveré a adjuntarlos.

**Reglas de versiones:** los paquetes de ASP.NET Core y Entity Framework Core y las herramientas `dotnet-ef` y `dotnet-aspnet-codegenerator` deben ser de la versión mayor `<N>`. La excepción son los 3 paquetes de la etapa 2. Bootstrap y jQuery: los que trae la plantilla.

Para ejecutar: `dotnet run`, y abre la dirección que muestre la terminal. Si el navegador rechaza el certificado local, explícame cómo usar `dotnet dev-certs https --trust`.

**Si Windows bloquea una herramienta** con el mensaje "Una directiva de Control de aplicaciones bloqueó este archivo": detente y avísame. Las correcciones indican cambiar a Desactivado: Seguridad de Windows > Control de aplicaciones y explorador > Configuración de Control inteligente de aplicaciones. Ese cambio lo decido y lo hago yo. Reduce la protección del equipo y, según la captura de las correcciones, no se puede volver a activar sin reinstalar Windows. No lo propongas si no aparece ese error.

## ETAPA 1: Estructura y áreas (video 1)
1. Crear a mano las carpetas `Areas/Admin/Controllers`, `Areas/Admin/Views`, `Areas/Cliente/Controllers` y `Areas/Cliente/Views`. No se necesita el generador de áreas.
2. No crear `Models` ni `Data` dentro de las áreas (en el video se generan y se borran). Los modelos y datos quedan en la raíz y se comparten.
3. Mover `Views/Home` (Index y Privacy) a `Areas/Cliente/Views/Home`.
4. Copiar `_ViewImports.cshtml` y `_ViewStart.cshtml` a `Areas/Admin/Views` y a `Areas/Cliente/Views`.
5. Mover `HomeController.cs` a `Areas/Cliente/Controllers` y borrar la carpeta `Controllers` de la raíz. Conservar `Data`, `Models` y `Views` de la raíz (incluida `Views/Shared`).
6. Agregar `[Area("Cliente")]` sobre la clase `HomeController`.
7. En `Program.cs`, la ruta por defecto queda `pattern: "{area=Cliente}/{controller=Home}/{action=Index}/{id?}"`. Conservar `app.MapRazorPages();`.

Prueba: la página principal abre, y los enlaces Home y Privacy funcionan. Si algún enlace del `_Layout` sale vacío o falla por `asp-area=""`, aplica `asp-area="Cliente"` como AJUSTE (el video no menciona ese cambio).

## ETAPA 2: Modelos, base de datos y CRUD (video 2 + correcciones)
Sigue EXACTAMENTE este orden.

**2.1 Antes de modificar `ApplicationDbContext`:**
- `dotnet tool install -g dotnet-ef --version "<N>.0.*"`
- `dotnet ef database update` (equivale a `Update-Database`; crea las tablas de Identity)
- Si la herramienta ya está instalada con otra versión, avísame antes de cambiarla. Esto vale para todas las herramientas globales.

No continúes hasta que termine bien.

**2.2 Paquetes:**
- Si falta, `dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design --version "<N>.0.*"`
- Las correcciones piden actualizar estos 3 a su versión estable más reciente:
  - `dotnet add package NuGet.Packaging`
  - `dotnet add package NuGet.Protocol`
  - `dotnet add package System.Security.Cryptography.Pkcs`
- Luego `dotnet build`. Si la versión más reciente no es compatible con `net<N>.0` o causa errores, no uses versiones preliminares ni cambies el framework por tu cuenta: muéstrame el error y propón la versión estable compatible más alta como `AJUSTE`.

**2.3 Modelos en PascalCase** (así deben quedar ANTES de cualquier migración).

`Models/Estilo.cs`, con `using System.ComponentModel.DataAnnotations;`, namespace `TiendaWeb.Models`:
- `[Key] public int Id`
- `public string Nombre` con `[Required(ErrorMessage = "Ingresa el Nombre del Estilo")]` y `[Display(Name = "Nombre Estilo")]`

En `Data/ApplicationDbContext.cs` agregar `public DbSet<Estilo> Estilos { get; set; }` y `using TiendaWeb.Models;`.
- `dotnet ef migrations add CreacionEstilos`
- `dotnet ef database update`

`Models/Cerveza.cs`, con `System.ComponentModel.DataAnnotations` y `System.ComponentModel.DataAnnotations.Schema`:
- `[Key] public int Id`
- `public string Nombre`: Required "Ingresa el Nombre de la Cerveza", Display "Nombre Cerveza"
- `public double Alcohol`: Required "Ingresa el % de Alcohol", Display "% de Alcohol"
- `public int IdEstilo`: solo `[Display(Name = "Estilo")]`
- `public Estilo? Estilo`: `[ForeignKey("IdEstilo")]`
- `public double Precio`: Required "Ingresa el Precio de la Cerveza", Display "Precio Cerveza"

Nota: la imagen de las correcciones muestra `precio` en minúscula, pero su texto exige PascalCase. Usamos `Precio`.

Agregar `public DbSet<Cerveza> Cervezas { get; set; }`.
- `dotnet ef migrations add CreacionCerveza`
- `dotnet ef database update`

Las propiedades llevan `{ get; set; }`. Los nombres de los `DbSet` en PascalCase son una deducción a partir de la corrección.

**2.4 Controladores y vistas.** NO uses el asistente que aparece en el video. Usa estos comandos:
- `dotnet tool install -g dotnet-aspnet-codegenerator --version "<N>.0.*"` (las correcciones no fijan versión; se fija para que coincida con el proyecto)
- `dotnet aspnet-codegenerator controller -name EstilosController -m Estilo -dc ApplicationDbContext -outDir Areas\Admin\Controllers --useDefaultLayout --referenceScriptLibraries -f`
- `dotnet aspnet-codegenerator controller -name CervezasController -m Cerveza -dc ApplicationDbContext -outDir Areas\Admin\Controllers --useDefaultLayout --referenceScriptLibraries -f`

Ejecuta cada generador solo en esta etapa: repetirlo con `-f` después borraría los cambios de las etapas siguientes.

Después comprueba: los controladores están en `Areas/Admin/Controllers`; las vistas, en `Areas/Admin/Views/Estilos` y `Areas/Admin/Views/Cervezas`; ambos controladores tienen `[Area("Admin")]`; la lista desplegable muestra el nombre del estilo. Si algo difiere, muéstramelo y aplica el cambio mínimo como `AJUSTE`.

Prueba: en `/Admin/Estilos` y `/Admin/Cervezas` funcionan crear, ver, editar y borrar.

## ETAPA 3: Subida de imágenes (video 3)
1. En `Cerveza`, después de `Precio`: `public string? UrlImagen { get; set; }` con `[Display(Name = "Imagen")]`. El `?` debe estar puesto ANTES de crear la migración.
2. `dotnet ef migrations add CervezaUrlImagen`. Comprobar que la columna tenga `nullable: true`. Si no, NO edites la migración a mano como en el video: antes de aplicarla usa `dotnet ef migrations remove`, corrige el modelo y créala de nuevo. Luego `dotnet ef database update`.
3. Crear las carpetas `wwwroot/imagenes/cervezas`.
4. En `Create.cshtml` y `Edit.cshtml` de Cervezas, agregar `enctype="multipart/form-data"` al formulario. Antes del botón, copiar el bloque del campo `Precio` y adaptarlo a `UrlImagen`: label, `<input type="file" asp-for="UrlImagen" class="form-control" id="subidaArchivo" />` [VERIFICAR el id] y span de validación.
5. SOLO en `Edit.cshtml`, debajo, un div con la misma clase de grupo de formulario y `<img src="/@Model.UrlImagen" width="100%" />`. En Create no va: no hay un modelo cargado y el profesor tuvo que quitar esa parte.
6. En `Details.cshtml`, agregar el `dt` con el DisplayNameFor de `UrlImagen` y un `dd` con `<img src="/@Model.UrlImagen" width="50%" />`.
7. En `CervezasController`, agregar `private readonly IWebHostEnvironment _host;`, recibir `IWebHostEnvironment hostEnvironment` en el constructor y asignarlo.
8. En los métodos POST `Create` y `Edit`, el `[Bind]` debe incluir `Id,Nombre,Alcohol,IdEstilo,Precio,UrlImagen`.

**Create (POST)**, dentro de `if (ModelState.IsValid)` y antes de guardar:
- `string rutaPrincipal = _host.WebRootPath;`
- `var archivos = HttpContext.Request.Form.Files;`
- `if (archivos.Count > 0)`:
  - `string nombreArchivo = Guid.NewGuid().ToString();`
  - `var subidas = Path.Combine(rutaPrincipal, "imagenes/cervezas");`
  - `var extension = Path.GetExtension(archivos[0].FileName);`
  - dentro de un `using`, crear `fileStream` como `new FileStream(Path.Combine(subidas, nombreArchivo + extension), FileMode.Create)` y copiar con `archivos[0].CopyTo(fileStream);`
  - `cerveza.UrlImagen = "imagenes/cervezas/" + nombreArchivo + extension;`
- Después del `if`, se conserva el guardado generado.
- Importante: es `nombreArchivo + extension` (concatenar), no dos argumentos separados de `Path.Combine`. El profesor corrigió ese error.

**Edit (POST)**, dentro del `try` y antes de `_context.Update(cerveza)`:
- Obtener `rutaPrincipal` y `archivos` igual que en Create.
- `if (archivos.Count > 0)`:
  - `var cervezaBD = await _context.Cervezas.FindAsync(id);` [VERIFICAR nombre de variable]
  - `if (cervezaBD != null && cervezaBD.UrlImagen != null)`: calcular `rutaImagenActual` con `Path.Combine(rutaPrincipal, cervezaBD.UrlImagen)` y, si `System.IO.File.Exists(rutaImagenActual)`, borrarla con `System.IO.File.Delete`.
  - FUERA de ese `if` interno, pero dentro de `if (archivos.Count > 0)`: `_context.Entry(cervezaBD).State = EntityState.Detached;` (el profesor corrige su ubicación en el video 4).
  - Subir el archivo nuevo y asignar `cerveza.UrlImagen` igual que en Create.
- Se conserva el resto del código generado.

Prueba: crear una cerveza con imagen, ver detalles y reemplazar la imagen al editar.

## ETAPA 4: Bootstrap y página principal (video 4)
`Areas/Cliente/Controllers/HomeController.cs`:
- Conservar el logger y Privacy/Error. Agregar `private readonly ApplicationDbContext _contexto;`, inyectado en el constructor.
- Usings: `TiendaWeb.Data` y `Microsoft.EntityFrameworkCore`.
- `Index`: `async Task<IActionResult>`, consulta `_contexto.Cervezas.Include(c => c.Estilo)` y envía a la vista el resultado de `await ...ToListAsync()`.
- `Detalles(int? id)` [VERIFICAR tipo]: asíncrono, con `Include` del estilo y `FirstOrDefaultAsync(c => c.Id == id)`; envía `cerveza` a la vista.

`Areas/Cliente/Views/Home/Index.cshtml`:
- Arriba: `@model IEnumerable<TiendaWeb.Models.Cerveza>`
- Reemplazar el contenido de bienvenida por el carrusel "con indicadores" de la documentación de Bootstrap 5, con solo **2 slides**, 2 indicadores y botones anterior/siguiente. Conservar los id del ejemplo, imágenes `d-block w-100`.
- Las imágenes van en `wwwroot/imagenes/slider/`. La segunda se menciona como "artesanal". Los nombres y extensiones exactos son [VERIFICAR]: pídemelos. El profesor dice en el video 4 que él enviará esas dos imágenes a los alumnos.
- Debajo, un `container` con una `row` que contiene un div `col-12 d-flex justify-content-center` con `<h1>Últimas cervezas</h1>`. La clase exacta de centrado es [VERIFICAR].
- Otra `row`: `@if (Model.Count() > 0)` y dentro `@foreach (var cerveza in Model.OrderByDescending(c => c.Id))`. [VERIFICAR: el profesor dice "de mayor a menor"; confirmar si usa OrderBy u OrderByDescending.]
- Cada cerveza va en un div `col-sm-12 col-md-3` con una Card de Bootstrap [VERIFICAR: se deduce que es el ejemplo con imagen, título, lista y enlaces]:
  - imagen `src="/@cerveza.UrlImagen"`
  - título `@cerveza.Nombre`
  - sin el párrafo de texto de ejemplo
  - tres renglones: `@Html.DisplayNameFor(model => cerveza.IdEstilo): @cerveza.Estilo.Nombre`, y lo equivalente para `Alcohol` y `Precio`
  - un solo enlace "Detalles" con `asp-controller="Home" asp-action="Detalles" asp-route-id="@cerveza.Id"`

Vista `Detalles.cshtml` en `Areas/Cliente/Views/Home`: generarla con `dotnet aspnet-codegenerator view Detalles Details -m Cerveza -dc ApplicationDbContext -outDir Areas\Cliente\Views\Home --useDefaultLayout`. Quitar el enlace Edit y mostrar la imagen igual que en el Details de Admin.

Prueba: carrusel, tarjetas y página de detalles. Probar en pantalla ancha y angosta.

## ETAPA 5: Roles y autorización (video 5 + correcciones)
El texto del video 5 en el PDF no tiene marcas de tiempo e incluye bloques de código. Úsalos como referencia.

1. Generar las páginas de Identity por terminal. La configuración de las correcciones es: layout `~/Views/Shared/_Layout.cshtml`, "Reemplazar todos los archivos" marcado, contexto `ApplicationDbContext` y SQL Server. Su diálogo no muestra selección de páginas, así que no limites la generación a `Register` (no uses `--files`).
   - Primero pídeme una copia o commit.
   - Ejecuta `dotnet aspnet-codegenerator identity --help` para confirmar las opciones de la versión instalada.
   - Comando base: `dotnet aspnet-codegenerator identity -dc TiendaWeb.Data.ApplicationDbContext --layout "~/Views/Shared/_Layout.cshtml" -f`
   - Usa SQL Server. Si la ayuda muestra una opción de proveedor, selecciona `sqlserver`; nunca SQLite.
   - Después revisa que `ApplicationDbContext` conserve `Estilos` y `Cervezas`, que la cadena de conexión no haya cambiado y que `_Layout` esté intacto.
2. En `Areas/Identity/Pages/Account/Register.cshtml.cs`: agregar `private readonly RoleManager<IdentityRole> _roleManager;`, recibirlo en el constructor y asignarlo.
3. En `OnPostAsync`, después de crear el usuario con éxito (dentro de `if (result.Succeeded)`):
   - `if (!await _roleManager.RoleExistsAsync("Admin")) { await _roleManager.CreateAsync(new IdentityRole("Admin")); }`
   - `await _userManager.AddToRoleAsync(user, "Admin");`
4. En `Program.cs`: `AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true).AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>();`. Revisa que el scaffolding no haya duplicado el registro de Identity o del contexto.
5. Agregar `[Authorize(Roles = "Admin")]` a `CervezasController` y `EstilosController`, con `using Microsoft.AspNetCore.Authorization;`.
6. En `Views/Shared/_Layout.cshtml`, dentro de la barra de navegación, agregar un dropdown de Bootstrap 5 llamado "Catálogo" con "Estilos" y "Cervezas" (`asp-area="Admin"`, su `asp-controller` y `asp-action="Index"`). Envolver TODO el dropdown en `@if (User.IsInRole("Admin"))`.

Que todo usuario registrado sea Admin es una simplificación del profesor para la tarea. Consérvala.

Prueba: sin sesión no aparece Catálogo y las URL de Admin llevan al Login. Registrar un usuario nuevo, confirmar la cuenta con el enlace de desarrollo, iniciar sesión y comprobar el menú y los CRUD. Al cerrar sesión, el menú desaparece.

## Comportamientos que NO debes corregir sin preguntarme
- Al editar una cerveza sin elegir una imagen nueva, el código descrito puede dejar `UrlImagen` vacío.
- La transcripción no menciona borrar el archivo de imagen al eliminar una cerveza.

## Al final
Entrega una lista de comprobación de las correcciones (paquetes, orden de la base de datos, PascalCase, comandos de scaffolding, `UrlImagen` nullable e Identity). Además, entrega una tabla por etapa: requisito, archivo, estado (hecho / falta) y todos los [VERIFICAR] pendientes. No digas que algo funciona si no se ha compilado y probado.

Empieza SOLO con la ETAPA 0. Pregúntame la versión de .NET y espera mi respuesta.
