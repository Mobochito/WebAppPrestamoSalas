document.addEventListener("DOMContentLoaded", function () {
    // =============================================
    // OBTENER REFERENCIAS A LOS ELEMENTOS
    // =============================================
    const txtMontoPorCobrar = document.getElementById("txtMontoPorCobrar");
    const txtMontoPorMora = document.getElementById("txtMontoPorMora");
    const txtMontoCobro = document.getElementById("txtMontoCobro");
    const txtSaldo = document.getElementById("txtSaldo");
    const formCobro = document.getElementById("formCobro");
    const errorMontoCobro = document.getElementById("errorMontoCobro");

    const chkAplicarMora = document.getElementById("chkAplicarMora");
    const lblEstadoMora = document.getElementById("lblEstadoMora");
    const lblTotalExigible = document.getElementById("lblTotalExigible");
    const bloqueMora = document.getElementById("bloqueMora");

    // Valores originales en formato invariante (data-*), con respaldo a los campos ocultos
    const cuotaOriginal = formCobro && formCobro.dataset.cuota !== undefined
        ? parseFloat(formCobro.dataset.cuota) || 0
        : parsearNumero(txtMontoPorCobrar?.value);
    const moraOriginal = formCobro && formCobro.dataset.mora !== undefined
        ? parseFloat(formCobro.dataset.mora) || 0
        : parsearNumero(txtMontoPorMora?.value);

    function obtenerMoraEfectiva() {
        return chkAplicarMora && !chkAplicarMora.checked ? 0 : moraOriginal;
    }

    const diasMora = formCobro ? parseInt(formCobro.dataset.dias, 10) || 0 : 0;
    const txtObservacion = document.getElementById("Observacion");

    function formatearMonto(n) {
        return n.toLocaleString("en-US", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    }

    function textoCondonacion() {
        return `Mora condonada: $${formatearMonto(moraOriginal)} (${diasMora} días de atraso)`;
    }

    function agregarNotaCondonacion() {
        if (!txtObservacion) return;
        const nota = textoCondonacion();
        const actual = txtObservacion.value.trim();
        if (actual.includes(nota)) return;
        txtObservacion.value = actual ? `${actual} | ${nota}` : nota;
    }

    function quitarNotaCondonacion() {
        if (!txtObservacion) return;
        const nota = textoCondonacion();
        let valor = txtObservacion.value;
        if (!valor.includes(nota)) return;
        valor = valor.replace(" | " + nota, "").replace(nota + " | ", "").replace(nota, "");
        txtObservacion.value = valor.trim();
    }

    function aplicarEstadoMora(ajustarMonto) {
        const aplicar = !chkAplicarMora || chkAplicarMora.checked;
        if (lblEstadoMora) lblEstadoMora.textContent = aplicar ? "Mora aplicada" : "Mora condonada";
        if (bloqueMora) bloqueMora.classList.toggle("mora-omitida", !aplicar);
        if (chkAplicarMora) {
            if (aplicar) quitarNotaCondonacion(); else agregarNotaCondonacion();
        }
        if (ajustarMonto && txtMontoCobro) {
            txtMontoCobro.value = (cuotaOriginal + obtenerMoraEfectiva()).toFixed(2);
        }
        calcularSaldoYValidar();
    }

    if (txtMontoCobro) {
        // Al cargar: si no hay monto previo, sugerir cuota + mora efectiva
        if (parsearNumero(txtMontoCobro.value) === 0) {
            txtMontoCobro.value = (cuotaOriginal + obtenerMoraEfectiva()).toFixed(2);
        }
        aplicarEstadoMora(false);

        // Recalcular dinámicamente al escribir
        txtMontoCobro.addEventListener("input", calcularSaldoYValidar);
    }

    if (chkAplicarMora) {
        chkAplicarMora.addEventListener("change", function () {
            aplicarEstadoMora(true);
        });
    }

    function calcularSaldoYValidar() {
        const montoPorCobrar = cuotaOriginal;
        const montoPorMora = obtenerMoraEfectiva();
        const montoCobro = parsearNumero(txtMontoCobro?.value);



        const totalExigible = montoPorCobrar + montoPorMora;
        const saldoCalculado = totalExigible - montoCobro;

        //console.log("1. MontoPorCobrar:", montoPorCobrar);
        //console.log("2. MontoPorMora:", montoPorMora);
        //console.log("3. TotalExigible:", totalExigible);
        //console.log("4. MontoCobro:", montoCobro);


        if (lblTotalExigible) {
            lblTotalExigible.textContent = "$" + totalExigible.toLocaleString("en-US", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
        }

        // Actualizar el campo Saldo visualmente
        if (txtSaldo) {
            txtSaldo.value = saldoCalculado.toFixed(2);
        }

        let esValido = true;
        let mensajeError = "";

        // Reglas de Validación
        if (montoCobro < 0) {
            esValido = false;
            mensajeError = `⚠️ El monto cobrado ($${montoCobro.toFixed(2)}) no puede ser MENOR a CERO.`;
        } else if (montoCobro > totalExigible) {

            esValido = false;
            mensajeError = `⚠️ El monto cobrado ($${montoCobro.toFixed(2)}) no puede ser SUPERIOR al total por cobrar ($${totalExigible.toFixed(2)}).`;
        }


        //console.log("MontoCobro:", montoCobro);
        //console.log("totalExigible:", totalExigible);

        // Renderizado de errores en el elemento HTML de la vista
        if (!esValido) {
            txtMontoCobro.classList.add("is-invalid");
            txtMontoCobro.classList.remove("is-valid");
            if (errorMontoCobro) {
                errorMontoCobro.textContent = mensajeError;
                errorMontoCobro.style.display = "block";
            }
        } else {
            txtMontoCobro.classList.remove("is-invalid");
            txtMontoCobro.classList.add("is-valid");
            if (errorMontoCobro) {
                errorMontoCobro.textContent = "";
                errorMontoCobro.style.display = "none";
            }
        }

        return { esValido };
    }

    if (formCobro) {
        formCobro.addEventListener("submit", function (e) {
            const { esValido } = calcularSaldoYValidar();


            if (!esValido) {
                e.preventDefault();
                txtMontoCobro.focus();
            }
        });
    }


    // =============================================
    // FUNCIÓN AUXILIAR PARA LIMPIAR VALORES
    // =============================================
    function parsearNumero(valor) {
        if (!valor) return 0;
        // Si es string, limpiar formato y convertir a número
        if (typeof valor === 'string') {
            // Eliminar $, espacios, y reemplazar coma por punto
            let limpio = valor.replace(/[^0-9,.-]/g, '');
            limpio = limpio.replace(',', '.');
            return parseFloat(limpio) || 0;
        }
        return typeof valor === 'number' ? valor : 0;
    }


});