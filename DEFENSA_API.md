# Defensa técnica — API Veterinaria "Tramana"

> Documento de apoyo para exponer y defender el proyecto de punta a punta.
> Está pensado para una exposición de 18 a 20 minutos, con guion, fundamentos,
> flujos, demo, preguntas probables del tribunal y conclusiones.

---

## Cómo usar este documento

1. Las secciones 0 a 3 son la **apertura**: qué es el sistema, qué problema
   resuelve y qué se propuso.
2. Las secciones 4 a 7 son el **núcleo técnico**: arquitectura, seguridad,
   datos y patrón de capas.
3. Las secciones 8 a 10 son la **defensa funcional**: módulos, flujos y la
   integración con Mercado Pago.
4. Las secciones 11 a 13 son la **defensa crítica**: decisiones, demo,
   limitaciones y trabajo futuro.
5. Las secciones 14 a 16 son el **cierre**: preguntas del tribunal, conclusiones
   y anexos.

Los textos entre comillas y en cursiva son sugerencias para decir en voz alta.
No hace falta memorizarlos: marcan la idea fuerza de cada bloque.

---

## Pitch de 1 minuto (para abrir o para responder "contame el proyecto")

> *"Tramana es un sistema de gestión para una veterinaria. Tiene una API REST
> en .NET 10 y una web en Blazor Server. La API centraliza clientes, mascotas,
> turnos, consultas, recetas, vacunación, inventario, compras, ventas y pagos.
> La web consume esa API y separa la experiencia del negocio. La seguridad se
> basa en JWT para la API, cookies HttpOnly para la web y autorización por
> roles. El flujo más importante es el checkout: el cliente paga el carrito
> completo con Mercado Pago; cuando el pago se aprueba, el sistema crea la
> venta, descuenta stock y vacía el carrito. Lo hace con idempotencia y una
> transacción Serializable para no duplicar ventas ni vender stock inexistente.
> El proyecto compila sin errores, la migración de pagos está aplicada y el
> circuito deja evidencia en la base."*

---

## 0. Ficha técnica

| Ítem | Detalle |
|---|---|
| Nombre del sistema | Tramana — gestión veterinaria y tienda |
| Tipo de solución | API REST + aplicación web |
| Backend | ASP.NET Core, .NET 10, C# |
| Frontend | Blazor Server, .NET 10 |
| Base de datos | MySQL 9.7 |
| ORM | Entity Framework Core 10 / MySql.EntityFrameworkCore |
| Autenticación API | JWT Bearer, HMAC-SHA256 |
| Autenticación Web | Cookie de sesión (HttpOnly, Secure, SameSite=Lax) |
| Integraciones | Mercado Pago Orders API, UploadThing |
| Documentación | OpenAPI/Swagger referenciado (no expuesto aún) |
| Entidades | 29 |
| Controladores | 30 |
| Servicios | 32 |
| Repositorios | 30 |
| DTOs | 103 archivos |
| Migraciones aplicadas | 9 |
| Roles | Cliente, Empleado, Recepcionista, Veterinario, Administrador |

**Idea fuerza para abrir:**

> *"Tramana no es solo una API de datos: es un sistema de gestión veterinaria
> que integra la historia clínica, la agenda, el inventario, la venta de
> productos y el cobro real con Mercado Pago, con una separación estricta entre
> la aplicación web y la API."*

---

## 1. Guion de exposición (20 minutos)

Reparto en tres partes, alineado con las 18 diapositivas de
`DEFENSA_API_DIAPOSITIVAS.pptx`:

| Minutos | Parte | Bloques | Diapositivas |
|---|---|---|---|
| 0:00–6:45 | **Parte 1** | Apertura, problema, herramientas, arquitectura y capas | 1 a 6 |
| 6:45–12:20 | **Parte 2** | Seguridad, roles, modelo de datos, login, turno y carrito | 7 a 11 |
| 12:20–18:30 | **Parte 3** | Checkout, estados, webhook, demo, límites y cierre | 12 a 18 |
| 18:30–20:00 | **Preguntas** | Tribunal | — |

## 1.1 Guion slide por slide

Esta es la versión para tener al lado mientras pasás las diapositivas. Cada
frase está pensada para decirse, no para leerse textualmente. En la columna
**Quién**, 1, 2 y 3 son los tres expositores. Las notas del orador del PPTX
repiten este mismo guion.

| # | Diapositiva | Tiempo | Quién | Qué decís |
|---|---|---|---|---|
| 1 | Portada | 0:00–0:35 | 1 | “Buenos días. Somos [N1], [N2] y [N3]. Les presentamos Tramana, la API de gestión para una veterinaria. En 20 minutos: introducción y arquitectura, seguridad y flujos, pago y cierre.” |
| 2 | Tres partes | 0:35–1:10 | 1 | “La Parte 1 responde qué es, con qué está hecho y cómo está construido. La Parte 2 entra en seguridad y operaciones. La Parte 3 cierra con el pago, la demo y las conclusiones.” |
| 3 | Una sola fuente de verdad | 1:10–2:20 | 1 | “Antes, la historia clínica, el stock y la caja vivían separados. Hoy una API concentra las reglas, la web solo presenta y la base es la única fuente de verdad.” |
| 4 | Herramientas | 2:20–3:30 | 1 | “Usamos .NET 10 y ASP.NET Core; EF Core con MySQL; JWT HS256 y PBKDF2; Blazor Server; Mercado Pago en UYU y sandbox; y secretos en .env.” |
| 5 | Arquitectura | 3:30–5:00 | 1 | “La web consume la API por HTTPS. La API pasa por servicios y repositorios hasta MySQL. La web nunca toca la base, y Mercado Pago se integra del lado de la API.” |
| 6 | Capas | 5:00–6:20 | 1 | “Controller recibe HTTP y extrae la identidad; Service aplica las reglas; Repository persiste; DTO define el contrato. El IdCliente sale del token, no del formulario.” |
| — | **Transición P1 → P2** | 6:20–6:45 | 1 | “Con eso tienen el mapa: qué es, con qué está hecho y cómo está construido. Ahora [N2] les muestra cómo protegemos el sistema y cómo fluyen las operaciones.” |
| 7 | No confiar en el cliente | 6:45–8:05 | 2 | “Tres pilares: autenticación con JWT HS256, autorización con cinco roles e identidad desde el claim. Si un cliente pide algo ajeno, recibe 404, no 403.” |
| 8 | Quién puede hacer qué | 8:05–8:45 | 2 | “El Cliente solo accede a lo propio; la Recepcionista lleva agenda, ventas y pagos; el Veterinario, la clínica; el Administrador, todo. El permiso está en el endpoint.” |
| 9 | 29 entidades, tres dominios | 8:45–9:25 | 2 | “29 entidades en tres dominios: 16 clínicas, 12 comerciales y 1 de seguridad. Las claves foráneas sostienen la integridad y hay 9 migraciones aplicadas.” |
| 10 | Login y turno | 9:25–10:45 | 2 | “Login: verificamos el hash, emitimos el JWT y la web lo guarda en una cookie HttpOnly. Turno: mascota propia, fecha futura y sin solapamiento; si se ocupa, 409.” |
| 11 | Carrito | 10:45–11:50 | 2 | “El carrito se obtiene del token, valida stock y usa el precio de la base. El pago no ocurre por producto: ocurre una sola vez, en el checkout.” |
| — | **Transición P2 → P3** | 11:50–12:20 | 2 | “Hasta acá el cliente eligió, reservó y llenó el carrito. Falta lo más importante: cobrar, y que la venta exista solo si el pago se aprueba. [N3] les muestra cómo lo resolvimos.” |
| 12 | Checkout | 12:20–13:30 | 3 | “La API arma un snapshot, guarda el pago en Pendiente y crea la orden en UYU. Al volver, la web sincroniza el estado real.” |
| 13 | Un pago, una venta | 13:30–14:15 | 3 | “Solo Pagado crea la venta. Si el pago ya tiene IdVenta, no se duplica; el índice único y la transacción Serializable cierran la puerta.” |
| 14 | Webhook y stock | 14:15–15:05 | 3 | “El webhook es la segunda red: valida HMAC y consulta la orden real. Si el pago se aprueba sin stock, queda Pagado, sin venta y con resolución manual.” |
| 15 | Demo | 15:05–16:55 | 3 | “Demo: login, dos productos, pago test en UYU y, en la base, el pago con su IdVenta, la venta y el stock descontado.” |
| 16 | Tres decisiones | 16:55–17:35 | 3 | “Snapshot antes de pagar, pago antes que venta y transacción Serializable. En los bordes, 404 en vez de 403 y DTOs en vez de entidades.” |
| 17 | Deuda y próximos pasos | 17:35–18:15 | 3 | “Deuda: endpoint legado sin pago, webhook sin secreto, sin tests ni CI. Próximo: cerrar el legado, tests, refresh tokens, rate limiting y monitoreo.” |
| 18 | Cierre | 18:15–18:30 | 3 | “Muchas gracias. Quedamos a disposición para las preguntas del tribunal.” |

**Consejo de exposición:** no leer el código. Mostrar una sola vez el flujo de
pago y una sola vez la matriz de roles. El resto se defiende con decisiones y
consecuencias.

---

## 2. Apertura

**Texto sugerido:**

> *"Buenos días. Voy a presentar Tramana, una solución para una veterinaria que
> necesitaba dejar de tener la información repartida entre planillas y
> sistemas aislados. La solución tiene dos piezas: una API REST en .NET 10 que
> concentra las reglas del negocio y una aplicación web en Blazor Server que
> consume esa API. La API cubre la gestión de clientes, mascotas, turnos,
> consultas, recetas, vacunación, inventario, compras a proveedores, ventas y
> pagos. El cierre del circuito es el checkout: el cliente paga el carrito
> completo con Mercado Pago y, recién cuando el pago se aprueba, el sistema
> registra la venta, descuenta stock y vacía el carrito."*

**Por qué esta apertura funciona:** en 40 segundos dice qué es, para quién es,
qué tecnología usa y cuál es el flujo más valioso. No empieza por el código.

---

## 3. Problema, alcance y objetivos

### 3.1 Contexto

Una veterinaria maneja, al mismo tiempo:

- Datos de clientes y sus mascotas.
- Turnos y consultas.
- Recetas, vacunas y servicios.
- Productos, stock y compras a proveedores.
- Ventas de mostrador y ventas online.
- Cobros.

Cuando cada área vive en un archivo o en un sistema distinto, aparecen tres
problemas: **datos duplicados**, **stock desactualizado** y **falta de
trazabilidad del dinero**.

### 3.2 Problema

> *"El problema no era solo 'tener una página web'. Era tener una única fuente
> de verdad para la operación clínica y comercial, y que el pago online no
> fuera un botón decorativo: tenía que generar una venta real, descontar stock
> y poder auditarse."*

### 3.3 Objetivos

**Objetivo general:** construir una API REST que centralice la operación de la
veterinaria y exponga los datos a una aplicación web, con seguridad por roles
y un circuito de pago online confiable.

**Objetivos específicos:**

1. Modelar el dominio clínico y comercial en una base relacional.
2. Exponer operaciones CRUD y operaciones de negocio mediante endpoints REST.
3. Separar la identidad y los permisos por rol.
4. Implementar el carrito y el checkout del cliente.
5. Integrar Mercado Pago en el **checkout final**, no en cada producto.
6. Registrar la venta y descontar stock solo cuando el pago se aprueba.
7. Dejar trazabilidad del pago y de la venta para auditoría.

### 3.4 Alcance

**Incluido:**

- Gestión de usuarios, clientes, empleados, cargos y veterinarios.
- Mascotas, turnos, consultas, recetas, vacunas y servicios.
- Productos, categorías, proveedores y compras.
- Carrito, ventas, favoritos, gastos y reseñas.
- Pago del carrito con Mercado Pago.
- Portal del cliente: sus mascotas, sus turnos, sus recetas y sus pagos.

**Fuera del alcance de esta entrega:**

- Facturación electrónica.
- Envío automático de correos.
- Devoluciones automáticas.
- Aplicación móvil nativa.
- Multi-sucursal y multi-moneda.

**Frase para el tribunal:**

> *"El alcance lo defino por el flujo completo: un cliente puede registrarse,
> cargar su mascota, pedir un turno, comprar un producto y pagarlo. Lo que no
> está es la facturación fiscal y la logística de envío."*

---

## 4. Arquitectura

### 4.1 Vista general

```text
┌──────────────────────────────┐
│        Navegador             │
│  Cookie de sesión (HttpOnly) │
└──────────────┬───────────────┘
               │ HTTPS
               ▼
┌──────────────────────────────┐
│   VeterinariaWeb (Blazor)    │
│  - Páginas y componentes     │
│  - Cookie de autenticación   │
│  - HttpClient autenticado    │
└──────────────┬───────────────┘
               │ HTTP + Bearer JWT
               ▼
┌──────────────────────────────┐
│   VeterinariaAPI (.NET 10)   │
│  Controllers                 │
│      ↓                       │
│  Services (reglas de negocio)│
│      ↓                       │
│  Repositories (EF Core)      │
│      ↓                       │
│  MySQL 9.7                   │
│                              │
│  Servicios externos:         │
│  - Mercado Pago Orders API   │
│  - UploadThing               │
└──────────────────────────────┘
```

### 4.2 Por qué API y Web separadas

1. **Reutilización:** la misma API puede alimentar una futura app móvil o un
   panel administrativo distinto.
2. **Seguridad:** el navegador nunca recibe el token JWT en texto accesible;
   la web lo guarda dentro de una cookie HttpOnly y lo adjunta del lado del
   servidor.
3. **Separación de responsabilidades:** la web se ocupa de la experiencia de
   usuario; la API, de las reglas y los datos.
4. **Despliegue independiente:** se puede escalar o actualizar una pieza sin
   recompilar la otra.
5. **Pruebas:** la API se puede probar con Postman, curl o pruebas automáticas
   sin levantar la interfaz.

**Aclaración importante:**

> *"La web es Blazor Server: la comunicación con la API ocurre entre servidores,
> no desde el navegador. Por eso hoy no hace falta CORS. Si mañana aparece una
> SPA o una app móvil que llame directo a la API, ahí sí habría que configurar
> CORS y un esquema de tokens para clientes públicos."*

### 4.3 Capas y responsabilidades

| Capa | Responsabilidad | Ejemplo |
|---|---|---|
| Controllers | Recibir HTTP, validar identidad, devolver códigos correctos | `PagosController`, `CarritoController` |
| Services | Reglas de negocio y orquestación | `PagoService`, `ClienteSaludService` |
| Repositories | Consultas EF Core, transacciones, persistencia | `PagoRepository`, `TurnoRepository` |
| Models | Entidades mapeadas a tablas | `Pago`, `Venta`, `Producto` |
| DTOs | Contratos de entrada y salida | `PagoResponseDTO`, `TurnoCreateDTO` |
| Data | `DbContext` y configuración del modelo | `VeterinariaContext` |

**Regla de oro:**

> *"El controlador no sabe de SQL; el repositorio no sabe de HTTP. El servicio
> es el único que conoce la regla de negocio completa."*

### 4.4 Pipeline HTTP

En `Program.cs`, el orden es:

1. `UseHttpsRedirection()` — fuerza HTTPS.
2. `UseAuthentication()` — valida el JWT y construye el `ClaimsPrincipal`.
3. `UseAuthorization()` — aplica `[Authorize]` y los roles.
4. `MapControllers()` — enruta a los controladores.

**Detalle que suele preguntar el tribunal:** el orden importa. Si se invierte
autenticación y autorización, los `[Authorize]` no ven la identidad y todo
devuelve 401.

### 4.5 Inyección de dependencias

- `AddDbContext<VeterinariaContext>` con MySQL.
- Repositorios y servicios registrados como `Scoped`: una instancia por
  request, que es lo correcto para un `DbContext`.
- `AddHttpClient<MercadoPagoService>()` y `AddHttpClient<UploadthingService>()`
  para clientes HTTP tipados, con manejo correcto de sockets.
- Configuración desde `.env` mediante `DotNetEnv.Env.Load()`.

**Frase:**

> *"La inyección de dependencias no es decorativa: permite reemplazar un
> repositorio por un doble de prueba y evita que los servicios construyan sus
> propias dependencias."*

---

## 5. Seguridad

### 5.1 Autenticación

La API usa **JWT Bearer** con firma simétrica **HMAC-SHA256**.

En `Program.cs` se valida:

- Firma (`ValidateIssuerSigningKey`).
- Emisor (`ValidIssuer`).
- Audiencia (`ValidAudience`).
- Expiración (`ValidateLifetime`).
- Tolerancia de reloj: 30 segundos.

El token se emite en `UsuarioService.Login` y contiene:

| Claim | Uso |
|---|---|
| `NameIdentifier` | Id del usuario |
| `Name` | Nombre de usuario |
| `Role` | Rol del usuario |
| `IdCliente` | Vínculo con el cliente (si existe) |
| `IdEmpleado` | Vínculo con el empleado (si existe) |

**Duración:** 60 minutos por defecto, configurable con
`Jwt:ExpirationMinutes`.

### 5.2 Autorización

La mayoría de los controladores tienen `[Authorize]` a nivel de clase. Luego,
cada acción restringe por rol:

```csharp
[Authorize(Roles = "Recepcionista, Administrador")]
```

Los únicos endpoints anónimos son:

- `POST api/Usuario/Login`.
- `POST api/Usuario/registro`.
- `GET api/Producto/publico` y `GET api/Producto/publico/{id}`.
- `GET api/Resena/publicas`.
- `POST api/Pagos/webhook` (protegido por firma HMAC, no por JWT).

### 5.3 Matriz de roles (resumen)

| Capacidad | Cliente | Empleado | Recepcionista | Veterinario | Administrador |
|---|:---:|:---:|:---:|:---:|:---:|
| Ver su perfil | ✔ | ✔ | ✔ | ✔ | ✔ |
| Gestionar clientes | — | ✔ | ✔ | — | ✔ |
| Ver/gestionar mascotas propias | ✔ | — | — | — | — |
| Ver todas las mascotas | — | — | ✔ | ✔ | ✔ |
| Pedir/cancelar sus turnos | ✔ | — | — | — | — |
| Ver la agenda | — | — | ✔ | ✔ | ✔ |
| Crear/confirmar turnos | — | — | ✔ | — | ✔ |
| Ver historia clínica | ✔ (propias) | — | ✔ | ✔ | ✔ |
| Registrar consultas | — | — | ✔ | ✔ | ✔ |
| Crear recetas / vacunación | — | — | — | ✔ | ✔ |
| Ver catálogo público | ✔ | ✔ | ✔ | ✔ | ✔ |
| Gestionar productos | — | — | ✔ | — | ✔ |
| Comprar y pagar su carrito | ✔ | — | — | — | — |
| Ver todas las ventas | — | — | ✔ | — | ✔ |
| Ver todos los pagos | — | — | ✔ | — | ✔ |
| Gestionar usuarios | — | — | ✔ | — | ✔ |
| Cambiar roles | — | — | — | — | ✔ |

> Matices: el Cliente ve solo su propia historia clínica. La Recepcionista
> puede crear y editar usuarios, pero no cambiar roles ni eliminar. La
> eliminación de ventas y usuarios queda reservada al Administrador.

> La tabla es un resumen funcional. El permiso exacto se define endpoint por
> endpoint con `[Authorize(Roles = "...")]`.

### 5.4 Contraseñas

Se usa `PasswordHasher<Usuario>` de ASP.NET Core Identity:

- Algoritmo PBKDF2 con salt.
- Hash almacenado en `Usuario.PasswordHash`.
- El hash **nunca** se devuelve en un DTO de respuesta.
- En el login se usa `VerifyHashedPassword`.

**Frase:**

> *"La contraseña no se cifra: se hashea. No hay forma de recuperar la
> contraseña original, solo de verificar si coincide."*

### 5.5 Secretos

- La cadena de conexión, la clave JWT y las credenciales de Mercado Pago y
  UploadThing viven en `.env`.
- `*.env` está en `.gitignore`.
- `Program.cs` falla al arrancar si falta `Jwt:Key` o la cadena de conexión.
- `MercadoPagoService` falla con un mensaje claro si el token no está
  configurado.

**Frase:**

> *"El código no contiene secretos. Si se filtra el repositorio, no se filtra
> la clave de firma ni el token de Mercado Pago."*

### 5.6 Identidad y prevención de IDOR

IDOR = *Insecure Direct Object Reference*: que un usuario cambie el id de la URL
y acceda a datos de otro.

La defensa del proyecto es consistente:

- El `IdCliente` se obtiene del claim `IdCliente`, **nunca** de un id enviado
  por el navegador.
- En el carrito: `GET /mio`, `POST /mio/productos`,
  `PUT /mio/productos/{idProducto}`.
- En el perfil: `GET/PUT /mi-registro`.
- En las mascotas: `GET /mis-mascotas`, `PUT /mi-mascota/{id}`.
- En el portal de salud: el filtro de titularidad se ejecuta **en la base de
  datos** (`Where(... IdCliente == idCliente)`).
- En los pagos: al sincronizar, se verifica que el pago pertenezca al cliente
  o que el usuario sea administrativo.
- Si el recurso es ajeno, se devuelve **404**, no 403, para no revelar que
  existe.

**Ejemplo para decir:**

> *"Si el cliente 7 cambia la URL y pide la mascota 12, la API no compara el
> id del formulario: busca al cliente dueño del token y filtra por ese id. Si
> la mascota no es suya, recibe el mismo 404 que si no existiera."*

### 5.7 Webhook de Mercado Pago

El webhook es anónimo a nivel JWT, pero no está abierto:

1. Mercado Pago envía `x-signature` y `x-request-id`.
2. Se arma el manifiesto:
   `id:{data.id};request-id:{x-request-id};ts:{ts};`
3. Se calcula HMAC-SHA256 con `MercadoPago:WebhookSecret`.
4. Se compara con `CryptographicOperations.FixedTimeEquals` para evitar
   ataques de tiempo.
5. Si la firma es inválida, se devuelve 401.
6. Si no hay secreto configurado, se **omite** la validación y se registra un
   warning. Esto es aceptable solo en desarrollo; en producción el secreto es
   obligatorio.

**Frase:**

> *"El webhook no confía en el body. Verifica la firma y después consulta la
> orden real a Mercado Pago. Aunque alguien invente una notificación, no puede
> generar una venta."*

### 5.8 Límites de seguridad actuales

Es importante decirlos antes de que el tribunal los pregunte:

- No hay refresh token; el usuario vuelve a loguearse al vencer el token.
- No hay rate limiting ni bloqueo por intentos fallidos.
- No hay 2FA.
- No hay rotación automática de secretos.
- El webhook queda sin validación si falta el secreto.
- Los logs de EF Core con datos sensibles están activos solo en Development.

---

## 6. Modelo de datos

### 6.1 Tres dominios, 29 entidades

**Seguridad (1):**
`Usuario`.

**Clínico (16):**
`Cliente`, `Mascota`, `Empleado`, `Cargo`, `Contratacion`, `Veterinario`,
`Turno`, `Consulta`, `TipoConsulta`, `Receta`, `DetalleReceta`, `Vacuna`,
`Vacunacion`, `Servicio`, `ServicioMascota`, `Resena`.

**Comercial (12):**
`Producto`, `CategoriaProducto`, `Proveedor`, `Compra`, `DetalleCompra`,
`Carrito`, `DetalleCarrito`, `Venta`, `DetalleVenta`, `Pago`, `Favorito`,
`Gasto`.

### 6.2 Relaciones principales

- `Cliente` 1—1 `Usuario` (opcional).
- `Cliente` 1—N `Mascota`.
- `Cliente` 1—1 `Carrito`.
- `Cliente` 1—N `Venta`.
- `Cliente` 1—N `Pago`.
- `Mascota` 1—N `Turno`, `Consulta`, `Vacunacion`, `ServicioMascota`.
- `Turno` 1—0..1 `Consulta`.
- `Consulta` 1—0..1 `Receta`.
- `Receta` 1—N `DetalleReceta`.
- `Producto` N—1 `CategoriaProducto`.
- `Producto` 1—N `DetalleCarrito`, `DetalleCompra`, `DetalleVenta`,
  `DetalleReceta`, `Favorito`.
- `Proveedor` 1—N `Compra`; `Compra` 1—N `DetalleCompra`.
- `Venta` 1—N `DetalleVenta`; `Pago` 1—0..1 `Venta`.
- `Empleado` N—1 `Cargo` (por nombre, con clave alterna).
- `Veterinario` 1—1 `Empleado`.

**Por qué importa:** las claves foráneas no son un adorno. Evitan ventas sin
cliente, detalles sin producto y pagos sin comprador. Además, permiten que la
base rechace datos inconsistentes aunque la API tenga un error.

### 6.3 La entidad `Pago`

| Campo | Función |
|---|---|
| `IdPago` | PK |
| `IdCliente` | Dueño del pago |
| `IdVenta` | Venta generada al aprobarse (nullable) |
| `Origen` | `CARRITO` |
| `MercadoPagoOrderId` | Id de la orden en Mercado Pago (único) |
| `Referencia` | Referencia externa enviada a Mercado Pago |
| `IdempotencyKey` | Clave enviada en `X-Idempotency-Key` |
| `Monto` | Total del carrito al momento del pago |
| `Moneda` | `UYU` |
| `Estado` | `PENDIENTE`, `PAGADO`, `RECHAZADO`, `CANCELADO`, `REEMBOLSADO`, `ERROR` |
| `EstadoMercadoPago` | Estado crudo de Mercado Pago |
| `EstadoDetalle` | Detalle o motivo |
| `ItemsJson` | Snapshot del carrito |
| `FechaCreacion` / `FechaActualizacion` | Trazabilidad |

**El índice único sobre `MercadoPagoOrderId`** es clave: impide registrar dos
pagos para la misma orden.

### 6.4 Migraciones

Hay 9 migraciones aplicadas. La última es
`20261207234138_IntegracionMercadoPago`, que crea la tabla `pago`.

**Punto honesto para la defensa:**

> *"La base original tenía tablas creadas manualmente y el historial de
> migraciones no reflejaba ese estado. Regularizamos el historial marcando la
> migración base como aplicada y luego aplicamos la migración de pagos. Eso
> permitió seguir usando migraciones sin recrear la base ni perder datos."*

Esto demuestra criterio de operación, no solo de programación.

---

## 7. Patrón de capas y decisiones de código

### 7.1 Responsabilidades concretas

**Controller:**

- Recibe el DTO.
- Extrae la identidad del token.
- Llama al servicio.
- Traduce el resultado a HTTP: 200, 201, 204, 400, 401, 403, 404, 409, 502.

**Service:**

- Valida reglas de negocio.
- Decide qué repository llamar.
- Orquesta transacciones.
- Lanza excepciones de dominio (`InvalidOperationException`,
  `UnauthorizedAccessException`, `MercadoPagoException`).

**Repository:**

- Consulta con EF Core.
- Proyecta a DTO cuando la lectura es de solo consulta.
- Ejecuta `SaveChanges`.
- Abre transacciones cuando hay varias escrituras relacionadas.

### 7.2 Ejemplo: agregar un producto al carrito

1. `CarritoController.AgregarProducto` recibe el DTO.
2. Obtiene `IdCliente` del claim.
3. Pide el carrito a `CarritoService.GetOrCreateByCliente`.
4. `DetalleCarritoService` llama al repositorio.
5. El repositorio verifica:
   - cantidad mayor a cero,
   - carrito existente,
   - producto existente,
   - stock suficiente,
   - si el producto ya está en el carrito, suma cantidades sin superar el
     stock.
6. Guarda y devuelve el detalle.
7. El controlador responde 200 o 400 con un mensaje claro.

**Frase:**

> *"La regla de stock no está en el controlador ni en el JavaScript. Está en
> el repositorio, que es el único que puede ver el stock actual y decidir con
> datos frescos."*

### 7.3 DTOs

Se usan DTOs por cuatro razones:

1. **No exponer entidades:** evita ciclos de navegación y campos internos.
2. **Evitar overposting:** el cliente no puede enviar `IdCliente` o `Rol` si el
   DTO no los tiene.
3. **Validación:** anotaciones como `[Required]`, `[Range]`, `[EmailAddress]`,
   `[StringLength]`.
4. **Contratos estables:** cambiar la base no debería romper la API.

**Ejemplo:** `MascotaClienteCreateDTO` no incluye `IdCliente`. El servidor lo
asigna desde el token. Si el cliente intenta mandarlo, se ignora.

### 7.4 Rendimiento

- `AsNoTracking()` en lecturas que no se van a modificar.
- Proyecciones directas a DTO en la consulta SQL, para no traer columnas de
  más.
- `async/await` en toda la cadena.
- `Include` solo cuando se necesita la navegación.
- Índices y claves únicas en campos de búsqueda y en `MercadoPagoOrderId`.

**Frase:**

> *"No traemos toda la tabla para filtrar en memoria. La proyección y el filtro
> viajan a SQL."*

---

## 8. Módulos funcionales

| Módulo | Qué resuelve | Endpoints representativos |
|---|---|---|
| Seguridad | Login, registro, roles, vínculo usuario-cliente | `POST api/Usuario/Login`, `POST api/Usuario/registro`, `PUT api/Usuario/{id}/rol` |
| Clientes | Alta, edición, perfil propio | `GET api/Cliente`, `GET/PUT api/Cliente/mi-registro` |
| Mascotas | Registro y consulta por dueño | `GET api/Mascota/mis-mascotas`, `POST api/Mascota/mi-mascota` |
| Agenda | Turnos, confirmación, cancelación | `GET api/Turno`, `PUT api/Turno/{id}/confirmar` |
| Clínica | Consultas, tipos, recetas, vacunas | `api/Consulta`, `api/Receta`, `api/Vacunacion` |
| Servicios | Servicios y servicios por mascota | `api/Servicio`, `api/ServicioMascota` |
| Inventario | Productos, categorías, proveedores | `api/Producto`, `api/CategoriaProducto`, `api/Proveedor` |
| Compras | Compra a proveedor y detalle | `api/Compra`, `api/DetalleCompra` |
| Carrito | Carrito del cliente y sus ítems | `GET api/Carrito/mio`, `POST api/Carrito/mio/productos` |
| Ventas | Ventas y detalles | `GET api/Venta`, `GET api/DetalleVenta` |
| Pagos | Checkout, sincronización, webhook | `POST api/Pagos/carrito`, `POST api/Pagos/{id}/sincronizar` |
| Portal | Turnos, recetas y vacunas del cliente | `GET api/Turno/mis-turnos`, `GET api/Receta/mis-recetas` |
| Social | Favoritos y reseñas | `api/Favorito`, `api/Resena` |
| Administración | Empleados, cargos, contrataciones, gastos | `api/Empleado`, `api/Cargo`, `api/Gasto` |

---

## 9. Flujos de negocio

### 9.1 Login

1. La web envía usuario y contraseña a `POST api/Usuario/Login`.
2. `UsuarioService` busca el usuario por nombre.
3. Verifica que esté activo.
4. `PasswordHasher.VerifyHashedPassword` compara el hash.
5. Si falla, devuelve 401 con mensaje genérico.
6. Si coincide, genera el JWT con claims y expiración.
7. La web guarda el token dentro de la cookie de sesión.
8. `ApiAuthenticationHandler` adjunta `Authorization: Bearer ...` en cada
   llamada a la API.

**Detalle:** el mensaje de error no distingue entre usuario inexistente,
contraseña incorrecta o cuenta inactiva. Eso evita enumerar usuarios.

### 9.2 Solicitud de turno por el cliente

1. El cliente elige mascota, fecha, hora, tipo y profesional.
2. `POST api/Turno/mi-turno`.
3. `ClienteSaludService` valida:
   - que la mascota pertenezca al cliente,
   - que la fecha y hora existan y sean futuras,
   - que para `Consulta` haya veterinario y no servicio,
   - que para `Servicio` haya servicio y no veterinario,
   - que el veterinario o servicio exista.
4. `TurnoRepository` valida además que no haya otro turno de la misma mascota
   o del mismo veterinario en ese horario, salvo que esté cancelado.
5. Se crea con estado `Pendiente`.
6. Devuelve 201 o 409 si el horario se ocupó.

**Frase:**

> *"El estado no lo elige el cliente: lo pone el servidor. El cliente no puede
> crear un turno 'Confirmado' desde el formulario."*

### 9.3 Cancelación de turno

1. El cliente llama `PUT api/Turno/mi-turno/{id}/cancelar`.
2. Se busca el turno filtrando por `IdCliente` del token.
3. Si no existe o es ajeno: 404.
4. Si ya está cancelado: 400.
5. Si ya está realizado: 400.
6. Si la fecha ya pasó: 400.
7. Si tiene una consulta asociada: 409.
8. Si pasa todo, se marca `Cancelado`.

**Por qué 409:** el conflicto no es de permisos ni de datos inválidos; es un
conflicto con el estado actual del recurso.

### 9.4 Carrito

**Agregar:**

- `POST api/Carrito/mio/productos`.
- El carrito se obtiene o se crea para el cliente del token.
- Se valida stock y cantidad.
- Si el producto ya existe, se suma la cantidad.
- Nunca se supera el stock.

**Modificar:**

- `PUT api/Carrito/mio/productos/{idProducto}`.
- Se busca el detalle por producto y por dueño del carrito.
- Se valida stock.
- No se permite mover el ítem a otro carrito.

**Eliminar:**

- `DELETE api/Carrito/mio/productos/{idProducto}`.
- Se busca por producto y dueño.
- Si no existe, 404.

**Frase:**

> *"El carrito no es una tabla suelta: está atado a un cliente y el cliente se
> resuelve desde el token. El id del carrito no viaja en la URL."*

### 9.5 Checkout con Mercado Pago (flujo estrella)

Este es el flujo que hay que defender con más detalle.

**Paso a paso:**

1. El cliente entra a `/checkout` y pulsa **"Pagar con Mercado Pago"**.
2. La web llama `POST api/Pagos/carrito` con el JWT.
3. La API obtiene `IdCliente` del claim.
4. `PagoRepository.ObtenerCarritoSnapshotAsync` carga:
   - carrito,
   - cliente,
   - detalles,
   - producto de cada detalle.
5. Valida:
   - carrito existente y no vacío,
   - cantidad mayor a cero,
   - stock suficiente,
   - total mayor a cero.
6. Crea un `Pago` en estado `PENDIENTE` con:
   - monto total,
   - moneda `UYU`,
   - snapshot de ítems en JSON,
   - `Referencia` única,
   - `IdempotencyKey` única.
7. Guarda el pago **antes** de llamar a Mercado Pago.
8. `MercadoPagoService.CrearOrdenAsync` hace
   `POST https://api.mercadopago.com/v1/orders` con:
   - `type: online`,
   - `processing_mode: manual`,
   - `total_amount`,
   - `external_reference`,
   - ítems con `external_code`, `title`, `quantity`, `unit_price`,
   - `payer.email` si existe,
   - `config.online` con `success_url`, `failure_url`, `pending_url` y
     `auto_return: all`,
   - header `X-Idempotency-Key`.
9. Mercado Pago devuelve `id` y `checkout_url`.
10. La API guarda `MercadoPagoOrderId` y el estado crudo.
11. Devuelve `{ pagoId, url }` a la web.
12. La web redirige con `NavigateTo(url, forceLoad: true)`.
13. El cliente paga con su cuenta o tarjeta de prueba.
14. Mercado Pago redirige a
    `/pago/resultado?pagoId=...&resultado=success|failure|pending`.
15. La web llama `POST api/Pagos/{id}/sincronizar`.
16. La API verifica que el pago pertenezca al cliente o que el usuario sea
    administrativo.
17. Consulta la orden real con
    `GET https://api.mercadopago.com/v1/orders/{id}`.
18. Normaliza el estado.
19. Si está aprobado, `PagoRepository.AprobarPagoAsync`:
    - abre transacción `Serializable`,
    - recarga el pago,
    - si ya tiene `IdVenta`, no duplica,
    - deserializa el snapshot,
    - vuelve a validar stock,
    - crea `Venta` + `DetalleVenta`,
    - descuenta stock,
    - elimina del carrito los productos pagados,
    - asigna `IdVenta` al pago,
    - confirma la transacción.
20. La web muestra el resultado.

**Diagrama resumido:**

```text
Cliente → Web /checkout → API POST /api/Pagos/carrito
                              ↓
                        Pago PENDIENTE + snapshot
                              ↓
                     Mercado Pago /v1/orders
                              ↓
                        checkout_url → redirect
                              ↓
                        Cliente paga
                              ↓
             /pago/resultado → API /sincronizar
                              ↓
                     GET /v1/orders/{id}
                              ↓
                 ¿PAGADO? → transacción Serializable
                              ↓
             Venta + DetalleVenta + stock + carrito
```

**Frase clave:**

> *"El pago no se cobra en cada producto del catálogo. Se cobra una sola vez,
> al final, por el carrito completo. Eso simplifica la experiencia y permite
> validar stock y total en un único punto."*

### 9.6 Webhook

1. Mercado Pago envía una notificación a `POST api/Pagos/webhook`.
2. Se valida la firma HMAC.
3. Se obtiene el `data.id` desde query o desde el body.
4. `PagoService.ProcesarWebhookAsync` busca el pago por
   `MercadoPagoOrderId`.
5. Si no existe, registra un warning y responde 200.
6. Si existe, ejecuta la misma sincronización que el retorno del checkout.
7. La operación es idempotente.

**Por qué existen las dos vías:**

- La sincronización al volver del checkout da **feedback inmediato** al
  cliente.
- El webhook cubre el caso en que el cliente cierra el navegador, pierde la
  conexión o Mercado Pago demora la confirmación.

**Frase:**

> *"No confiamos en que el navegador vuelva. El webhook es la red de
> seguridad."*

### 9.7 Compra a proveedor

1. Se registra la `Compra` con proveedor, fecha y total.
2. Se cargan los `DetalleCompra` con producto, cantidad y precio.
3. El stock se actualiza según la lógica de inventario.
4. No se permite cambiar el proveedor de una compra que ya tiene detalles.

**Diferencia con la venta:**

- Compra = ingreso de mercadería.
- Venta = egreso de mercadería y ingreso de dinero.

### 9.8 Recetas y vacunación

- La receta nace de una consulta.
- Tiene detalles con producto, cantidad, dosis, frecuencia y duración.
- El cliente solo puede ver sus recetas y sus detalles.
- La vacunación registra fecha, próxima fecha, precio y observaciones.
- El cliente solo ve las vacunaciones de sus mascotas.

**Frase:**

> *"La historia clínica es sensible. Por eso el filtro de titularidad no se
> hace en el componente: se hace en la consulta SQL."*

---

## 10. Integración con Mercado Pago

### 10.1 Por qué Orders API

Se eligió la **Orders API** (`/v1/orders`) porque:

- Es la API actual de Mercado Pago para órdenes.
- Permite crear la orden, obtener un `checkout_url` y redirigir.
- Permite `processing_mode: manual`, que se adapta al flujo del proyecto.
- Devuelve un identificador de orden consultable.
- Encaja con la idea de "una orden = un pago del carrito".

**Alternativa descartada:** Preferences / Checkout Pro tradicional. Se descartó
porque el proyecto necesitaba controlar la orden y su estado desde la API.

### 10.2 Datos que se envían

```json
{
  "type": "online",
  "processing_mode": "manual",
  "total_amount": "1599.00",
  "external_reference": "pago-...",
  "items": [
    {
      "external_code": "1",
      "title": "Lager",
      "description": "Lager",
      "quantity": 1,
      "unit_price": "1599.00"
    }
  ],
  "payer": { "email": "cliente@ejemplo.com" },
  "config": {
    "online": {
      "success_url": "https://localhost:7279/pago/resultado?pagoId=1&resultado=success",
      "failure_url": "https://localhost:7279/pago/resultado?pagoId=1&resultado=failure",
      "pending_url": "https://localhost:7279/pago/resultado?pagoId=1&resultado=pending",
      "auto_return": "all"
    }
  }
}
```

**Detalles importantes:**

- Los importes se formatean con `CultureInfo.InvariantCulture` para usar
  punto decimal, no coma.
- La moneda del proyecto es `UYU`.
- No se envían propiedades que la Orders API no soporta.
- El `email` del pagador es opcional; si no existe, se omite el bloque
  `payer`.

### 10.3 Idempotencia

Hay tres niveles:

1. **`X-Idempotency-Key`** en la creación de la orden.
2. **`MercadoPagoOrderId` único** en la tabla `pago`.
3. **`Pago.IdVenta`** como marca de que la venta ya se generó.

**Escenario:** el webhook llega dos veces.

- La primera vez crea la venta y asigna `IdVenta`.
- La segunda vez recarga el pago, ve `IdVenta` con valor y no vuelve a crear
  nada.

**Frase:**

> *"La idempotencia no es 'que no falle'. Es 'que repetir la operación no
> duplique el efecto'."*

### 10.4 Máquina de estados

| Estado en Mercado Pago | Estado local |
|---|---|
| `processed`, `approved`, `accredited` | `PAGADO` |
| `rejected`, `failed` | `RECHAZADO` |
| `canceled`, `cancelled` | `CANCELADO` |
| `refunded`, `charged_back` | `REEMBOLSADO` |
| Cualquier otro | `PENDIENTE` |

**Caso especial:** pago aprobado pero sin stock.

- El pago queda `PAGADO`.
- `EstadoDetalle` queda `PAGO_APROBADO_SIN_STOCK`.
- **No se crea la venta.**
- Requiere intervención manual: reponer stock o reembolsar.

**Por qué se eligió así:**

> *"Primero se cobra; después se intenta vender. Si el stock desapareció entre
> el checkout y la aprobación, no podemos inventar mercadería. Preferimos dejar
> el pago marcado y resolverlo manualmente antes que crear una venta
> inconsistente."*

### 10.5 Manejo de errores

| Situación | Resultado |
|---|---|
| Carrito vacío | 400 con mensaje |
| Stock insuficiente al crear | 400 con mensaje |
| Mercado Pago rechaza la creación | 502 y pago en `ERROR` |
| Orden desconocida en webhook | 200 y warning |
| Firma inválida | 401 |
| Pago ajeno | 403 |
| Pago inexistente | 404 |
| Error inesperado en webhook | 500 para que Mercado Pago reintente |

**Frase:**

> *"Un 500 en el webhook no es un descuido: es una señal para que Mercado Pago
> reintente. Un 200 con error silencioso sería peor."*

### 10.6 Cómo probarlo

1. Crear un **usuario de prueba** en el panel de Mercado Pago.
2. Usar sus credenciales de producción (la Orders API **no acepta** tokens
   `TEST-...`).
3. Configurar en `.env`:

```env
MercadoPago__AccessToken=...
MercadoPago__Moneda=UYU
MercadoPago__WebBaseUrl=https://localhost:7279
MercadoPago__WebhookSecret=...
```

4. Levantar API y web.
5. Iniciar sesión como cliente.
6. Agregar productos y ir a `/checkout`.
7. Pagar con tarjeta de prueba.
8. Verificar la tabla `pago`, la `venta`, el `detalleventa`, el stock y el
   carrito.

**Aclaración para el tribunal:**

> *"Mercado Pago desaconseja usar credenciales `TEST-` con la Orders API. La
> forma correcta es crear un usuario de prueba y usar sus credenciales de
> producción, que operan en sandbox."*

---

## 11. Decisiones de diseño y su justificación

| Decisión | Alternativa | Por qué se eligió |
|---|---|---|
| API separada de la web | Todo en un solo proyecto MVC | Reutilización, seguridad y despliegue independiente |
| JWT en la API | Sesión con cookie en la API | API stateless, apta para otros clientes |
| Cookie en la web | Guardar el JWT en `localStorage` | `HttpOnly` evita acceso desde JavaScript |
| Órdenes de Mercado Pago | Pago simulado o por producto | Pago real, trazable y al final del carrito |
| Snapshot del carrito en JSON | Leer el carrito al aprobar | El carrito puede cambiar; el pago debe conservar lo que se cobró |
| Transacción `Serializable` | `ReadCommitted` | Evita condiciones de carrera en stock y venta |
| Pago antes de la venta | Venta antes del pago | La venta debe reflejar dinero aprobado |
| Sin venta si no hay stock | Venta con stock negativo | No se inventa mercadería; se resuelve manualmente |
| 404 para recursos ajenos | 403 | No revela existencia de datos de otros |
| DTOs | Entidades directas | Evita overposting, ciclos y acoplamiento |
| `.env` | Secretos en `appsettings.json` | No se versionan credenciales |

**Frase de cierre de este bloque:**

> *"Cada decisión tiene un costo. La transacción Serializable reduce
> concurrencia; el snapshot duplica información; el 404 en vez de 403 puede
> confundir al cliente. Los elegimos porque priorizamos integridad y
> privacidad."*

---

## 12. Pruebas, evidencia y demo

### 12.1 Evidencia técnica

- La API compila con **0 errores**.
- La web compila con **0 errores**.
- La migración `IntegracionMercadoPago` está aplicada.
- La tabla `pago` existe en `veterinaria2`.
- El endpoint público del catálogo responde 200.
- El endpoint de pagos exige autenticación (401/403 sin token).

**Frase:**

> *"No digo que funciona porque compila. Digo que funciona porque el circuito
> deja rastro en la base: pago, venta, detalle y stock."*

### 12.2 Demo paso a paso

**Antes de la demo:**

- API en `https://localhost:7114`.
- Web en `https://localhost:7279`.
- MySQL corriendo.
- `.env` con token de Mercado Pago.
- Cliente de prueba con carrito cargado.

**Guion de demo (3 minutos):**

1. Mostrar el catálogo público sin login.
2. Iniciar sesión como cliente.
3. Agregar un producto al carrito.
4. Ir a `/checkout` y mostrar el resumen.
5. Pulsar **"Pagar con Mercado Pago"**.
6. Mostrar la redirección y pagar con la tarjeta de prueba.
7. Volver a `/pago/resultado` y mostrar el estado.
8. Abrir MySQL y mostrar:

```sql
SELECT IdPago, IdCliente, IdVenta, Estado, EstadoMercadoPago, Monto
FROM pago ORDER BY IdPago DESC LIMIT 1;

SELECT IdVenta, Fecha, Total, IdCliente
FROM venta ORDER BY IdVenta DESC LIMIT 1;

SELECT IdDetalleVenta, IdProducto, Cantidad, PrecioVenta, Subtotal
FROM detalleventa WHERE IdVenta = <id>;

SELECT IdProducto, Nombre, Stock
FROM producto WHERE IdProducto = <id>;

SELECT COUNT(*) FROM detallecarrito
WHERE IdCarrito = (SELECT IdCarrito FROM carrito WHERE IdCliente = <id>);
```

9. Mostrar que el carrito quedó vacío.
10. Si hay tiempo, mostrar el historial `GET api/Pagos/mios`.

**Qué decir mientras se muestra la base:**

> *"Acá se ve la trazabilidad completa: el pago tiene el id de la orden de
> Mercado Pago, el id de la venta generada, el monto y el estado. La venta
> tiene su detalle y el stock bajó. No hay pasos manuales."*

### 12.3 Plan B si falla internet o Mercado Pago

1. Mostrar el código de `MercadoPagoService` y `PagoRepository`.
2. Mostrar un pago ya registrado en la base.
3. Mostrar los logs de la API.
4. Explicar el flujo con el diagrama.
5. Si la web falla, usar Postman/curl contra la API.

**Frase:**

> *"La demo depende de un servicio externo. Si falla, la defensa no depende de
> la demo: depende de que el diseño se entienda y de que la base muestre la
> evidencia."*

---

## 13. Limitaciones y trabajo futuro

Decirlas con naturalidad transmite madurez. No conviene esconderlas.

### 13.1 Limitaciones actuales

1. **El endpoint viejo `POST api/Venta/comprar` sigue existiendo.**
   - Está protegido para `Cliente`, pero permite comprar sin pasar por
     Mercado Pago.
   - **Prioridad alta:** eliminarlo o restringirlo a ventas de mostrador con
     otro rol.
2. **Swagger no está expuesto.**
   - El paquete `Swashbuckle` está referenciado, pero no hay
     `UseSwagger`/`UseSwaggerUI`.
3. **No hay manejador global de excepciones.**
   - Cada controlador traduce errores; un middleware con `ProblemDetails`
     unificaría las respuestas.
4. **No hay pruebas automatizadas.**
   - Hay pruebas manuales y de compilación, pero falta un proyecto de tests.
5. **No hay CI/CD.**
   - No hay pipeline de build, test y deploy.
6. **El webhook queda sin firma si falta el secreto.**
   - En producción debe ser obligatorio.
7. **No hay rate limiting, bloqueo por intentos ni refresh token.**
8. **Pago aprobado sin stock requiere intervención manual.**
9. **No hay reembolso automático.**
10. **No hay envío de correos.**
11. **Moneda fija en UYU.**
12. **El historial de migraciones se regularizó manualmente.**
13. **No hay CORS.**
    - Hoy no hace falta por Blazor Server; sí haría falta para una SPA o app
      móvil.
14. **Los logs de EF Core con datos sensibles están activos en Development.**
    - Deben quedar apagados en producción.

### 13.2 Roadmap sugerido

**Corto plazo:**

- Eliminar o restringir `POST api/Venta/comprar`.
- Exigir `WebhookSecret` en producción.
- Agregar middleware global de errores con `ProblemDetails`.
- Exponer Swagger solo en Development.
- Agregar pruebas de integración del flujo de pago.

**Mediano plazo:**

- Refresh tokens y rotación.
- Rate limiting y bloqueo por intentos.
- Panel de conciliación de pagos `PAGADO_SIN_STOCK`.
- Reembolsos desde el panel administrativo.
- Notificaciones por email.

**Largo plazo:**

- Multi-sucursal.
- Multi-moneda.
- Facturación electrónica.
- App móvil consumiendo la misma API.
- Observabilidad con métricas y trazas.

**Frase:**

> *"El sistema está completo para el alcance académico. Para producción, lo
> primero que haría es cerrar el endpoint de compra sin pago y exigir la firma
> del webhook."*

---

## 14. Preguntas probables del tribunal

### 1. ¿Por qué separaron la API de la web?

Por reutilización, seguridad y despliegue independiente. La API concentra las
reglas y los datos; la web, la experiencia. Además, la API puede ser consumida
por una app móvil sin reescribir el negocio.

### 2. ¿Por qué JWT en la API y cookie en la web?

La web es Blazor Server: la cookie protege la sesión del usuario y el JWT vive
dentro de la cookie, no en JavaScript accesible. La API es stateless y valida el
Bearer en cada request.

### 3. ¿Cómo evitan que un cliente vea datos de otro?

La identidad sale del token, no del body ni de la URL. Los repositorios filtran
por `IdCliente`. Si el recurso es ajeno, se devuelve 404 para no revelar que
existe.

### 4. ¿Por qué Mercado Pago Orders API y no Checkout Pro?

Orders API permite crear una orden, obtener `checkout_url`, consultar su estado
y asociarla a un pago local. Se adapta mejor al control del ciclo de vida y a la
conciliación.

### 5. ¿Qué pasa si el cliente paga y cierra el navegador?

El pago queda registrado y el webhook sincroniza el estado. Si el webhook no
llega, el pago queda `PENDIENTE` y puede sincronizarse luego desde el panel o
al volver a entrar.

### 6. ¿Qué pasa si el webhook llega dos veces?

No se duplica la venta. El pago tiene `MercadoPagoOrderId` único y la aprobación
verifica `IdVenta` dentro de una transacción `Serializable`.

### 7. ¿Qué pasa si dos clientes pagan la última unidad?

La creación valida stock, pero la aprobación vuelve a validar dentro de la
transacción. El segundo pago queda `PAGADO` con detalle
`PAGO_APROBADO_SIN_STOCK` y no genera venta. Se resuelve manualmente.

### 8. ¿Por qué usaron `Serializable`?

Porque hay dos escrituras relacionadas: crear la venta y descontar stock. Un
nivel menor permitiría condiciones de carrera. El costo es menor concurrencia,
aceptable para la escala del proyecto.

### 9. ¿Por qué guardan el pago antes de llamar a Mercado Pago?

Para tener trazabilidad e idempotencia. Si Mercado Pago falla, el pago queda en
`ERROR` con el motivo, en vez de perderse la intención de compra.

### 10. ¿Por qué no crean la venta al crear la orden?

Porque la orden no es un pago. La venta representa dinero aprobado. Crearla
antes permitiría ventas sin cobro.

### 11. ¿Confían en el total que manda el cliente?

No. El total se recalcula en el servidor con precios y cantidades de la base.
El cliente no envía el monto.

### 12. ¿Qué pasa si Mercado Pago está caído?

La API devuelve 502, el pago queda en `ERROR` y no se crea la venta. El cliente
puede reintentar.

### 13. ¿Cómo guardan las contraseñas?

Con `PasswordHasher<Usuario>`: PBKDF2 con salt. Nunca se guarda texto plano ni
se devuelve el hash en las respuestas.

### 14. ¿Por qué usan DTOs?

Para separar contratos de entidades, evitar overposting, validar entrada y no
exponer campos internos o ciclos de navegación.

### 15. ¿Qué mejorarían primero?

Cerrar el endpoint viejo de compra sin pago, exigir el secreto del webhook,
agregar pruebas de integración y un middleware global de errores.

### 16. ¿Por qué no hay Swagger?

El paquete está, pero no está configurado. Se puede habilitar solo en
Development. No se expuso para no publicar la superficie de la API en producción.

### 17. ¿Cómo escala la solución?

La API es stateless y se puede replicar horizontalmente. La base necesita
índices y, a mayor escala, réplicas de lectura. El cuello de botella es la
transacción de pago, que es deliberadamente estricta.

### 18. ¿Hay riesgo de SQL injection?

No se concatenan strings en SQL. EF Core parametriza las consultas. Las
proyecciones y filtros se traducen a SQL con parámetros.

### 19. ¿Cómo probaron sin tarjeta real?

Con un usuario de prueba de Mercado Pago y tarjetas de prueba. La Orders API no
acepta credenciales `TEST-`; se usan las credenciales de producción del usuario
de prueba, que operan en sandbox.

### 20. ¿Qué pasa con un reembolso?

El estado se mapea a `REEMBOLSADO`. El reembolso automático desde el panel es
trabajo futuro; hoy se refleja el estado que informa Mercado Pago.

### 21. ¿Por qué el carrito no tiene botón de pago por producto?

Porque el requisito era pagar el carrito completo al final. Un botón por
producto multiplicaría órdenes, complicaría el stock y fragmentaría el cobro.

### 22. ¿Qué pasa si el cliente modifica el carrito después de iniciar el pago?

El pago conserva un snapshot de lo que se cobró. La aprobación usa ese snapshot,
no el carrito actual. Si el carrito cambió, la venta refleja lo pagado.

### 23. ¿Por qué usan `DateTime.Now` y no `UtcNow`?

Porque el dominio y la base están planteados en hora local de la clínica. Es una
decisión consciente; para producción distribuida convendría UTC y conversión en
la interfaz.

### 24. ¿Cómo se evita que un cliente se asigne otro rol al registrarse?

El endpoint de registro fuerza `Rol = "Cliente"`, `IdCliente = null` e
`IdEmpleado = null`. El cambio de rol solo lo puede hacer un Administrador.

---

## 15. Conclusiones

### 15.1 Conclusiones técnicas

1. **Se construyó una API REST coherente y en capas**, con 29 entidades, 30
   controladores, servicios y repositorios separados.
2. **La seguridad no quedó en el login**: hay autorización por roles, identidad
   desde el token, hash de contraseñas, secretos fuera del código y validación
   de firma en el webhook.
3. **El carrito y el pago están integrados de punta a punta**: el checkout crea
   una orden real en Mercado Pago, conserva un snapshot, sincroniza el estado y
   genera la venta solo cuando el pago se aprueba.
4. **La idempotencia y la transacción `Serializable`** protegen los dos puntos
   más delicados: no duplicar ventas y no vender stock inexistente.
5. **La trazabilidad es verificable**: `pago`, `venta`, `detalleventa`, stock y
   carrito dejan evidencia en la base.

### 15.2 Conclusiones de diseño

- Separar API y web permitió pensar el negocio con independencia de la
  interfaz.
- Usar DTOs evitó acoplar la API a las entidades y redujo el riesgo de
  overposting.
- Elegir una transacción estricta para el pago fue priorizar integridad sobre
  comodidad.
- Documentar las limitaciones es parte del diseño: un sistema que se sabe
  incompleto es más confiable que uno que se presenta como perfecto.

### 15.3 Conclusiones personales / académicas

> *"El aprendizaje más importante no fue usar .NET o MySQL. Fue entender que un
> sistema real se defiende en los bordes: qué pasa si el pago llega dos veces,
> si el stock cambia, si el cliente cierra el navegador o si el token vence.
> La calidad no está en el camino feliz, sino en cómo se comporta el sistema
> cuando algo falla."*

### 15.4 Cierre sugerido

> *"Tramana queda como una base sólida: una API segura, un modelo de datos
> consistente y un circuito de pago que genera una venta real solo cuando el
> dinero se aprueba. Lo que sigue es cerrar el endpoint de compra sin pago,
> exigir la firma del webhook y agregar pruebas automatizadas. Con eso, el
> proyecto pasa de ser una entrega académica a un sistema listo para operar."*

---

## 16. Anexos

### A. Mapa de endpoints principales

| Método | Ruta | Rol | Función |
|---|---|---|---|
| POST | `api/Usuario/Login` | Anónimo | Iniciar sesión y obtener JWT |
| POST | `api/Usuario/registro` | Anónimo | Registrar cliente |
| GET | `api/Usuario/me` | Autenticado | Perfil del usuario |
| GET | `api/Cliente/mi-registro` | Cliente | Perfil del cliente |
| PUT | `api/Cliente/mi-registro` | Cliente | Editar perfil propio |
| GET | `api/Mascota/mis-mascotas` | Cliente | Mascotas propias |
| POST | `api/Mascota/mi-mascota` | Cliente | Registrar mascota propia |
| GET | `api/Turno/mis-turnos` | Cliente | Turnos propios |
| POST | `api/Turno/mi-turno` | Cliente | Solicitar turno |
| PUT | `api/Turno/mi-turno/{id}/cancelar` | Cliente | Cancelar turno |
| GET | `api/Receta/mis-recetas` | Cliente | Recetas propias |
| GET | `api/Vacunacion/mis-vacunaciones` | Cliente | Vacunas propias |
| GET | `api/Producto/publico` | Anónimo | Catálogo público |
| GET | `api/Carrito/mio` | Cliente | Carrito propio |
| POST | `api/Carrito/mio/productos` | Cliente | Agregar producto |
| PUT | `api/Carrito/mio/productos/{idProducto}` | Cliente | Cambiar cantidad |
| DELETE | `api/Carrito/mio/productos/{idProducto}` | Cliente | Quitar producto |
| POST | `api/Pagos/carrito` | Cliente | Crear pago del carrito |
| GET | `api/Pagos/mios` | Cliente | Historial de pagos |
| POST | `api/Pagos/{id}/sincronizar` | Cliente/Admin | Sincronizar estado |
| GET | `api/Pagos` | Recepcionista/Admin | Listar pagos |
| POST | `api/Pagos/webhook` | Anónimo + firma | Notificación de Mercado Pago |
| GET | `api/Venta` | Recepcionista/Admin | Listar ventas |
| POST | `api/Venta/comprar` | Cliente | **Legado: compra sin pago** |
| GET | `api/Turno` | Veterinario/Recepción/Admin | Listar turnos |
| PUT | `api/Turno/{id}/confirmar` | Recepcionista/Admin | Confirmar turno |

### B. Variables de entorno

```env
ConnectionStrings__DefaultConnection=...
Jwt__Key=...
Jwt__Issuer=...
Jwt__Audience=...
Jwt__ExpirationMinutes=60

MercadoPago__AccessToken=...
MercadoPago__Moneda=UYU
MercadoPago__WebBaseUrl=https://localhost:7279
MercadoPago__WebhookSecret=...

UPLOADTHING_TOKEN=...
```

> No incluir valores reales en la defensa ni en el repositorio.

### C. Comandos útiles

```powershell
# API
cd C:\Users\USUARIO\Documents\GitHub\winterdiamond\VeterinariaAPI\VeterinariaAPI
dotnet run

# Web
cd C:\Users\USUARIO\Documents\GitHub\winterdiamond\VeterinariaWeb\VeterinariaWeb
dotnet run

# Compilar
dotnet build

# Migraciones
dotnet ef migrations add NombreMigracion
dotnet ef database update
```

### D. Glosario

| Término | Significado |
|---|---|
| API REST | Interfaz HTTP con recursos y verbos estándar |
| JWT | Token firmado con claims, usado para autenticar |
| Claim | Dato dentro del token (id, rol, etc.) |
| IDOR | Acceso a recursos ajenos cambiando un id |
| DTO | Objeto de transferencia de datos |
| ORM | Mapeo objeto-relacional; aquí, EF Core |
| Idempotencia | Repetir una operación no duplica su efecto |
| Webhook | Notificación HTTP que envía un servicio externo |
| Snapshot | Copia del carrito al momento del pago |
| Transacción | Conjunto de operaciones que se confirman o se revierten juntas |
| Sandbox | Entorno de pruebas de Mercado Pago |

---

### E. Discurso continuo para ensayar (7 a 9 minutos)

> Este texto está pensado para leerlo en voz alta y cronometrarlo. No es para
> memorizar palabra por palabra, sino para fijar el hilo.

Buenos días. Voy a presentar Tramana, una solución para una veterinaria que
necesitaba ordenar dos mundos que normalmente viven separados: la gestión
clínica y la gestión comercial.

El sistema tiene dos piezas. Por un lado, una API REST desarrollada en ASP.NET
Core con .NET 10. Por el otro, una aplicación web en Blazor Server. La API es
el corazón: concentra las reglas del negocio y el acceso a los datos. La web se
ocupa de la experiencia del usuario y consume la API. Esa separación permite
reutilizar la API en una futura app móvil, probarla de forma independiente y
desplegar cada pieza por separado.

La API cubre la operación completa: usuarios, clientes, empleados, cargos,
mascotas, turnos, consultas, recetas, vacunas, servicios, productos,
categorías, proveedores, compras, carrito, ventas, favoritos, gastos, reseñas y
pagos. En total son 29 entidades, 30 controladores, 32 servicios y 30
repositorios. La base es MySQL y el acceso a datos se hace con Entity Framework
Core.

La arquitectura está organizada en capas. El controlador recibe HTTP, extrae la
identidad del token y devuelve el código correcto. El servicio aplica las
reglas del negocio. El repositorio consulta y persiste con EF Core. Los DTOs
definen los contratos de entrada y salida, para no exponer las entidades ni
permitir que un cliente envíe campos que no debería, como su propio rol o el
id de otro cliente.

La seguridad tiene tres pilares. Primero, autenticación con JWT firmado con
HMAC-SHA256: se validan firma, emisor, audiencia y expiración. Segundo,
autorización por roles: Cliente, Empleado, Recepcionista, Veterinario y
Administrador. Tercero, identidad desde el token: el `IdCliente` no se toma del
formulario ni de la URL, se toma del claim. Eso evita el acceso directo a
recursos ajenos, conocido como IDOR. Si un cliente pide una mascota que no es
suya, recibe un 404, no un 403, para no revelar que el recurso existe.

Las contraseñas se guardan con `PasswordHasher`, que aplica PBKDF2 con salt. El
hash nunca se devuelve en una respuesta. Los secretos, como la cadena de
conexión, la clave JWT y el token de Mercado Pago, viven en un archivo `.env`
que está fuera del repositorio.

El modelo de datos está dividido en tres dominios. El clínico: cliente,
mascota, empleado, cargo, contratación, veterinario, turno, consulta, tipo de
consulta, receta, detalle de receta, vacuna, vacunación, servicio, servicio por
mascota y reseña. El comercial: producto, categoría, proveedor, compra, detalle
de compra, carrito, detalle de carrito, venta, detalle de venta, pago, favorito
y gasto. Y el de seguridad: usuario. Las claves foráneas mantienen la
integridad: no hay venta sin cliente, ni detalle sin producto.

Un flujo típico es el turno. El cliente elige su mascota, fecha, hora, tipo y
profesional. La API valida que la mascota sea suya, que la fecha sea futura,
que para una consulta haya veterinario y para un servicio haya servicio. Luego
verifica que no haya otro turno de la misma mascota o del mismo veterinario en
ese horario. El turno se crea como Pendiente: el estado lo pone el servidor, no
el cliente. Si el horario se ocupó, devuelve 409.

Otro flujo es el carrito. El cliente agrega un producto. La API obtiene su
carrito desde el token, valida cantidad y stock, y si el producto ya está en el
carrito, suma cantidades sin superar el stock. Modificar y eliminar también
verifican que el detalle pertenezca al carrito del cliente autenticado.

Y llegamos al flujo más importante: el pago. El requisito era que el pago
estuviera solo en el checkout final, no en cada producto. El cliente entra a
`/checkout` y pulsa "Pagar con Mercado Pago". La web llama a
`POST api/Pagos/carrito`. La API arma un snapshot del carrito: producto,
cantidad, precio unitario y subtotal. Valida stock y total. Crea un pago en
estado Pendiente, con una referencia única y una clave de idempotencia, y lo
guarda antes de llamar a Mercado Pago. Después crea la orden en la Orders API
con `type: online`, `processing_mode: manual`, el monto en UYU, los ítems, el
email del pagador y las URLs de retorno. Mercado Pago devuelve el id de la orden
y el `checkout_url`. La API los guarda y la web redirige.

El cliente paga. Mercado Pago lo devuelve a `/pago/resultado`. La web llama a
`POST api/Pagos/{id}/sincronizar`. La API verifica que el pago sea del cliente,
consulta la orden real a Mercado Pago y normaliza el estado. Si está aprobado,
abre una transacción Serializable, recarga el pago, verifica que no tenga ya una
venta, vuelve a validar stock, crea la venta y el detalle, descuenta stock,
elimina del carrito los productos pagados y asigna el id de venta al pago. Todo
en una sola transacción.

Hay dos redes de seguridad. La primera es la sincronización al volver del
checkout, que da respuesta inmediata. La segunda es el webhook, para cuando el
cliente cierra el navegador o pierde la conexión. El webhook valida la firma
HMAC con el secreto configurado y después consulta la orden real. No confía en
el body. Además, la operación es idempotente: si el webhook llega dos veces, el
pago ya tiene `IdVenta` y no se duplica la venta.

Hay un caso borde que vale la pena mencionar: pago aprobado pero sin stock. En
ese caso el pago queda Pagado con detalle `PAGO_APROBADO_SIN_STOCK`, no se crea
la venta y se resuelve manualmente. Preferimos eso antes que inventar
mercadería o crear una venta inconsistente.

También soy consciente de las limitaciones. El endpoint viejo
`POST api/Venta/comprar` todavía permite comprar sin pasar por Mercado Pago;
debería eliminarse o restringirse. Swagger está referenciado pero no expuesto.
No hay pruebas automatizadas ni CI/CD. El webhook queda sin validación si falta
el secreto, y eso en producción no puede pasar. Son mejoras concretas, no
promesas vagas.

En conclusión, Tramana es una API segura, en capas, con un modelo de datos
consistente y un circuito de pago real que genera una venta solo cuando el
dinero se aprueba. La calidad del sistema no está en el camino feliz, sino en
cómo responde cuando el pago llega dos veces, cuando el stock cambia o cuando
el cliente cierra el navegador. Eso es lo que quisimos demostrar.

Muchas gracias.

---

## Checklist final antes de exponer

- [ ] API y web compilan sin errores.
- [ ] MySQL está corriendo.
- [ ] `.env` tiene el token de Mercado Pago.
- [ ] La migración `IntegracionMercadoPago` está aplicada.
- [ ] Hay un cliente de prueba con carrito cargado.
- [ ] La demo se probó al menos una vez de punta a punta.
- [ ] Hay capturas o logs de respaldo por si falla internet.
- [ ] Se practicó el guion de 20 minutos.
- [ ] Se tienen a mano las consultas SQL de verificación.
- [ ] Se sabe explicar el endpoint legado `api/Venta/comprar` y por qué debe
      cerrarse.

---

**Fin del documento.**
