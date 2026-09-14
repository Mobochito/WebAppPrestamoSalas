// ============================================================
// 1. FUNCIONES DEFINIDAS PRIMERO (para que estén disponibles)
// ============================================================

// Función para cargar préstamos activos
async function cargarPrestamosActivos(idPersona, cbPersona, cbPrestamoActivo) {
    if (!idPersona) {
        if (cbPrestamoActivo) {
            cbPrestamoActivo.innerHTML = '<option value="">-- Seleccione Persona Primero --</option>';
            cbPrestamoActivo.disabled = true;
        }
        return;
    }

    try {
        if (cbPrestamoActivo) {
            cbPrestamoActivo.innerHTML = '<option value="">Cargando préstamos...</option>';
            cbPrestamoActivo.disabled = true;
        }

        const response = await fetch(`/SolicitudCab/ObtenerPrestamosActivos?idPersona=${idPersona}`);
        if (!response.ok) {
            throw new Error(`Error HTTP: ${response.status}`);
        }
        const data = await response.json();

        if (cbPrestamoActivo) {
            cbPrestamoActivo.innerHTML = '<option value="">-- Seleccione Préstamo Activo --</option>';

            if (data && data.length > 0) {
                data.forEach(item => {
                    let fechaObjeto = new Date(item.fecha);
                    const option = document.createElement("option");
                    option.value = item.id;
                    option.textContent = `N°: ${item.id} | Fecha: ${fechaObjeto.toLocaleDateString('es-ES')} | Monto: $${item.monto.toFixed(2)} | Tasa interés: ${item.porcentajeInteres} %`;
                    cbPrestamoActivo.appendChild(option);
                });
                cbPrestamoActivo.disabled = false;
            } else {
                cbPrestamoActivo.innerHTML = '<option value="">No posee préstamos activos</option>';
                cbPrestamoActivo.disabled = true;
            }
        }
    } catch (error) {
        console.error("Error consultando préstamos activos:", error);
        if (cbPrestamoActivo) {
            cbPrestamoActivo.innerHTML = '<option value="">Error al cargar préstamos</option>';
            cbPrestamoActivo.disabled = true;
        }
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: 'Ocurrió un error al cargar los préstamos activos.'
        });
    }
}

// Función para cargar datos del préstamo activo
async function cargarDatosPrestamoActivo(idSolicitudCab, controls) {
    if (!idSolicitudCab) {
        if (controls) {
            controls.txtMontoAnterior.value = "";
            controls.txtInteres.value = "";
        }
        if (controls && controls.btnCalcularDetalle) {
            controls.btnCalcularDetalle.disabled = true;
        }
        return;
    }

    try {
        const response = await fetch(`/SolicitudCab/ObtenerSolicitud?id=${idSolicitudCab}`);
        if (!response.ok) {
            throw new Error(`Error HTTP: ${response.status}`);
        }
        const data = await response.json();

        if (data && controls) {
            if (controls.btnExpandible) controls.btnExpandible.disabled = false;
            if (controls.txtMontoAnterior) controls.txtMontoAnterior.value = parseFloat(data.monto).toFixed(2);
            if (controls.txtPlazoAnterior) controls.txtPlazoAnterior.value = parseInt(data.plazo);
            if (controls.txtObservacionAnterior) controls.txtObservacionAnterior.value = data.observación || "";
            if (controls.txtInteres) controls.txtInteres.value = parseFloat(data.porcentajeInteres).toFixed(2);

            if (controls.txtFechaAnterior && data.fecha) {
                const d = new Date(data.fecha);
                if (!isNaN(d)) controls.txtFechaAnterior.valueAsDate = d;
            }

            if (controls.cbTipoPlazoAnterior) controls.cbTipoPlazoAnterior.value = data.idTipoPlazo;
            if (controls.cbTipoPlazo) controls.cbTipoPlazo.value = data.idTipoPlazo;
            if (controls.btnCalcularDetalle) controls.btnCalcularDetalle.disabled = false;

            console.log("Datos del préstamo cargados correctamente:", data);
        }
    } catch (error) {
        console.error("Error al obtener detalle del préstamo:", error);
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: 'No se pudieron cargar los datos del préstamo seleccionado.'
        });
    }
}

// Función para obtener préstamo (definida ANTES de ser usada)
async function obtenerPrestamo(id) {
    const idSolicitudCab = id;

    if (!idSolicitudCab) {
        return null;
    }

    try {
        const response0 = await fetch(`/SolicitudCab/ObtenerSolicitud?id=${encodeURIComponent(idSolicitudCab)}`, {
            headers: { 'Accept': 'application/json' }
        });

        console.log('/SolicitudCab/ObtenerSolicitud ->', response0.status, response0.statusText);

        if (!response0.ok) {
            const text = await response0.text();
            console.error('Error en obtenerPrestamo, status:', response0.status, text);
            return null;
        }

        const contentType = response0.headers.get('content-type') || '';
        let data0 = null;
        if (contentType.includes('application/json')) {
            data0 = await response0.json();
        } else {
            const text = await response0.text();
            try {
                data0 = JSON.parse(text);
            } catch {
                console.warn('Respuesta no JSON en obtenerPrestamo:', text);
                return null;
            }
        }

        return data0 ?? null;
    } catch (error) {
        console.error("Error al obtener detalle del préstamo:", error);
        return null;
    }
}

// Función para limpiar formulario
function limpiarFormulario(controls) {
    if (controls) {
        if (controls.txtMontoAnterior) controls.txtMontoAnterior.value = "0";
        if (controls.txtPlazoAnterior) controls.txtPlazoAnterior.value = "0";
        if (controls.cbTipoPlazoAnterior) controls.cbTipoPlazoAnterior.value = "0";
        if (controls.txtInteres) controls.txtInteres.value = "0";
        if (controls.txtObservacionAnterior) controls.txtObservacionAnterior.value = "";
        if (controls.cbTipoPlazo) controls.cbTipoPlazo.value = "0";
        if (controls.txtObservacion) controls.txtObservacion.value = "";
        if (controls.tblDetallesBody) {
            controls.tblDetallesBody.innerHTML = `<tr><td colspan="7" class="text-center text-muted">Seleccione un préstamo activo y presione 'Generar Detalle' para proyectar las cuotas.</td></tr>`;
        }
        if (controls.btnCalcularDetalle) controls.btnCalcularDetalle.disabled = true;
        if (controls.btnGuardarTodo) controls.btnGuardarTodo.disabled = true;
        if (controls.btnExpandible) controls.btnExpandible.disabled = true;
    }
}

// Función para cargar estados del detalle
async function cargarEstadosDetalle() {
    let opcionesEstadosDetalleHtml = "";
    // Si ya los descargamos antes, no volvemos a hacer la petición a la BD
    if (opcionesEstadosDetalleHtml !== "") return opcionesEstadosDetalleHtml;

    try {
        const response = await fetch('/Estado/ObtenerEstadosPorDestino?bstAplicaParaCabecera=false');
        if (!response.ok) {
            throw new Error(`Error HTTP: ${response.status}`);
        }
        const estados = await response.json();

        opcionesEstadosDetalleHtml = estados.map(est =>
            `<option value="${est.id}">${est.nombre}</option>`
        ).join('');

        return opcionesEstadosDetalleHtml;
    } catch (error) {
        console.error("Error al cargar los estados del detalle:", error);
        return '<option value="">-- Error al cargar estados --</option>';
    }
}

// Función para obtener datos del plazo
async function obtenerDatosPlazo(idTipoPlazo) {
    try {
        const response = await fetch(`/SolicitudCab/ObtenerDiasTipoPlazo?idTipoPlazo=${idTipoPlazo}`);
        if (!response.ok) {
            throw new Error(`Error HTTP: ${response.status}`);
        }
        const data = await response.json();
        return data;
    } catch (err) {
        console.error("Error al obtener días del plazo:", err);
        throw err;
    }
}

// ============================================================
// 2. EVENT LISTENER (AHORA LAS FUNCIONES ESTÁN DEFINIDAS)
// ============================================================

document.addEventListener("DOMContentLoaded", async function () {
    // Obtener referencias a los elementos del DOM
    const cbPersona = document.getElementById("cbPersona");
    const cbPrestamoActivo = document.getElementById("cbPrestamoActivo");
    const txtMontoAnterior = document.getElementById("txtMontoAnterior");
    const txtPlazoAnterior = document.getElementById("txtPlazoAnterior");
    const cbTipoPlazoAnterior = document.getElementById("cbTipoPlazoAnterior");
    const txtFechaAnterior = document.getElementById("txtFechaAnterior");
    const txtObservacionAnterior = document.getElementById("txtObservacionAnterior");
    const btnExpandible = document.getElementById("btnExpandible");
    const tblBody = document.querySelector("#tblDetalles tbody");

    const txtInteres = document.getElementById("txtInteres");
    const txtPlazo = document.getElementById("txtPlazo");
    const cbTipoPlazo = document.getElementById("cbTipoPlazo");
    const txtFecha = document.getElementById("txtFecha");
    const txtObservacion = document.getElementById("txtObservacion");

    const btnCalcularDetalle = document.getElementById("btnCalcularDetalle");
    const btnGuardarTodo = document.getElementById("btnGuardarTodo");
    const tblDetallesBody = document.querySelector("#tblDetalles tbody");

    const collapseElement = document.getElementById('expandableContent');
    const idSolicitudCabHidden = document.getElementById("idSolicitudCab");
    const vista = document.getElementById("vista");

    // Crear objeto con todos los controles para pasarlos a las funciones
    const controls = {
        cbPersona,
        cbPrestamoActivo,
        txtMontoAnterior,
        txtPlazoAnterior,
        cbTipoPlazoAnterior,
        txtFechaAnterior,
        txtObservacionAnterior,
        btnExpandible,
        tblBody,
        txtInteres,
        txtPlazo,
        cbTipoPlazo,
        txtFecha,
        txtObservacion,
        btnCalcularDetalle,
        btnGuardarTodo,
        tblDetallesBody
    };

    let cantidadDiasMultiplicador = 0;
    let listaCuotasGeneradas = [];
    let nombreTipoPlazo = "";
    let opcionesEstadosDetalleHtml = "";

  

    // valor numérico seguro (0 si no existe o no es numérico)
    const idVal = idSolicitudCabHidden ? (parseInt(idSolicitudCabHidden.value, 10) || 0) : 0;

    // --- INICIALIZACIÓN ---
    if (idVal > 0) {
        if (cbPersona) cbPersona.disabled = true;
        if (cbPrestamoActivo) cbPrestamoActivo.disabled = true;

        try {
            const responsePrestamo = await obtenerPrestamo(idVal);

            if (responsePrestamo) {
                const idPersona = responsePrestamo.idPersona ?? responsePrestamo.IdPersona ?? responsePrestamo.id_persona ?? responsePrestamo.IdPersona;
                const id = responsePrestamo.id ?? responsePrestamo.Id ?? responsePrestamo.idSolicitudCab ?? responsePrestamo.IdSolicitudCab;

                // PASO 1: Cargar la persona y sus préstamos activos
                if (idPersona && cbPersona) {
                    cbPersona.value = idPersona;
                    await cargarPrestamosActivos(idPersona, cbPersona, cbPrestamoActivo);
                }

                // PASO 2: Cargar los datos del préstamo específico
                if (id && cbPrestamoActivo) {
                    // Esperar un momento para que el combo se actualice
                    await new Promise(resolve => setTimeout(resolve, 200));
                    cbPrestamoActivo.value = id;
                    await cargarDatosPrestamoActivo(id, controls);
                }
            } else {
                console.warn("obtenerPrestamo devolvió null/undefined para id:", idVal);
            }
        } catch (err) {
            console.error("Error al obtener prestamo inicial:", err);
            Swal.fire({
                icon: 'error',
                title: 'Error al cargar datos',
                text: 'No se pudieron cargar los datos del préstamo.'
            });
        }
    } else {
        if (cbPersona) cbPersona.disabled = false;
        if (cbPrestamoActivo) cbPrestamoActivo.disabled = false;
    }

    // --- EVENTOS ---
    if (collapseElement) {
        collapseElement.addEventListener('shown.bs.collapse', function () {
            const icon = document.querySelector('.toggle-icon');
            if (icon) icon.textContent = '▲';
        });

        collapseElement.addEventListener('hidden.bs.collapse', function () {
            const icon = document.querySelector('.toggle-icon');
            if (icon) icon.textContent = '▼';
        });
    }

    // PASO 1 Y 2: Buscar préstamos activos al seleccionar Persona
    if (cbPersona) {
        cbPersona.addEventListener("change", async function (e) {
            const idPersona = e.currentTarget.value;
            limpiarFormulario(controls);
            if (idPersona) {
                await cargarPrestamosActivos(idPersona, cbPersona, cbPrestamoActivo);
            } else {
                if (cbPrestamoActivo) {
                    cbPrestamoActivo.innerHTML = '<option value="">-- Seleccione Persona Primero --</option>';
                    cbPrestamoActivo.disabled = true;
                }
            }
        });
    }

    // PASO 3: Consultar datos del préstamo seleccionado
    if (cbPrestamoActivo) {
        cbPrestamoActivo.addEventListener("change", async function (e) {
            const idSolicitudCab = e.currentTarget.value;
            if (idSolicitudCab) {
                await cargarDatosPrestamoActivo(idSolicitudCab, controls);
            } else {
                limpiarFormulario(controls);
            }
        });
    }

    // PASO 5: Generar detalle de cuotas de la renovación
    if (btnCalcularDetalle) {
        btnCalcularDetalle.addEventListener("click", async function () {
            const montoTotal = parseFloat(document.getElementById("txtMontoAnterior").value);
            const cantidadPlazos = parseInt(document.getElementById("txtPlazo").value);
            const fechaInicialStr = document.getElementById("txtFecha").value;
            const porcentajeInteres = parseFloat(document.getElementById("txtInteres").value);
            const idPersona = parseInt(document.getElementById("cbPersona").value);
            const idTipoPlazo = parseInt(document.getElementById("cbTipoPlazo").value);
            const txtObservacion = document.getElementById("txtObservacion").value;
            const idSolicitudCab = cbPrestamoActivo.value;

            const response = await obtenerDatosPlazo(idTipoPlazo);
            if (response) {
                cantidadDiasMultiplicador = response.dias;
                nombreTipoPlazo = response.nombre;
            } else {
                cantidadDiasMultiplicador = 0;
                nombreTipoPlazo = "";
            }

            if (!montoTotal || !porcentajeInteres || !cantidadPlazos || !fechaInicialStr || cantidadDiasMultiplicador === 0 || !idPersona || !idTipoPlazo || !txtObservacion) {
                Swal.fire({
                    icon: 'warning',
                    title: 'Datos incompletos',
                    text: 'Por favor, complete Fecha de renovación, Cantidad Plazos de renovación, Observación de renovación.'
                });
                return;
            }

            if (porcentajeInteres < 1) {
                Swal.fire({
                    icon: 'warning',
                    title: 'Dato incorrecto',
                    text: 'Porcentaje de interes es menor a 1%.'
                });
                return;
            }

            tblBody.innerHTML = ""; // Limpiar tabla

            // 1. Esperamos a obtener las opciones de estado correctas para el detalle
            const opcionesEstadosHtml = await cargarEstadosDetalle();
            let cantidadCiclo = cantidadPlazos;
            let fechaBase = new Date(fechaInicialStr + 'T00:00:00');
            let interesPorDia = (porcentajeInteres / 100.0) / 30.00;
            let interes = montoTotal * cantidadDiasMultiplicador * interesPorDia;
            let montoPorCuota = 0.0;
            let montoPorCapital = 0.0;

            let totalCapital = 0;
            let totalInteres = 0;
            let totalCuotas = 0;

            if (cantidadDiasMultiplicador === 1) {
                interes = interes * cantidadPlazos;
                cantidadCiclo = cantidadDiasMultiplicador;
            }

            let bstPagadaCapitalAlVencimiento = true;
            let contadorFila = 0;

            try {
                const responseDet = await fetch(`/SolicitudDet/ObtenerDetallesPrestamo?idSolicitudCab=${idSolicitudCab}`);
                if (!responseDet.ok) {
                    throw new Error(`Error HTTP: ${responseDet.status}`);
                }
                const dataDet = await responseDet.json();

                if (dataDet && dataDet.length > 0) {
                    let contadorLineaIncluyeCapital = 0;
                    dataDet.forEach(item => {
                        if (parseFloat(item.capital) > 0) {
                            contadorLineaIncluyeCapital++;
                        }
                    });

                    if (contadorLineaIncluyeCapital > 1) {
                        bstPagadaCapitalAlVencimiento = false;
                    }
                    contadorFila = 0;
                    dataDet.forEach(item => {
                        fechaBase = new Date(item.fecha);
                        let fechaFormateada_ = item.fecha.split('T')[0];

                        if (bstPagadaCapitalAlVencimiento) {
                            item.capital = 0;
                            item.monto = parseFloat(item.capital) + parseFloat(item.interes);
                        }

                        totalCapital += parseFloat(item.capital);
                        totalInteres += parseFloat(item.interes);
                        totalCuotas += parseFloat(item.monto);

                        const restriccionesNumericas = `onkeydown="return ['e','E','+','-'].indexOf(event.key) === -1" oninput="this.value = this.value.replace(/[^0-9.,]/g, '')"`;

                        contadorFila++;
                        const fila_ = `
                    <tr class="detalle-row">
                        <td>${contadorFila}</td>
                        <td><input type="date" class="form-control form-control-sm det-fecha" value="${fechaFormateada_}" disabled></td>
                        <td><input type="number" step="0.01" min="0" class="form-control form-control-sm det-capital" value="${item.capital.toFixed(2)}" ${restriccionesNumericas} disabled></td>
                        <td><input type="number" step="0.01" min="0" class="form-control form-control-sm det-interes" value="${item.interes.toFixed(2)}" ${restriccionesNumericas} disabled></td>
                        <td><input type="number" step="0.01" min="0" class="form-control form-control-sm det-monto" value="${item.monto.toFixed(2)}" ${restriccionesNumericas} disabled></td>
                        <td>
                            <select class="form-select form-select-sm det-estado" disabled>
                                ${opcionesEstadosHtml}
                            </select>
                        </td>
                        <td><input type="text" class="form-control form-control-sm det-obs" value="${item.observacion}" disabled></td>
                        <td style="display: none;"><input type="number" step="0.01" class="form-control form-control-sm det-idRenovacion" value="0"></td>
                        <td style="display: none;"><input type="number" step="0.01" class="form-control form-control-sm det-idSolicitudCab" value="${item.idSolicitudCab}"></td>
                        <td style="display: none;"><input type="number" step="0.01" class="form-control form-control-sm det-id" value="${item.id}"></td>
                    </tr>`;
                        tblBody.insertAdjacentHTML("beforeend", fila_);
                    });
                }
            } catch (error) {
                console.error("Error al obtener detalles del préstamo:", error);
                Swal.fire({
                    icon: 'error',
                    title: 'Error',
                    text: 'No se pudieron cargar los detalles del préstamo.'
                });
                return;
            }

            // 3. Renderizado de filas
            for (let i = 1; i <= cantidadCiclo; i++) {
                fechaBase.setDate(fechaBase.getDate() + cantidadDiasMultiplicador);

                montoPorCapital = 0;
                if (i === cantidadCiclo) {
                    montoPorCapital = montoTotal;
                }
                montoPorCuota = montoPorCapital + interes;

                const fechaFormateada = fechaBase.toISOString().split('T')[0];

                totalCapital += montoPorCapital;
                totalInteres += interes;
                totalCuotas += montoPorCuota;

                const restriccionesNumericas = `onkeydown="return ['e','E','+','-'].indexOf(event.key) === -1" oninput="this.value = this.value.replace(/[^0-9.,]/g, '')"`;
                contadorFila++;

                const fila = `
            <tr class="detalle-row">
                <td>${contadorFila}</td>
                <td><input type="date" class="form-control form-control-sm det-fecha" value="${fechaFormateada}"></td>
                <td><input type="number" step="0.01" min="0" class="form-control form-control-sm det-capital" value="${montoPorCapital.toFixed(2)}" ${restriccionesNumericas}></td>
                <td><input type="number" step="0.01" min="0" class="form-control form-control-sm det-interes" value="${interes.toFixed(2)}" ${restriccionesNumericas}></td>
                <td><input type="number" step="0.01" min="0" class="form-control form-control-sm det-monto" value="${montoPorCuota.toFixed(2)}" ${restriccionesNumericas}></td>
                <td>
                    <select class="form-select form-select-sm det-estado">
                        ${opcionesEstadosHtml}
                    </select>
                </td>
                <td><input type="text" class="form-control form-control-sm det-obs" value="Cuota N° ${contadorFila}"></td>
                <td style="display: none;"><input type="number" step="0.01" class="form-control form-control-sm det-idRenovacion" value="-1"></td>
                <td style="display: none;"><input type="number" step="0.01" class="form-control form-control-sm det-idSolicitudCab" value="${idSolicitudCab}"></td>
                <td style="display: none;"><input type="number" step="0.01" class="form-control form-control-sm det-id" value="0"></td>
            </tr>`;
                tblBody.insertAdjacentHTML("beforeend", fila);
            }

            // 4. Renderizado de la Fila de Totales
            const filaTotal = `
        <tr class="table-dark fw-bold" id="filaTotales">
            <td colspan="2" class="text-end">TOTALES:</td>
            <td id="lblTotalCapital">${totalCapital.toFixed(2)}</td>
            <td id="lblTotalInteres">${totalInteres.toFixed(2)}</td>
            <td id="lblTotalMonto">${totalCuotas.toFixed(2)}</td>
            <td colspan="2"></td>
        </tr>`;

            const tblFoot = document.querySelector("#tblDetalles tfoot");
            if (tblFoot) {
                tblFoot.innerHTML = filaTotal;
            } else {
                tblBody.insertAdjacentHTML("beforeend", filaTotal);
            }
            btnGuardarTodo.disabled = false;
        });
    }

    // GUARDAR COMPLETO
    if (btnGuardarTodo) {
        btnGuardarTodo.addEventListener("click", async function () {
            const filasDetalle = document.querySelectorAll(".detalle-row");

            if (filasDetalle.length === 0) {
                Swal.fire({
                    icon: 'warning',
                    title: 'Detalle vacío',
                    text: 'Debe generar al menos una línea de detalle antes de guardar.'
                });
                return;
            }

            let plazoAcumulado = parseInt(document.getElementById("txtPlazoAnterior").value) + parseInt(document.getElementById("txtPlazo").value);

            const solicitudPayload = {
                Cabecera: {
                    Id: parseInt(document.getElementById("cbPrestamoActivo").value),
                    IdPersona: parseInt(document.getElementById("cbPersona").value),
                    Monto: parseFloat(document.getElementById("txtMontoAnterior").value),
                    Plazo: plazoAcumulado,
                    IdTipoPlazo: parseInt(document.getElementById("cbTipoPlazoAnterior").value),
                    PorcentajeInteres: parseFloat(document.getElementById("txtInteres").value),
                    Fecha: document.getElementById("txtFechaAnterior").value,
                    Observación: document.getElementById("txtObservacionAnterior").value,
                    IdEstado: parseInt(document.getElementById("cbEstado").value),
                    IdProcedenciaCapital: parseInt(document.getElementById("cbProcedenciaCapital").value)
                },
                Detalles: [],
                Renovacion: {
                    IdSolicitudCab: parseInt(document.getElementById("cbPrestamoActivo").value),
                    Plazo: parseInt(document.getElementById("txtPlazo").value),
                    IdTipoPlazo: parseInt(document.getElementById("cbTipoPlazo").value),
                    Observacion: document.getElementById("txtObservacion").value
                },
                Vista: vista ? vista.value : ""
            };

            filasDetalle.forEach(fila => {
                solicitudPayload.Detalles.push({
                    Id: fila.querySelector(".det-id").value,
                    IdSolicitudCab: fila.querySelector(".det-idSolicitudCab").value,
                    Fecha: fila.querySelector(".det-fecha").value,
                    Capital: parseFloat(fila.querySelector(".det-capital").value),
                    Interes: parseFloat(fila.querySelector(".det-interes").value),
                    Monto: parseFloat(fila.querySelector(".det-monto").value),
                    IdEstado: parseInt(fila.querySelector(".det-estado").value),
                    Observacion: fila.querySelector(".det-obs").value,
                    IdRenovacion: parseInt(fila.querySelector(".det-idRenovacion").value)
                });
            });

            try {
                const response = await fetch("/Renovacion/GuardarTransaccion", {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json"
                    },
                    body: JSON.stringify(solicitudPayload)
                });

                if (!response.ok) {
                    throw new Error(`Error HTTP: ${response.status}`);
                }

                const data = await response.json();
                if (data.success) {
                    Swal.fire({
                        icon: 'success',
                        title: 'Éxito',
                        text: 'Renovación guardada con éxito.'
                    }).then(() => {
                        window.location.href = data.redirectToUrl;
                    });
                } else {
                    Swal.fire({
                        icon: 'error',
                        title: 'Error',
                        text: data.message || 'Ocurrió un error al guardar.'
                    });
                }
            } catch (err) {
                console.error("Error en la petición:", err);
                Swal.fire({
                    icon: 'error',
                    title: 'Error',
                    text: 'Ocurrió un error en la comunicación con el servidor.'
                });
            }

        });
    }
});