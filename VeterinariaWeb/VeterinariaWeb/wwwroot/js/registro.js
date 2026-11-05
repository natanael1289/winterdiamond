window.tramanaRegistro = {
async registrar(nombreUsuario, password) {
try {
const respuesta = await fetch("/auth/registro", {
method: "POST",
headers: {
"Content-Type": "application/json"
},
credentials: "same-origin",
body: JSON.stringify({
nombreUsuario: nombreUsuario,
password: password
})
});


        const contenido = await respuesta.text();

        return {
            correcto: respuesta.ok,
            mensaje: contenido
        };
    } catch {
        return {
            correcto: false,
            mensaje: "No se pudo conectar con el servidor."
        };
    }
}


};
