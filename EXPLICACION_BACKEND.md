# Explicación del Backend — Proyecto `RestApi`

Guía organizada exactamente por la estructura de carpetas del **Explorador de Soluciones**, pensada para acompañar capturas de pantalla en una exposición universitaria.

---

## 1. Resumen general de la arquitectura

El backend está construido con **ASP.NET Core Minimal APIs (.NET 10)** siguiendo una **arquitectura en 4 capas** (`Entidades`, `Datos`, `Negocio` y `Web`) conectadas mediante Inyección de Dependencias. La persistencia utiliza **SQL Server** de forma híbrida mediante **Entity Framework Core** (`RestauranteContext`) y consultas parametrizadas con **ADO.NET**, mientras que la seguridad se gestiona con tokens **JWT** y políticas de roles (`Administrador`, `Mesero`, `Cocina` y `Cliente`). De este modo, cada carpeta tiene una única responsabilidad clara y desacoplada.

---

## 2. Capa `Entidades/`

Representa el modelo de dominio del sistema: contiene únicamente las clases que reflejan las tablas de la base de datos, constantes de roles y los DTOs (*records*) usados para recibir peticiones y devolver respuestas limpias, sin lógica de negocio.

- **`AuthDtos.cs`**: Define los *records* `LoginRequest`, `RegistroClienteRequest` y `LoginRespuesta` (token, fecha de expiración y datos públicos del usuario).
- **`Categoria.cs`**: Entidad que representa una categoría del menú (`Id` y `Nombre`).
- **`DetallesPedido.cs`**: Define la clase `DetallePedido` (`Id`, `PedidoId`, `PlatoId`, `Cantidad` y `PrecioUnitario` registrado al momento de pedir).
- **`Mesa.cs`**: Entidad que modela una mesa física del restaurante (`Id`, `Numero` y `Capacidad`).
- **`Pedido.cs`**: Entidad principal del pedido (`Id`, `MesaId`, `Fecha`, `Estado`, referencia a `Mesa` y lista de `Detalles`).
- **`PedidoDto.cs`**: Define los *records* `PedidoActivoDto`, `ItemPedidoRequest` y `CrearPedidoRequest` para crear y listar pedidos sin exponer toda la entidad.
- **`Plato.cs`**: Entidad del menú (`Id`, `Nombre`, `Descripcion`, `Precio`, `CategoriaId`, `Disponible`, `Imagen` y el nombre de `Categoria` para mostrar).
- **`Producto.cs`**: Entidad básica de prueba inicial (`Id`, `Nombre`, `Precio` y `Stock`).
- **`ReporteDtos.cs`**: Define los *records* `PlatoVendidoDto`, `EstadoConteoDto` y `ReporteDiaDto` para estructurar las métricas del reporte diario.
- **`Roles.cs`**: Clase estática con las constantes de los 4 roles (`Administrador`, `Mesero`, `Cocina`, `Cliente`) y el arreglo `Todos`.
- **`Usuario.cs`**: Entidad de usuario del sistema (`Id`, `Nombre`, `Correo`, `PasswordHash`, `Rol` y `Activo`).
- **`UsuarioDtos.cs`**: Define los *records* `RegistroUsuario`, `UsuarioDto` (omite el `PasswordHash`), `ActualizarUsuarioRequest` y `CambiarEstadoUsuarioRequest`.

---

## 3. Capa `Datos/`

Implementa el **patrón Repositorio** junto a **`RestauranteContext`** (EF Core) y es la única capa autorizada para comunicarse con SQL Server. Gracias a las interfaces (`I...Repositorio`), la capa de negocio trabaja desacoplada de la tecnología de acceso a datos (EF Core o ADO.NET).

- **`RestauranteContext.cs`**: `DbContext` de Entity Framework Core que mapea las tablas, configura precisiones decimales, relaciones (`Pedido`–`DetallePedido`) y un filtro global para ocultar platos no disponibles.
- **`ICategoriaRepositorio.cs`**: Interfaz que define las operaciones CRUD de categorías y el conteo de platos asociados.
- **`CategoriaRepositorio.cs`**: Implementa `ICategoriaRepositorio` usando ADO.NET (`SqlConnection`) con comandos SQL parametrizados.
- **`IPlatoRepositorio.cs`**: Interfaz que declara la consulta, creación, actualización y borrado lógico de platos.
- **`PlatoRepositorio.cs`**: Implementa `IPlatoRepositorio` con ADO.NET (`SqlConnection`), haciendo `JOIN` con `Categorias` y desactivando platos (`Disponible = 0`) en lugar de borrarlos.
- **`IMesaRepositorio.cs`**: Interfaz para listar, buscar, validar números únicos y administrar mesas.
- **`MesaRepositorio.cs`**: Implementa `IMesaRepositorio` utilizando Entity Framework Core (`RestauranteContext`).
- **`IPedidoRepositorio.cs`**: Interfaz para obtener pedidos activos, buscar por ID, registrar nuevos pedidos y guardar cambios.
- **`PedidoRepositorio.cs`**: Implementa `IPedidoRepositorio` con EF Core cargando `Mesa` y `Detalles` mediante `Include`.
- **`IReporteRepositorio.cs`**: Interfaz que define la obtención de métricas diarias por fecha (`ObtenerReporteDiaAsync`).
- **`ReporteRepositorio.cs`**: Implementa `IReporteRepositorio` con EF Core (`GroupBy`, `Join`, `IgnoreQueryFilters`) para calcular conteos por estado, total vendido, ticket promedio y top 5 de platos.
- **`IUsuarioRepositorio.cs`**: Interfaz para listar usuarios, buscar por ID o correo activo, comprobar correos duplicados, agregar y actualizar.
- **`UsuarioRepositorio.cs`**: Implementa `IUsuarioRepositorio` usando Entity Framework Core (`RestauranteContext`).
- **`ProductoRepositorio.cs`**: Repositorio temporal en memoria con una lista estática de productos de prueba.

---

## 4. Capa `Negocio/`

Concentra toda la **lógica de negocio y las validaciones** antes de tocar la base de datos. Los servicios reciben los datos desde `Web/`, verifican reglas (formatos, unicidad, disponibilidad, permisos de estado), lanzan excepciones semánticas si algo falla y coordinan uno o varios repositorios.

- **`AuthServicio.cs`**: Valida credenciales en el login usando BCrypt, registra nuevos clientes asignándoles el rol `Cliente` y retorna el token JWT junto al usuario.
- **`TokenServicio.cs`**: Construye y firma los tokens JWT con HMAC-SHA256 incluyendo los *claims* del usuario (`sub`, `name`, `email`, `role`) y su tiempo de expiración.
- **`UsuarioServicio.cs`**: Valida nombre, correo único, contraseña mínima de 8 caracteres y rol válido; cifra contraseñas con BCrypt y convierte entidades a `UsuarioDto`.
- **`CategoriaServicio.cs`**: Valida que el nombre no esté vacío ni supere 50 caracteres e impide eliminar categorías que aún tengan platos disponibles (error 409).
- **`PlatoServicio.cs`**: Valida nombre, precio positivo y existencia de la categoría antes de guardar, y gestiona la lectura, edición y borrado lógico de platos.
- **`MesaServicio.cs`**: Valida número positivo, capacidad entre 1 y 20 personas, número de mesa único y bloquea el borrado si la mesa tiene pedidos asociados (error 409).
- **`PedidoServicio.cs`**: Valida mesa, disponibilidad de platos y cantidades para crear pedidos en estado `"Pendiente"`, calcula totales y controla el avance secuencial (`Pendiente` → `Confirmado` → `EnPreparacion` → `Listo` → `Entregado`).
- **`ReporteServicio.cs`**: Valida el formato de fecha `AAAA-MM-DD` (usando la fecha actual si no se envía) y solicita el resumen diario a `IReporteRepositorio`.
- **`ProductoServicio.cs`**: Servicio temporal de ejemplo que filtra productos con stock disponible y valida que el ID buscado sea mayor que cero.

---

## 5. Capa `Web/`

Define los **endpoints REST** agrupados por recurso mediante `MapGroup` y se encarga únicamente de recibir peticiones HTTP, aplicar autorización por roles, invocar al servicio correspondiente y devolver respuestas uniformes mediante el manejador centralizado de errores.

- **`Respuesta.cs`**: Centraliza el manejo de excepciones (`Respuesta.Manejar`) traduciendo `ArgumentException` a **400**, `KeyNotFoundException` a **404**, `InvalidOperationException` a **409** y errores inesperados a **500**.
- **`AuthEndpoints.cs`**: Grupo `/auth` para login, auto-registro de clientes (públicos), registro de personal (`SoloAdmin`) y `/auth/yo` para consultar los datos del token actual.
- **`UsuarioEndpoints.cs`**: Grupo `/usuarios` (solo `SoloAdmin`) para listar, crear, editar usuarios y activar o desactivar cuentas (`PATCH /{id}/estado`).
- **`PlatoEndpoints.cs`**: Grupo `/platos` con consulta pública del menú y operaciones de creación, edición y borrado lógico restringidas a `SoloAdmin`.
- **`CategoriaEndpoints.cs`**: Grupo `/categorias` con lectura pública (incluyendo `/{id}/platos`) y CRUD administrativo protegido con `SoloAdmin`.
- **`MesaEndpoints.cs`**: Grupo `/mesas` con listado para usuarios autenticados, CRUD para `SoloAdmin` y generación de códigos QR en PNG (`/{id}/qr`) usando `QRCoder`.
- **`PedidoEndpoints.cs`**: Grupo `/pedidos` que permite crear pedidos a cualquier usuario autenticado y restringe la consulta de activos y avance de estado a la política `Personal`.
- **`ReporteEndpoints.cs`**: Grupo `/reportes` (solo `SoloAdmin`) que expone `GET /reportes/dia` para consultar las métricas de ventas de una fecha.

---

## 6. Archivos raíz (`Program.cs`, `appsettings.json`)

Contienen el arranque de la aplicación, el cableado de dependencias, la configuración de seguridad y los parámetros externos del entorno:

- **`Program.cs`**: Carga variables de entorno desde `.env` si existe, registra repositorios y servicios en el contenedor de Inyección de Dependencias (`AddScoped`), conecta `RestauranteContext` a SQL Server, configura la validación de tokens **JWT**, define las políticas de autorización por roles (`SoloAdmin`, `Personal`, `Mesero`, `Cocina`), habilita **CORS** (`"Angular"` para `http://localhost:4200`), activa los middlewares de autenticación/autorización, define los endpoints temporales `/productos` y mapea todos los grupos de rutas de `Web/`.
- **`appsettings.json`**: Almacena la cadena de conexión a SQL Server (`ConnectionStrings:Restaurante`), los parámetros del token JWT (`Key`, `Issuer`, `Audience` y `MinutosExpiracion`: 480 min) y la URL base del menú (`App:UrlMenu`) que se incrusta en los códigos QR de las mesas.
