(() => {
    if (!window.signalR) {
        console.warn("No se pudo cargar el cliente de SignalR.");
        return;
    }

    const toastElement = document.getElementById("inventarioRealtimeToast");
    const messageElement = document.getElementById("inventarioRealtimeMessage");
    let reloadScheduled = false;

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/hubs/inventario")
        .withAutomaticReconnect()
        .build();

    connection.on("InventarioActualizado", (evento) => {
        if (messageElement) {
            messageElement.textContent = evento?.mensaje || "El inventario recibió cambios.";
        }

        if (toastElement && window.bootstrap) {
            bootstrap.Toast.getOrCreateInstance(toastElement, { delay: 5000 }).show();
        }

        if (window.location.pathname.toLowerCase().startsWith("/inventario") && !reloadScheduled) {
            reloadScheduled = true;
            window.setTimeout(() => window.location.reload(), 2000);
        }
    });

    const iniciarConexion = async () => {
        try {
            await connection.start();
            console.info("Conexión de notificaciones de inventario establecida.");
        } catch (error) {
            console.error("No fue posible conectar con las notificaciones de inventario:", error);
            window.setTimeout(iniciarConexion, 5000);
        }
    };

    connection.onclose(() => {
        window.setTimeout(iniciarConexion, 5000);
    });

    iniciarConexion();
})();
