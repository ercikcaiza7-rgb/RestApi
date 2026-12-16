# Restaurante ITQ – Backend API (.NET Minimal APIs)

API RESTful desarrollada en **.NET** bajo una arquitectura limpia en **4 capas** (`Entidades`, `Datos`, `Negocio`, `Web`) para la gestión integral de pedidos, catálogo gastronómico, mesas con código QR, usuarios por roles y reportes diarios de ventas.

## Enlace en Producción
* **API desplegada (MonsterASP.NET):** `https://runasp.net`
* **Frontend asociado (Netlify):** `https://netlify.app`

## Tecnologías Utilizadas
* **.NET 8 / C#** (Minimal APIs)
* **Entity Framework Core** y **ADO.NET** (consultas optimizadas para reportes)
* **SQL Server** (Base de datos relacional)
* **JWT (JSON Web Tokens)** para autenticación y autorización basada en roles (`Cliente`, `Mesero`, `Cocina`, `Administrador`)
* **BCrypt.Net** para hash seguro de contraseñas
* **QRCoder** para generación dinámica de códigos QR por mesa

## Estructura del Proyecto
* `Entidades/`: Modelos de dominio (`Usuario`, `Plato`, `Categoria`, `Mesa`, `Pedido`, `DetallePedido`) y DTOs (`Records`).
* `Datos/`: Contexto `RestauranteContext`, interfaces y repositorios (`UsuarioRepositorio`, `PlatoRepositorio`, `CategoriaRepositorio`, `MesaRepositorio`, `PedidoRepositorio`, `ReporteRepositorio`).
* `Negocio/`: Servicios con reglas de negocio, validaciones y máquina de estados de pedidos.
* `Web/` (o `Endpoints/`): Definición de rutas REST, políticas de autorización y manejo centralizado de errores.

## Cómo Ejecutar el Proyecto Localmente
1. Clonar el repositorio:
   ```bash
   git clone https://github.com
   cd RestApi
   ```
2. Ejecutar el script de base de datos (`RestauranteITQ.sql`) en tu instancia local de **SQL Server**.
3. Configurar la cadena de conexión y parámetros en `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=TU_SERVIDOR_LOCAL;Database=RestauranteITQ;Trusted_Connection=True;TrustServerCertificate=True;"
     },
     "Jwt": {
       "Key": "TU_CLAVE_SECRETA_MINIMO_32_CARACTERES",
       "Issuer": "RestauranteITQ",
       "Audience": "RestauranteITQClientes"
     },
     "UrlMenu": "http://localhost:4200/carta"
   }
   ```
4. Restaurar dependencias y ejecutar la API:
   ```bash
   dotnet restore
   dotnet run
   ```
5. La API iniciará en `https://localhost:7xxx` / `http://localhost:5xxx`.

## Credenciales de Prueba (Administrador)
* **Correo:** `erick.caiza@itq.edu.ec` *
* **Contraseña:** `Erick1727@` *
## Credenciales de Prueba (Mesero)
* **Correo:** `ana@itq.ec` *
* **Contraseña:** `Erick1727@` *
## Credenciales de Prueba (Cocina)
* **Correo:** `cocina@itq.edu.ec` *
* **Contraseña:** `Erick1727@` *

