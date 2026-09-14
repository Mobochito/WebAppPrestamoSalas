document.addEventListener("DOMContentLoaded", function () {
    const cbTipoPlazo = document.getElementById("cbTipoPlazo");
    const btnCalcular = document.getElementById("btnCalcularDetalle");
    const btnGuardar = document.getElementById("btnGuardarTodo");
    const tblBody = document.querySelector("#tblDetalles tbody");

    let cantidadDiasMultiplicador = 0;
    let nombreTipoPlazo= ""

    // Variable global dentro del script para almacenar el HTML de los estados del detalle una sola vez
    let opcionesEstadosDetalleHtml = "";

    // 1. Detectar cambio de Tipo Plazo para saber cuántos días representa
    cbTipoPlazo.addEventListener("change", function () {
        const idTipoPlazo = this.value;
        if (!idTipoPlazo) {
            cantidadDiasMultiplicador = 0;
            nombreTipoPlazo = "";
            return;
        }

        // Consultar al servidor cuántos días tiene este tipo de plazo
        fetch(`/SolicitudCab/ObtenerDiasTipoPlazo?idTipoPlazo=${idTipoPlazo}`)
            .then(res => res.json())
            .then(data => {
                cantidadDiasMultiplicador = data.dias;
                nombreTipoPlazo = data.nombre;
            })
            .catch(err => console.error("Error al obtener días del plazo:", err));
    });

    // 2. Lógica para generar las filas de detalle automáticamente
    btnCalcular.addEventListener("click", async function () {
        const montoTotal = parseFloat(document.getElementById("txtMonto").value);
        const cantidadPlazos = parseInt(document.getElementById("txtPlazo").value);
        const fechaInicialStr = document.getElementById("txtFecha").value;
        const porcentajeInteres = parseFloat(document.getElementById("txtInteres").value);
        const idPersona = parseInt(document.getElementById("cbPersona").value);
        const idTipoPlazo = parseInt(document.getElementById("cbTipoPlazo").value);
        const idEstado = parseInt(document.getElementById("cbEstado").value);
        const idProcedenciaCapital = parseInt(document.getElementById("cbProcedenciaCapital").value);

        if (!montoTotal || !porcentajeInteres || !cantidadPlazos || !fechaInicialStr || cantidadDiasMultiplicador === 0 || !idPersona || !idTipoPlazo || !idEstado || !idProcedenciaCapital) {
            // Usar SweetAlert2 para mostrar advertencia
            Swal.fire({
                icon: 'warning',
                title: 'Datos incompletos',
                text: 'Por favor, complete Persona, Monto, Cantidad de Plazos, Tipo de Plazo, porcentaje interés, Fecha y Estado.'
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
        //console.log("Porcentaje:", porcentajeInteres);
        tblBody.innerHTML = ""; // Limpiar tabla

        // 1. Esperamos a obtener las opciones de estado correctas para el detalle
        const opcionesEstadosHtml = await cargarEstadosDetalle();

     

        let cantidadCiclo = cantidadPlazos;
        let fechaBase = new Date(fechaInicialStr + 'T00:00:00');
        let interesPorDia = (porcentajeInteres / 100.0) / 30.00; //OK
        let interes = montoTotal * cantidadDiasMultiplicador * interesPorDia; //OK
        let montoPorCuota = 0.0;
        let montoPorCapital = 0.0;

        // Variables para acumular los totales
        let totalCapital = 0;
        let totalInteres = 0;
        let totalCuotas = 0;
        

        if (cantidadDiasMultiplicador === 1) {
            interes = interes * cantidadPlazos;
            cantidadCiclo = cantidadDiasMultiplicador;
            
        }

       
        // 3. Renderizado de filas
        for (let i = 1; i <= cantidadCiclo; i++) {
            // Calcular fecha sumando los días proporcionales (ej: si son semanas sumará de 7 en 7)
            if (cantidadDiasMultiplicador === 1) {
                fechaBase.setDate(fechaBase.getDate() + cantidadPlazos);
            } else {
                fechaBase.setDate(fechaBase.getDate() + cantidadDiasMultiplicador);
            }

            

            montoPorCapital = 0;

            if (i === cantidadCiclo) {
                montoPorCapital = montoTotal;
            } 
            montoPorCuota = montoPorCapital + interes;

            const fechaFormateada = fechaBase.toISOString().split('T')[0];
            // ${document.getElementById("cbEstado").innerHTML}

            // Acumular los totales en cada iteración
            totalCapital += montoPorCapital;
            totalInteres += interes;
            totalCuotas += montoPorCuota;

            // Atributos de restricción contra strings:
            // onkeydown: Bloquea 'e', 'E', '+', '-' que HTML5 permite por defecto en type="number"
            // oninput: Remueve caracteres no válidos si intentan pegar texto
            //const restriccionesNumericas = `onkeydown="return ['e','E','+','-'].indexOf(event.key) === -1" oninput="this.value = this.value.replace(/[^0-9.]/g, '')"`;
            const restriccionesNumericas = `onkeydown="return ['e','E','+','-'].indexOf(event.key) === -1" oninput="this.value = this.value.replace(/[^0-9.,]/g, '')"`;

           
            const fila = `
            <tr class="detalle-row">
                <td>${i}</td>
                <td><input type="date" class="form-control form-control-sm det-fecha" value="${fechaFormateada}"></td>
                <td><input type="number" step="0.01" min="0" class="form-control form-control-sm det-capital" value="${montoPorCapital.toFixed(2)}" ${restriccionesNumericas}></td>
                <td><input type="number" step="0.01" min="0" class="form-control form-control-sm det-interes" value="${interes.toFixed(2)}" ${restriccionesNumericas}></td>
                <td><input type="number" step="0.01" min="0" class="form-control form-control-sm det-monto" value="${montoPorCuota.toFixed(2)}" ${restriccionesNumericas}></td>
                <td>
                    <select class="form-select form-select-sm det-estado">
                        ${opcionesEstadosHtml}
                    </select>
                </td>
                <td><input type="text" class="form-control form-control-sm det-obs" value="Cuota N° ${i}"></td>
                <td style="display: none;"><input type="number" step="0.01" class="form-control form-control-sm det-idRenovacion" value="0"></td>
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

        // Si tu tabla usa tfoot, lo insertamos ahí, de lo contrario al final del tbody
        const tblFoot = document.querySelector("#tblDetalles tfoot");
        if (tblFoot) {
            tblFoot.innerHTML = filaTotal;
        } else {
            tblBody.insertAdjacentHTML("beforeend", filaTotal);
        }

        // 5. Asignar escucha de cambios para recalculado dinámico si el usuario edita un input
        document.querySelectorAll(".det-capital, .det-interes, .det-monto").forEach(input => {
            input.addEventListener("input", recalcularTotalesTabla);
        });

    });

    /**
   * Función auxiliar para convertir valores ingresados con comas o puntos a float de JS
   */
    function parsearNumeroSeguro(valorTexto) {
        if (!valorTexto) return 0;
        // Si viene con formato tipo "1,250.50" o "1.250,50", normalizamos la coma a punto o quitamos miles
        // Reemplaza comas que se usaron como separador decimal
        let valorLimpio = valorTexto.toString().replace(/,/g, '.');
        return parseFloat(valorLimpio) || 0;
    }

    function recalcularTotalesTabla() {
        let sumCapital = 0;
        let sumInteres = 0;
        let sumMonto = 0;

        document.querySelectorAll(".detalle-row").forEach(fila => {
            const cap = parsearNumeroSeguro(fila.querySelector(".det-capital").value);
            const inte = parsearNumeroSeguro(fila.querySelector(".det-interes").value);

            const cuotaInput = fila.querySelector(".det-monto");
            const cuotaVal = cap + inte;
            cuotaInput.value = cuotaVal.toFixed(2);

            sumCapital += cap;
            sumInteres += inte;
            sumMonto += cuotaVal;
        });

        const lblCap = document.getElementById("lblTotalCapital");
        const lblInt = document.getElementById("lblTotalInteres");
        const lblMon = document.getElementById("lblTotalMonto");

        if (lblCap) lblCap.innerText = sumCapital.toFixed(2);
        if (lblInt) lblInt.innerText = sumInteres.toFixed(2);
        if (lblMon) lblMon.innerText = sumMonto.toFixed(2);
    }

    // 3. Empaquetar todo en JSON y enviarlo al Servidor
    btnGuardar.addEventListener("click", function () {
        const filasDetalle = document.querySelectorAll(".detalle-row");

        if (filasDetalle.length === 0) {
            Swal.fire({
                icon: 'warning',
                title: 'Detalle vacío',
                text: 'Debe generar al menos una línea de detalle antes de guardar.'
            });
            return;
        }

        // Armamos el objeto Cabecera
        const solicitudPayload = {
            Cabecera: {
                IdPersona: parseInt(document.getElementById("cbPersona").value),
                Monto: parseFloat(document.getElementById("txtMonto").value),
                Plazo: parseInt(document.getElementById("txtPlazo").value),
                IdTipoPlazo: parseInt(document.getElementById("cbTipoPlazo").value),
                PorcentajeInteres: parseFloat(document.getElementById("txtInteres").value),
                Fecha: document.getElementById("txtFecha").value,
                Observación: document.getElementById("txtObservacion").value,
                IdEstado: parseInt(document.getElementById("cbEstado").value),
                IdProcedenciaCapital: parseInt(document.getElementById("cbProcedenciaCapital").value)
            },
            Detalles: []
        };

        // Recorremos las filas dinámicas de la tabla para el Detalle
        filasDetalle.forEach(fila => {
            solicitudPayload.Detalles.push({
                Fecha: fila.querySelector(".det-fecha").value,
                Capital: parseFloat(fila.querySelector(".det-capital").value),
                Interes: parseFloat(fila.querySelector(".det-interes").value),
                Monto: parseFloat(fila.querySelector(".det-monto").value),
                IdEstado: parseInt(fila.querySelector(".det-estado").value),
                Observacion: fila.querySelector(".det-obs").value,
                IdRenovacion: parseInt(fila.querySelector(".det-idRenovacion").value)
            });
        });

       

        // Petición POST asíncrona
        fetch("/SolicitudCab/GuardarTransaccional", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(solicitudPayload)
        })
            .then(res => res.json())
            .then(data => {
                if (data.success) {
                    Swal.fire({
                        icon: 'success',
                        title: 'Éxito',
                        text: 'Solicitud guardada con éxito.'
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
            })
            .catch(err => {
                console.error("Error en la petición:", err);
                Swal.fire({
                    icon: 'error',
                    title: 'Error',
                    text: 'Ocurrió un error en la comunicación con el servidor.'
                });
            });
    });

    // Nueva función para consultar los estados filtrados
    async function cargarEstadosDetalle() {
        // Si ya los descargamos antes, no volvemos a hacer la petición a la BD
        if (opcionesEstadosDetalleHtml !== "") return opcionesEstadosDetalleHtml;

        try {
            // Consultamos los estados que NO aplican para cabecera (es decir, aplican para detalle)
            const response = await fetch('/Estado/ObtenerEstadosPorDestino?bstAplicaParaCabecera=false');
            const estados = await response.json();

            // Mapeamos el array de estados a elementos <option> en una cadena de texto
            opcionesEstadosDetalleHtml = estados.map(est =>
                `<option value="${est.id}">${est.nombre}</option>`
            ).join('');

            return opcionesEstadosDetalleHtml;
        } catch (error) {
            console.error("Error al cargar los estados del detalle:", error);
            // Si falla, devolvemos una opción por defecto para no romper el flujo
            return '<option value="">-- Error al cargar estados --</option>';
        }
    }


    /**
     * Busca un TipoPlazo por su ID y devuelve la cantidad de días correspondientes.
     * @param {number} idTipoPlazo - El ID del tipo de plazo a consultar.
     * @returns {Promise<number>} La cantidad de días del plazo. Retorna 0 si no se encuentra o hay un error.
     */
    async function obtenerDiasTipoPlazoAsync(idTipoPlazo) {
        // Validación inicial por si el ID no es un número válido o está vacío
        if (!idTipoPlazo || isNaN(idTipoPlazo)) {
            console.warn("ID de TipoPlazo no válido provisto.");
            return 0;
        }

        try {
            // Realizamos la petición asíncrona al endpoint
            const respuesta = await fetch(`/TipoPlazo/ObtenerDiasPorId?id=${idTipoPlazo}`);

            // Verificamos si la respuesta HTTP es correcta (status 200-299)
            if (!respuesta.ok) {
                throw new Error(`Error en la petición: ${respuesta.status} ${respuesta.statusText}`);
            }

            const data = await respuesta.json();

            if (data.success) {
                return parseInt(data.dias) || 0;
            } else {
                console.error("El servidor respondió sin éxito:", data.message);
                return 0;
            }
        } catch (error) {
            console.error("Error al consultar la cantidad de días del TipoPlazo:", error);
            return 0; // Retorno seguro por defecto ante fallos de conexión
        }
    }

});