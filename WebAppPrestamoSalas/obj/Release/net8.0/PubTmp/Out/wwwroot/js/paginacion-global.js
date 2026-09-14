document.addEventListener("DOMContentLoaded", function () {
    // Inicializar todas las tablas que requieran paginación en el sitio web
    const tablas = document.querySelectorAll(".tabla-paginada");
    tablas.forEach(tabla => inicializarPaginacionTabla(tabla));
});

function inicializarPaginacionTabla_(tabla) {
    // 1. Configuración básica extraída de la tabla o valores por defecto
    const filasPorPagina = parseInt(tabla.getAttribute("data-filas-por-pagina")) || 5;
    const identificadorContenedor = tabla.getAttribute("data-contenedor-paginacion");
    const identificadorEtiqueta = tabla.getAttribute("data-etiqueta-info");
    //const identificadorBuscador = tabla.getAttribute("data-buscador-input"); // NUEVO

    const contenedorPaginacion = document.getElementById(identificadorContenedor);
    const lblInfo = document.getElementById(identificadorEtiqueta);
    //const inputBuscador = document.getElementById(identificadorBuscador);

    if (!contenedorPaginacion) return; // Si no hay botonera configurada, omitir

    const filas = Array.from(tabla.querySelectorAll("tbody tr"));
    const totalFilas = filas.length;
    const totalPaginas = Math.ceil(totalFilas / filasPorPagina);
    let paginaActual = 1;

    // Si no hay registros o caben en una sola página, se oculta la botonera y fin
    if (totalFilas <= filasPorPagina) {
        if (lblInfo) lblInfo.innerText = `Mostrando todos los registros (${totalFilas})`;
        contenedorPaginacion.style.display = "none";
        return;
    }

    // 2. Función interna para renderizar el rango de filas
    function mostrarPagina(pagina) {
        paginaActual = pagina;
        const inicio = (pagina - 1) * filasPorPagina;
        const fin = inicio + filasPorPagina;

        filas.forEach((fila, indice) => {
            fila.style.display = (indice >= inicio && indice < fin) ? "" : "none";
        });

        if (lblInfo) {
            const registroHasta = fin > totalFilas ? totalFilas : fin;
            lblInfo.innerText = `Mostrando del ${inicio + 1} al ${registroHasta} de ${totalFilas} registros`;
        }

        actualizarEstilosBotonera();
    }

    // 3. Crear los botones de navegación en el DOM
    function generarBotonera() {
        contenedorPaginacion.innerHTML = "";

        // Botón Anterior
        const itemAnterior = crearItemPaginacion("«", () => {
            if (paginaActual > 1) mostrarPagina(paginaActual - 1);
        });
        contenedorPaginacion.appendChild(itemAnterior);

        // Botones numéricos
        for (let i = 1; i <= totalPaginas; i++) {
            const itemNumero = crearItemPaginacion(i, () => mostrarPagina(i));
            itemNumero.setAttribute("data-pagina-num", i);
            contenedorPaginacion.appendChild(itemNumero);
        }

        // Botón Siguiente
        const itemSiguiente = crearItemPaginacion("»", () => {
            if (paginaActual < totalPaginas) mostrarPagina(paginaActual + 1);
        });
        contenedorPaginacion.appendChild(itemSiguiente);
    }

    function crearItemPaginacion(texto, eventoClick) {
        const li = document.createElement("li");
        li.className = "page-item";

        const a = document.createElement("a");
        a.className = "page-link";
        a.href = "#";
        a.innerText = texto;

        a.addEventListener("click", function (e) {
            e.preventDefault();
            eventoClick();
        });

        li.appendChild(a);
        return li;
    }

    function actualizarEstilosBotonera() {
        // Quitar clase active a todos los elementos
        contenedorPaginacion.querySelectorAll(".page-item").forEach(el => el.classList.remove("active"));

        // Agregar active a la página actual
        const itemActivo = contenedorPaginacion.querySelector(`[data-pagina-num="${paginaActual}"]`);
        if (itemActivo) itemActivo.classList.add("active");

        // Habilitar/deshabilitar extremos
        const flechaAnterior = contenedorPaginacion.firstChild;
        const flechaSiguiente = contenedorPaginacion.lastChild;

        paginaActual === 1 ? flechaAnterior.classList.add("disabled") : flechaAnterior.classList.remove("disabled");
        paginaActual === totalPaginas ? flechaSiguiente.classList.add("disabled") : flechaSiguiente.classList.remove("disabled");
    }

    // Ejecución inicial
    generarBotonera();
    mostrarPagina(1);
}

function inicializarPaginacionTabla(tabla) {
    // 1. Configuración básica extraída de los atributos data-*
    const filasPorPagina = parseInt(tabla.getAttribute("data-filas-por-pagina")) || 5;
    const identificadorContenedor = tabla.getAttribute("data-contenedor-paginacion");
    const identificadorEtiqueta = tabla.getAttribute("data-etiqueta-info");
    const identificadorBuscador = tabla.getAttribute("data-buscador-input"); // NUEVO

    const contenedorPaginacion = document.getElementById(identificadorContenedor);
    const lblInfo = document.getElementById(identificadorEtiqueta);
    const inputBuscador = document.getElementById(identificadorBuscador);

    if (!contenedorPaginacion) return;

    // Guardamos la referencia de TODAS las filas iniciales de la tabla
    const todasLasFilas = Array.from(tabla.querySelectorAll("tbody tr"));

    // Esta variable almacenará solo las filas que pasen el filtro de búsqueda
    let filasActivas = [...todasLasFilas];
    let paginaActual = 1;

    // 2. Función principal para renderizar la página actual de resultados válidos
    function mostrarPagina(pagina) {
        const totalFilasFiltradas = filasActivas.length;
        const totalPaginas = Math.ceil(totalFilasFiltradas / filasPorPagina) || 1;

        // Ajuste por si el filtro reduce las páginas y quedamos en un índice inexistente
        if (pagina > totalPaginas) pagina = totalPaginas;
        if (pagina < 1) pagina = 1;

        paginaActual = pagina;

        const inicio = (paginaActual - 1) * filasPorPagina;
        const fin = inicio + filasPorPagina;

        // Ocultamos absolutamente todo primero
        todasLasFilas.forEach(f => f.style.display = "none");

        // Mostramos solo las filas que pertenecen a la página actual de la lista filtrada
        filasActivas.forEach((fila, indice) => {
            if (indice >= inicio && indice < fin) {
                fila.style.display = "";
            }
        });

        // Actualizar el texto informativo inferior
        if (lblInfo) {
            if (totalFilasFiltradas === 0) {
                lblInfo.innerText = "No se encontraron registros que coincidan.";
            } else {
                const registroHasta = fin > totalFilasFiltradas ? totalFilasFiltradas : fin;
                lblInfo.innerText = `Mostrando del ${inicio + 1} al ${registroHasta} de ${totalFilasFiltradas} registros (Filtrados de ${todasLasFilas.length})`;
            }
        }

        // Regenerar botones porque el número de páginas pudo haber cambiado
        generarBotonera(totalPaginas);
    }

    // 3. Crear botones numéricos dinámicos
    function generarBotonera(totalPaginas) {
        contenedorPaginacion.innerHTML = "";

        // Si no hay páginas o solo hay una debido al filtro, ocultamos la botonera visualmente
        if (totalPaginas <= 1 && filasActivas.length === todasLasFilas.length) {
            contenedorPaginacion.style.display = "none";
            return;
        } else {
            contenedorPaginacion.style.display = "flex";
        }

        // Botón Anterior
        const itemAnterior = crearItemPaginacion("«", () => {
            if (paginaActual > 1) mostrarPagina(paginaActual - 1);
        });
        contenedorPaginacion.appendChild(itemAnterior);

        // Números
        for (let i = 1; i <= totalPaginas; i++) {
            const itemNumero = crearItemPaginacion(i, () => mostrarPagina(i));
            itemNumero.setAttribute("data-pagina-num", i);
            contenedorPaginacion.appendChild(itemNumero);
        }

        // Botón Siguiente
        const itemSiguiente = crearItemPaginacion("»", () => {
            const totalPaginasActuales = Math.ceil(filasActivas.length / filasPorPagina) || 1;
            if (paginaActual < totalPaginasActuales) mostrarPagina(paginaActual + 1);
        });
        contenedorPaginacion.appendChild(itemSiguiente);

        actualizarEstilosBotonera(totalPaginas);
    }

    function crearItemPaginacion(texto, eventoClick) {
        const li = document.createElement("li");
        li.className = "page-item";
        const a = document.createElement("a");
        a.className = "page-link";
        a.href = "#";
        a.innerText = texto;
        a.addEventListener("click", function (e) {
            e.preventDefault();
            eventoClick();
        });
        li.appendChild(a);
        return li;
    }

    function actualizarEstilosBotonera(totalPaginas) {
        contenedorPaginacion.querySelectorAll(".page-item").forEach(el => el.classList.remove("active"));

        const itemActivo = contenedorPaginacion.querySelector(`[data-pagina-num="${paginaActual}"]`);
        if (itemActivo) itemActivo.classList.add("active");

        const flechaAnterior = contenedorPaginacion.firstChild;
        const flechaSiguiente = contenedorPaginacion.lastChild;

        if (flechaAnterior) paginaActual === 1 ? flechaAnterior.classList.add("disabled") : flechaAnterior.classList.remove("disabled");
        if (flechaSiguiente) paginaActual === totalPaginas ? flechaSiguiente.classList.add("disabled") : flechaSiguiente.classList.remove("disabled");
    }

    // 4. NUEVO: Lógica del Filtro de Búsqueda en tiempo real
    if (inputBuscador) {
        inputBuscador.addEventListener("input", function () {
            const textoBusqueda = this.value.toLowerCase().trim();

            if (textoBusqueda === "") {
                // Si el buscador está vacío, todas las filas vuelven a estar activas
                filasActivas = [...todasLasFilas];
            } else {
                // Filtramos las filas verificando si el texto está en alguna de las celdas (td)
                filasActivas = todasLasFilas.filter(fila => {
                    const textoFila = fila.innerText.toLowerCase();
                    return textoFila.includes(textoBusqueda);
                });
            }

            // Regresamos a la página 1 del nuevo set filtrado de datos
            mostrarPagina(1);
        });
    }

    // Carga inicial
    mostrarPagina(1);
}