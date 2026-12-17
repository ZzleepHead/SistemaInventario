# Configuración de SignalR para inventario

La API publica el evento `InventarioActualizado` en `/hubs/inventario`. MVC se conecta a ese Hub y actualiza la vista de saldos cuando recibe el evento.

## 1. Configurar la misma clave en API y MVC

No guardes la clave en `appsettings.json` ni en el repositorio. Define la variable de entorno `SignalR__NotificationApiKey` en ambos procesos, con el mismo valor aleatorio y privado.

Ejemplo para PowerShell (solo para la sesión actual):

```powershell
$key = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
$env:SignalR__NotificationApiKey = $key
```

Inicia la API y MVC desde esa misma sesión o configura la variable de entorno de ambos perfiles/servicios. En despliegues, usa el almacén de secretos de la plataforma.

## 2. Verificar direcciones locales

- API: `https://localhost:7051/`
- Hub: `https://localhost:7051/hubs/inventario`
- MVC: `https://localhost:7116/` o `http://localhost:5049/`

Si cambias los puertos, actualiza `ApiSettings:BaseUrl`, `SignalR:InventarioHubUrl` en MVC y `Cors:MvcOrigins` en API.

## 3. Aplicar el parche SQL obligatorio

Ejecuta `database/patches/001_SP_ConsultarInventario_Ids.sql` en la base de datos `BD_SISTEMA_INVENTARIO`. El procedimiento `SP_ConsultarInventario` debe devolver `IdUbicacion` e `IdEstado`, porque la API lee esas columnas para aplicar los filtros.

## 4. Probar

1. Ejecuta la API y después MVC.
2. Inicia sesión y abre la pantalla de inventario en dos navegadores/sesiones.
3. Registra una recepción válida desde MVC: ambas pantallas deben recibir el aviso; la vista de inventario se recarga para mostrar los saldos nuevos.
4. Anula una recepción que siga en estado `REGISTRADA`: el inventario debe actualizarse de nuevo.
5. Comprueba que una clave ausente o incorrecta devuelve `401` en el endpoint interno `POST /api/internal/inventory-notifications`.

La notificación es auxiliar: si SignalR no está disponible, la recepción ya guardada no se revierte ni debe mostrarse como fallida.
