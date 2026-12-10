// Módulo del widget de Pipa (ChatbotWidget.razor): scroll, foco, autosize del textarea,
// Enter para enviar y acceso a localStorage. Se carga con import() desde Blazor.

const LINEAS_MAXIMAS = 3;

export function leer(clave) {
    try { return localStorage.getItem(clave); } catch { return null; }
}

export function guardar(clave, valor) {
    try { localStorage.setItem(clave, valor); } catch { /* modo privado o storage lleno */ }
}

export function borrar(clave) {
    try { localStorage.removeItem(clave); } catch { /* sin storage */ }
}

export function scrollAlFinal(contenedor, suave) {
    if (!contenedor) return;
    const reducir = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
    contenedor.scrollTo({ top: contenedor.scrollHeight, behavior: suave && !reducir ? "smooth" : "auto" });
}

export function enfocar(elemento) {
    elemento?.focus({ preventScroll: true });
}

// Ajusta la altura del textarea al contenido, hasta 3 líneas (asume box-sizing: border-box)
export function autoajustar(textarea) {
    if (!textarea) return;
    const estilo = getComputedStyle(textarea);
    const linea = parseFloat(estilo.lineHeight) || 20;
    const padding = parseFloat(estilo.paddingTop) + parseFloat(estilo.paddingBottom);
    const bordes = parseFloat(estilo.borderTopWidth) + parseFloat(estilo.borderBottomWidth);
    const maximo = linea * LINEAS_MAXIMAS + padding + bordes;

    textarea.style.height = "auto";
    const necesario = textarea.scrollHeight + bordes;
    textarea.style.height = `${Math.min(necesario, maximo)}px`;
    textarea.style.overflowY = necesario > maximo + 1 ? "auto" : "hidden";
}

// Conecta el textarea: autosize al escribir y Enter = enviar (Shift+Enter = salto de línea).
// El textarea se recrea cada vez que se abre la ventana, por eso se marca para no duplicar listeners.
export function iniciarEntrada(textarea, dotnet) {
    if (!textarea || textarea.dataset.pipaIniciado) return;
    textarea.dataset.pipaIniciado = "1";

    textarea.addEventListener("input", () => autoajustar(textarea));

    textarea.addEventListener("keydown", (e) => {
        if (e.key === "Enter" && !e.shiftKey && !e.isComposing) {
            e.preventDefault();
            dotnet.invokeMethodAsync("EnviarDesdeTeclado", textarea.value).catch(() => { });
        }
    });

    autoajustar(textarea);
}
