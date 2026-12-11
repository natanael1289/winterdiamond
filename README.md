# Tramana — Instalación para la defensa

Script y guía para levantar el sistema completo en otra PC **sin ejecutar migraciones**.

El archivo principal es:

```
db/tramana_base_completa.sql
```

Ese archivo es un volcado completo de la base:

- Crea la base `veterinaria2_limpia` (no toca una base `veterinaria2` existente).
- Crea **todas las tablas del modelo** (30 de la aplicación + `__efmigrationshistory`).
- Inserta **todos los datos**: clientes, mascotas, turnos, consultas, recetas, vacunaciones, servicios, gastos, ventas, pagos, usuarios, empleados y catálogos.
- Incluye la tabla `__efmigrationshistory`, así que la API **no necesita** `dotnet ef database update`.
- Incluye los usuarios y datos demo con contraseña conocida para la defensa.

> ⚠️ **Importante:** el archivo apunta a `veterinaria2_limpia`. Si querés usar el nombre `veterinaria2`, cambiá las dos líneas `CREATE DATABASE` y `USE` al inicio del archivo, o ajustá `Database=` en el `.env` de la API.

---

## 1. Requisitos

- Windows 10/11.
- [.NET 10 SDK](https://dotnet.microsoft.com/download).
- MySQL **8.0.19 o superior** (probado en MySQL 9.7).
- MySQL Workbench (opcional, para ejecutar el script con interfaz).

Verificar que `dotnet` y `mysql` estén disponibles:

```powershell
dotnet --version
mysql --version
```

---

## 2. Crear la base y cargar los datos

Desde la carpeta `db`:

```powershell
cd C:\ruta\al\repositorio\db
cmd /c "mysql -u root -p --default-character-set=utf8mb4 < tramana_base_completa.sql"
```

> En PowerShell el operador `<` no funciona para redirigir archivos; por eso se usa `cmd /c`.
> Si `mysql` no está en el PATH, usar la ruta completa, por ejemplo:
> `cmd /c ""C:\Program Files\MySQL\MySQL Server 9.7\bin\mysql.exe" -u root -p --default-character-set=utf8mb4 < tramana_base_completa.sql"`

Cuando pida la contraseña, ingresar la del usuario `root` de MySQL.

También se puede hacer desde **MySQL Workbench**:

1. `File` → `Open SQL Script...`
2. Elegir `db/tramana_base_completa.sql`.
3. Ejecutar todo el script (rayo ⚡).

Al finalizar, verificar que la base quedó creada:

```sql
SHOW DATABASES LIKE 'veterinaria2%';
```

Tiene que aparecer `veterinaria2_limpia`. Si la API sigue apuntando a `veterinaria2`, ajustá `Database=veterinaria2_limpia` en el `.env`.

---

## 3. Configurar la API

La API lee sus variables desde un archivo `.env` ubicado en:

```
VeterinariaAPI/VeterinariaAPI/.env
```

Crearlo a partir del ejemplo:

```powershell
cd C:\ruta\al\repositorio\VeterinariaAPI\VeterinariaAPI
Copy-Item .env.example .env
notepad .env
```

Editar como mínimo:

```env
ConnectionStrings__DefaultConnection=Server=localhost;Port=3306;Database=veterinaria2;User=root;Password=TU_CLAVE_DE_MYSQL
```

El resto de los valores del ejemplo sirven para la defensa. `MercadoPago` puede quedar vacío (solo afecta el pago online). El `UPLOADTHING_TOKEN` de ejemplo es un token **falso** que permite que la API arranque y que se pueda navegar todo; la **subida real de imágenes** no funcionará salvo que pongas un token real. El **chatbot** necesita una `GEMINI_API_KEY` real (gratuita en https://aistudio.google.com/apikey); sin ella el resto del sistema funciona igual.

---

## 4. Ejecutar la API

En una terminal:

```powershell
cd C:\ruta\al\repositorio\VeterinariaAPI\VeterinariaAPI
dotnet run --launch-profile https
```

La API queda escuchando en:

```
https://localhost:7114
```

Dejar esa terminal abierta.

---

## 5. Ejecutar la Web

En otra terminal:

```powershell
cd C:\ruta\al\repositorio\VeterinariaWeb\VeterinariaWeb
dotnet run --launch-profile https
```

Abrir en el navegador:

```
https://localhost:7279
```

Si la API se ejecuta en otro puerto, actualizar `ApiSettings:BaseUrl` en:

```
VeterinariaWeb/VeterinariaWeb/appsettings.json
```

---

## 6. Usuarios demo

Todos usan la misma contraseña:

| Usuario       | Contraseña    | Rol            |
|---------------|---------------|----------------|
| `admin`       | `Tramana2026!` | Administrador  |
| `veterinario` | `Tramana2026!` | Veterinario    |
| `recepcion`   | `Tramana2026!` | Recepcionista  |
| `cliente`     | `Tramana2026!` | Cliente        |

El hash de la contraseña fue generado con el mismo `PasswordHasher` que usa la API, así que el login funciona sin pasos extra.

### Datos demo precargados

| Qué | Cantidad | Para qué sirve |
|-----|----------|----------------|
| Empleados | 9 nuevos | Uno por cada cargo (Veterinario, Recepcionista, Auxiliar, Peluquero, Administrativo, Stock, Vendedor, Limpieza, Gerente). |
| Clientes | 10 nuevos | Aparecen en Clientes, con documento, teléfono y dirección. |
| Mascotas | 10 nuevas | Una por cada cliente nuevo, con especie, raza y peso. |
| Productos | 10 nuevos | Repartidos entre las 6 categorías del catálogo. |
| Turnos | 12 nuevos | Mezcla de `Pendiente`, `Confirmado`, `Realizado` y `Cancelado`, de tipo `Consulta` y `Servicio`. |
| Consultas | 2 nuevas | Vinculadas a turnos `Realizado`, con diagnóstico y tratamiento. |
| Recetas | 2 nuevas | Con productos y dosis en el detalle. |
| Vacunaciones | 3 nuevas | Con fecha y próxima dosis. |
| Gastos | 3 nuevos | El módulo de gastos deja de estar vacío. |

Además, el cliente demo `cliente` tiene **2 turnos** y una **vacunación** para ver su pantalla con datos.

---

## 7. Qué probar en la defensa

- **Administrador**
  - Dashboard.
  - Empleados: `/admin/empleados`.
  - Clientes y mascotas.
  - Turnos, consultas y recetas.
  - Inventario, productos y ventas.
  - Vacunas y vacunaciones.
- **Veterinario**
  - Turnos y consultas.
  - Recetas.
  - Vacunaciones.
- **Recepcionista**
  - Turnos.
  - Clientes y mascotas.
  - Ventas.
- **Cliente**
  - Inicio del cliente: `/cliente/inicio`.
  - Mascotas, turnos y tienda.
  - El cliente demo ya tiene cargada la mascota **Firulais** para probar.
- **Chatbot "Pipa"** (botón flotante, requiere `GEMINI_API_KEY`)
  - Preguntar por horarios, servicios o precios.
  - El historial se guarda en la tabla `chatmensaje`.

---

## 8. Reiniciar la demo

Si algo se rompe durante la prueba, borrar la base y volver a importar el archivo:

```sql
DROP DATABASE IF EXISTS veterinaria2_limpia;
```

```powershell
cmd /c "mysql -u root -p --default-character-set=utf8mb4 < db\tramana_base_completa.sql"
```

La base vuelve al estado inicial con los mismos usuarios demo.

---

## 9. Problemas comunes

| Problema | Solución |
|----------|----------|
| `Falta configurar Jwt:Key` | No existe `.env` en `VeterinariaAPI/VeterinariaAPI` o está mal ubicado. |
| `No se encontró la cadena de conexión` | Falta `ConnectionStrings__DefaultConnection` en `.env`. |
| `Access denied for user 'root'` | La contraseña de MySQL en `.env` no es correcta. |
| `Port already in use` | Cerrar el proceso que usa el puerto o cambiar `applicationUrl` en `launchSettings.json`. |
| Error de certificado HTTPS | Ejecutar `dotnet dev-certs https --trust`. |
| La Web no conecta con la API | Verificar que la API esté corriendo y que `ApiSettings:BaseUrl` apunte al puerto correcto. |
| El chatbot responde con error | Falta `GEMINI_API_KEY` en el `.env` de la API o la key no es válida. |
| El script falla en MySQL 5.7 | Usar MySQL 8.0.19 o superior. |

---

## 10. Notas

- El script incluye `__efmigrationshistory`, por lo que **no hace falta** ejecutar migraciones.
- Los datos incluidos son los de la base de desarrollo. Si hubiera datos personales reales, conviene sanitizarlos antes de compartir el archivo.
- Las contraseñas demo y la clave JWT de ejemplo son **solo para desarrollo/defensa**. No usarlas en producción.
