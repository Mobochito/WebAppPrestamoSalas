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

    if (txtMontoCobro) {
        // Ejecutar al cargar para inicializar el saldo
        calcularSaldoYValidar();

        // Recalcular dinámicamente al escribir
        txtMontoCobro.addEventListener("input", calcularSaldoYValidar);
    }

    function calcularSaldoYValidar() {
        //const montoPorCobrar = parseFloat(txtMontoPorCobrar?.value) || 0;
        //const montoPorMora = parseFloat(txtMontoPorMora?.value) || 0;
        //const montoCobro = parseFloat(txtMontoCobro?.value) || 0;


        const montoPorCobrar = parsearNumero(txtMontoPorCobrar?.value);
        const montoPorMora = parsearNumero(txtMontoPorMora?.value);
        const montoCobro = parsearNumero(txtMontoCobro?.value);



        const totalExigible = montoPorCobrar + montoPorMora;
        const saldoCalculado = totalExigible - montoCobro;

        //console.log("1. MontoPorCobrar:", montoPorCobrar);
        //console.log("2. MontoPorMora:", montoPorMora);
        //console.log("3. TotalExigible:", totalExigible);
        //console.log("4. MontoCobro:", montoCobro);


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