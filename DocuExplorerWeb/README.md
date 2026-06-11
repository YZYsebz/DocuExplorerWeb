# DocuExplorerWeb

Aplicación web ASP.NET Core MVC para administrar documentos TXT, PDF y DOCX mediante operaciones CRUD completas, almacenamiento físico controlado y persistencia en SQL Server.

## Tecnologías

- C# y ASP.NET Core MVC sobre `net8.0`
- Entity Framework Core 8.0.13
- SQL Server 2022 o SQL Server LocalDB
- Razor Views, Bootstrap 5, HTML, CSS y JavaScript
- Autenticación por cookie con usuarios y roles propios
- BCrypt para contraseñas y SHA-256 para archivos

## Requisitos

- .NET SDK 8 o posterior con runtime .NET 8
- SQL Server 2022, SQL Express o LocalDB
- Visual Studio 2022 o Visual Studio Code

## Configuración

La conexión predeterminada usa LocalDB:

```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=DocuExplorerDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

Para otro servidor, edite `ConnectionStrings:DefaultConnection` en `appsettings.json`.

La sección `FileStorage` configura la carpeta, tamaño máximo y extensiones:

```json
"FileStorage": {
  "BasePath": "Storage/Documents",
  "MaxFileSizeMB": 20,
  "AllowedExtensions": [ ".txt", ".pdf", ".docx" ]
}
```

La validación final de extensiones y MIME type también consulta `TiposDocumento` en SQL Server.

## Crear la base de datos

Desde la carpeta `DocuExplorerWeb`:

```powershell
dotnet tool restore
dotnet restore
dotnet tool run dotnet-ef database update
```

La aplicación también ejecuta migraciones pendientes y el seed idempotente al iniciar.

Alternativamente, ejecute en SQL Server Management Studio:

1. `Database/01_CreateDatabase.sql`
2. `Database/02_SeedData.sql`
3. `Database/03_TestQueries.sql` para consultas de demostración

## Ejecutar

```powershell
dotnet run
```

Abra la URL indicada en la consola.

Usuario inicial:

- Correo: `admin@docuexplorer.local`
- Contraseña: `Admin123*`
- Rol: `Administrador`

La contraseña se almacena como hash BCrypt, nunca como texto plano.

## Módulos

- **Inicio:** métricas, documentos recientes y últimas acciones.
- **Explorador:** carpetas laterales, documentos y acciones visibles.
- **Documentos:** alta con archivo, detalle, edición, eliminación lógica, descarga y búsqueda avanzada.
- **Carpetas:** CRUD jerárquico con prevención de duplicados y ciclos.
- **Etiquetas:** CRUD y relación muchos a muchos con documentos.
- **Tipos de documento:** catálogo de extensiones y MIME types.
- **Estados:** catálogo de estados de documento.
- **Papelera:** listado y restauración de documentos eliminados.
- **Historial:** auditoría filtrable por usuario, acción, fecha y documento.
- **Autenticación:** cookie protegida; los módulos requieren sesión.

## Probar el CRUD

1. Inicie sesión.
2. Cree una carpeta y una etiqueta.
3. Entre a **Nuevo documento** y cargue un TXT, PDF o DOCX.
4. Revise el detalle: nombre original, nombre físico único, ruta, tamaño y SHA-256.
5. Edite título, descripción, carpeta, etiquetas o estado.
6. Elimine el documento y confirme que aparece en Papelera.
7. Restáurelo y compruebe su regreso al explorador.
8. Consulte Historial para verificar cada operación en SQL Server.
9. Ejecute `Database/03_TestQueries.sql` para demostrar las relaciones.

## Reglas implementadas

- Título y carpeta obligatorios; archivo obligatorio al crear.
- Archivo no vacío, tamaño máximo configurable, extensión y MIME validados.
- Tipo de archivo activo y registrado en base de datos.
- Título único entre documentos activos de una misma carpeta.
- Nombre de carpeta único dentro de su carpeta padre.
- Prevención de autorreferencias y ciclos de carpetas.
- Bloqueo de eliminación de carpetas con contenido activo.
- Etiquetas únicas y bloqueo de eliminación cuando están en uso.
- Extensiones de tipos únicas y siempre iniciadas con punto.
- Eliminación lógica de documentos, carpetas y etiquetas.
- `DeleteBehavior.Restrict`, índices, claves foráneas y restricciones `CHECK`.
- Rutas construidas por el servidor, nombres físicos GUID y protección contra path traversal.

## Normalización a Tercera Forma Normal

El modelo está normalizado a 3FN:

- Roles, tipos, estados y acciones están en catálogos independientes.
- `Usuarios` referencia `Roles`.
- `Documentos` referencia carpeta, tipo, estado y usuario mediante claves foráneas.
- Los metadatos físicos están separados en `DocumentoArchivos`.
- Las etiquetas no se guardan como texto en `Documentos`.
- La relación documento-etiqueta usa `DocumentoEtiquetas` con clave primaria compuesta.
- Cada columna describe únicamente la entidad identificada por la clave primaria de su tabla.

## Cómo este proyecto cumple con la rúbrica

| Criterio | Cómo se cumple |
|---|---|
| Alta / Crear | Formularios para documentos, carpetas, etiquetas, tipos y estados; inserciones reales con EF Core. |
| Baja / Eliminar | Confirmaciones, validaciones referenciales y eliminación lógica visible en Papelera. |
| Búsqueda / Leer | Listados, detalles, explorador, filtros simples y búsqueda avanzada combinable. |
| Modificación / Actualizar | Formularios Edit con validación y actualización de relaciones muchos a muchos. |
| Interfaz de usuario | Layout Bootstrap 5, sidebar, dashboard, tablas, tarjetas, mensajes y validaciones. |
| Conexión con base de datos | `ApplicationDbContext`, SQL Server real, migración `InitialCreate` y scripts SQL. |
| Integridad referencial | PK, FK, índices únicos, restricciones `CHECK` y comportamientos de borrado controlados. |
| Normalización 3FN | Catálogos separados, archivo separado y tabla puente `DocumentoEtiquetas`. |

## Estructura relevante

- `Controllers/`: acciones MVC delgadas.
- `Services/`: reglas de negocio, archivos, historial y operaciones CRUD.
- `Data/`: DbContext e inicializador.
- `Models/`: entidades relacionales.
- `ViewModels/`: formularios y filtros complejos.
- `Views/`: interfaz Razor.
- `Migrations/`: migración EF Core inicial.
- `Database/`: esquema, seed y consultas de prueba.
- `Storage/Documents/`: archivos físicos con nombre único.
