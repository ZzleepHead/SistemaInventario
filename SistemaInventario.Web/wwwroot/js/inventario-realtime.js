(() => {
    if (!window.signalR) {
        console.error("SignalR no está disponible. Verifica la carga de signalr.min.js en _Layout.cshtml.");
        return;
    }

    const toastElement = document.getElementById("inventarioRealtimeToast");
    const messageElement = document.getElementById("inventarioRealtimeMessage");
    let reloadScheduled = false;

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/hubs/inventario")
        .withAutomaticReconnect()
        .configureLogging(signalR.LogLevel.Information)
        .build();

    connection.on("InventarioActualizado", (evento) => {
        if (messageElement) {
            messageElement.textContent = evento?.mensaje || "El inventario recibió cambios.";
        }

        if (toastElement && window.bootstrap) {
            bootstrap.Toast.getOrCreateInstance(toastElement, { delay: 5000 }).show();
        }

        const rutaActual = window.location.pathname.toLowerCase();
        const debeActualizar = rutaActual.startsWith("/inventario") || rutaActual.startsWith("/articulo");

        if (debeActualizar && !reloadScheduled) {
            reloadScheduled = true;
            window.setTimeout(() => window.location.reload(), 2000);
        }
    });

    connection.onreconnecting((error) => console.warn("SignalR reconectando:", error));
    connection.onreconnected((connectionId) => console.info("SignalR reconectado:", connectionId));
    connection.onclose((error) => console.error("SignalR desconectado:", error));

    const iniciarConexion = async () => {
        try {
            await connection.start();
            console.info("SignalR conectado correctamente a /hubs/inventario.");
        } catch (error) {
            console.error("No fue posible conectar con /hubs/inventario:", error);
            window.setTimeout(iniciarConexion, 5000);
        }
    };

    iniciarConexion();
})();
