// INICIAR SESIÓN
window.tramanaLogin = async (nombreUsuario, password) => {
    try {
        const respuesta = await fetch("/auth/login", {
            method: "POST",
            credentials: "same-origin",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                nombreUsuario,
                password
            })
        });

        const datos = await respuesta.json();

        return {
            ok: respuesta.ok,
            mensaje: datos.mensaje ?? "",
            rol: datos.rol ?? "",
            idCliente: datos.idCliente ?? null,
            idEmpleado: datos.idEmpleado ?? null
        };
    } catch {
        return {
            ok: false,
            mensaje: "No se pudo conectar con el servidor."
        };
    }
};


// MOSTRAR U OCULTAR CONTRASEÑA
window.tramanaPassword = {
    alternar: function (idCampo) {
        const campo = document.getElementById(idCampo);

        if (!campo) {
            console.error("No se encontró el campo:", idCampo);
            return;
        }

        campo.type = campo.type === "password" ? "text" : "password";
    }
};


// CERRAR SESIÓN
window.tramanaLogout = async () => {
    try {
        await fetch("/auth/logout", {
            method: "POST",
            credentials: "same-origin"
        });
    } finally {
        window.location.href = "/";
    }
};

