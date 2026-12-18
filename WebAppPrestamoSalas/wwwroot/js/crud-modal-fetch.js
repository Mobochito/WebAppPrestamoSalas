window.initCrudModalList = function (config) {
    var cfg = config || {};
    var messageDurationMs = cfg.messageDurationMs || 3000;

    function byId(id) {
        return document.getElementById(id);
    }

    function limpiarError(errorId) {
        if (!errorId) return;
        var errorBox = byId(errorId);
        if (!errorBox) return;
        errorBox.classList.add('d-none');
        errorBox.innerHTML = '';
    }

    function mostrarError(errorId, message, errors) {
        var errorBox = byId(errorId);
        if (!errorBox) return;

        var html = '<p class="mb-1">' + (message || 'Ocurrió un error.') + '</p>';
        if (Array.isArray(errors) && errors.length > 0) {
            html += '<ul class="mb-0">';
            errors.forEach(function (item) {
                html += '<li>' + item + '</li>';
            });
            html += '</ul>';
        }

        errorBox.innerHTML = html;
        errorBox.classList.remove('d-none');
    }

    function ocultarAlerta(alerta) {
        if (!alerta) return;
        alerta.classList.add('fade');
        alerta.classList.remove('show');
        setTimeout(function () {
            if (alerta.parentNode) {
                alerta.parentNode.removeChild(alerta);
            }
        }, 250);
    }

    function mostrarMensajeGlobal(tipo, texto) {
        if (!cfg.messageContainerId) return;

        var contenedor = byId(cfg.messageContainerId);
        if (!contenedor) return;

        var clase = tipo === 'error' ? 'alert-danger' : 'alert-success';
        contenedor.innerHTML = '<div class="alert ' + clase + ' fade show" role="alert">' + texto + '</div>';

        var alerta = contenedor.querySelector('.alert');
        if (!alerta) return;

        setTimeout(function () {
            ocultarAlerta(alerta);
        }, messageDurationMs);
    }

    function mapDataValue(rawValue, mode) {
        if (mode === 'boolStringToChecked') {
            return (rawValue || '').toLowerCase() === 'true';
        }
        if (mode === 'boolToValue') {
            return (rawValue || '').toLowerCase() === 'true' ? 'true' : 'false';
        }
        return rawValue || '';
    }

    function applyShowMap(trigger, showMap) {
        if (!trigger || !Array.isArray(showMap)) return;

        showMap.forEach(function (map) {
            var target = byId(map.targetId);
            if (!target) return;

            var rawValue = trigger.getAttribute('data-' + map.dataAttr);
            var mappedValue = mapDataValue(rawValue, map.mode);

            if (map.mode === 'text') {
                target.textContent = mappedValue;
                return;
            }

            if (map.mode === 'boolStringToChecked') {
                target.checked = mappedValue;
                return;
            }

            target.value = mappedValue;
        });
    }

    async function refrescarListadoDesdeServidor() {
        if (!cfg.listUrl || !cfg.listContainerId) return;

        var response = await fetch(cfg.listUrl, { method: 'GET', headers: { 'X-Requested-With': 'Fetch' } });
        if (!response.ok) {
            throw new Error('No se pudo actualizar el listado.');
        }

        var html = await response.text();
        var doc = new DOMParser().parseFromString(html, 'text/html');

        var nuevoContenido = doc.getElementById(cfg.listContainerId);
        var contenidoActual = byId(cfg.listContainerId);
        if (nuevoContenido && contenidoActual) {
            contenidoActual.innerHTML = nuevoContenido.innerHTML;
        }

        var counterSelector = cfg.counterSelector || '.contador-registros';
        var nuevoContador = doc.querySelector(counterSelector);
        var contadorActual = document.querySelector(counterSelector);
        if (nuevoContador && contadorActual) {
            contadorActual.textContent = nuevoContador.textContent;
        }

        var tableSelector = cfg.tableSelector || '.tabla-paginada';
        var tabla = document.querySelector(tableSelector);
        if (tabla && typeof inicializarPaginacionTabla === 'function') {
            inicializarPaginacionTabla(tabla);
        }
    }

    async function enviarFormularioFetch(formConfig, form) {
        limpiarError(formConfig.errorId);

        if (!form.checkValidity()) {
            form.reportValidity();
            return;
        }

        var submitButton = form.querySelector('button[type="submit"]');
        var textoOriginal = submitButton ? submitButton.textContent : '';

        if (submitButton) {
            submitButton.disabled = true;
            submitButton.textContent = 'Procesando...';
        }

        try {
            var response = await fetch(form.action, {
                method: 'POST',
                body: new FormData(form),
                headers: { 'X-Requested-With': 'Fetch' }
            });

            var contentType = response.headers.get('content-type') || '';
            if (!contentType.includes('application/json')) {
                throw new Error('Respuesta inesperada del servidor.');
            }

            var result = await response.json();
            if (result && result.success) {
                var modal = form.closest('.modal');
                if (modal) {
                    var instancia = bootstrap.Modal.getInstance(modal);
                    if (instancia) instancia.hide();
                }

                await refrescarListadoDesdeServidor();
                mostrarMensajeGlobal('success', result.message || 'Operación completada correctamente.');
                return;
            }

            mostrarError(formConfig.errorId,
                result && result.message ? result.message : 'No se pudo completar la operación.',
                result ? result.errors : null);
        } catch (_) {
            mostrarError(formConfig.errorId, 'Ocurrió un error de comunicación con el servidor. Intente nuevamente.');
        } finally {
            if (submitButton) {
                submitButton.disabled = false;
                submitButton.textContent = textoOriginal;
            }
        }
    }

    (cfg.forms || []).forEach(function (formConfig) {
        var form = byId(formConfig.formId);
        if (!form) return;

        form.addEventListener('submit', function (event) {
            event.preventDefault();
            enviarFormularioFetch(formConfig, form);
        });
    });

    (cfg.modals || []).forEach(function (modalConfig) {
        var modal = byId(modalConfig.modalId);
        if (!modal) return;

        modal.addEventListener('show.bs.modal', function (event) {
            applyShowMap(event.relatedTarget, modalConfig.showMap);
        });

        modal.addEventListener('shown.bs.modal', function () {
            limpiarError(modalConfig.errorId);

            if (modalConfig.resetFormId) {
                var form = byId(modalConfig.resetFormId);
                if (form) form.reset();
            }

            if (modalConfig.focusId) {
                var focusTarget = byId(modalConfig.focusId);
                if (focusTarget) {
                    focusTarget.focus();
                    if (modalConfig.selectOnFocus && typeof focusTarget.select === 'function') {
                        focusTarget.select();
                    }
                }
            }
        });
    });

    if (cfg.messageContainerId) {
        var alertaInicial = document.querySelector('#' + cfg.messageContainerId + ' .alert');
        if (alertaInicial) {
            setTimeout(function () {
                ocultarAlerta(alertaInicial);
            }, messageDurationMs);
        }
    }
};
