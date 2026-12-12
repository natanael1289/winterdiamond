# Tramana — Instalación

---

## 1. Requisitos

- Windows 10/11.
- [.NET 10 SDK](https://dotnet.microsoft.com/download).
- MySQL **8.0.19 o superior** (probado en MySQL 9.7).
- MySQL Workbench.

Verificar que `dotnet` y `mysql` estén disponibles:

```powershell
dotnet --version
mysql --version
```

---

## 2. Crear la base de datos

En MySQL crear una base de datos con el nombre deseado.

Luego, desde la carpeta `VeterinariaAPI/VeterinariaAPI`, ejecutar:

```powershell
dotnet ef database update

```
Este comando creará las tablas y aplicará las migraciones, incluyendo los datos de prueba.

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

Editar:

```env
ConnectionStrings__DefaultConnection=Server=localhost;Port=3306;Database=NOMBRE_DE_LA_DB;User=root;Password=TU_CLAVE_DE_MYSQL
```

También configurar las otras variables de `MercadoPago`, `UPLOADTHING_TOKEN` y la `GEMINI_API_KEY`.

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
| `admin`       | `Demo1234!`   | Administrador  |
| `veterinario` | `Demo1234!`   | Veterinario    |
| `recepcion`   | `Demo1234!`   | Recepcionista  |
| `cliente`     | `Demo1234!`   | Cliente        |

El hash de la contraseña fue generado con el mismo `PasswordHasher` que usa la API, así que el login funciona sin pasos extra.

---

## 7. Problemas comunes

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
