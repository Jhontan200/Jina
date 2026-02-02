/**
 * edicion-usuario.js
 * Versión optimizada con validación asíncrona y limpieza de inputs.
 */
function inicializarEdicionUsuario(config) {
    const { urlVerificarCI, ciActual } = config;

    const $form = $("#formRegistro");
    const $btnSubmit = $("#btnSubmit");
    const $ciInput = $("#DatosPersonales_CI");
    const $passInput = $("#PasswordTemporal");
    const $confirmInput = $("#ConfirmarPassword");

    window.togglePass = function (btn) {
        const input = btn.closest('.relative').querySelector('input');
        const icon = btn.querySelector('span');
        const isPass = input.type === "password";
        input.type = isPass ? "text" : "password";
        icon.textContent = isPass ? "visibility_off" : "visibility";
    };

    $(document).ready(function () {
        // 0. Configuración de JQuery Validate
        if ($.validator && $.validator.unobtrusive) {
            $.validator.unobtrusive.parse($form);
            const settings = $form.validate().settings;

            // Ignorar contraseñas en la validación nativa de jQuery
            settings.ignore = "#PasswordTemporal, #ConfirmarPassword";
            settings.onkeyup = false;
            settings.onfocusout = function (element) {
                $(element).valid();
                checkFormStatus();
            };
        }

        // 1. BLOQUEO NÚMEROS
        $(".solo-numeros").on("keypress", function (e) {
            if (e.which < 48 || e.which > 57) return false;
        }).on("input paste", function () {
            let self = $(this);
            setTimeout(() => {
                let val = self.val().replace(/[^0-9]/g, '');
                if (self.val() !== val) self.val(val);
                checkFormStatus();
            }, 5);
        });

        // 2. BLOQUEO LETRAS
        $(".solo-letras").on("keypress", function (e) {
            let regex = new RegExp("^[a-zA-ZáéíóúÁÉÍÓÚñÑ ]+$");
            let str = String.fromCharCode(!e.charCode ? e.which : e.charCode);
            if (regex.test(str)) return true;
            e.preventDefault();
            return false;
        }).on("input paste", function () {
            let self = $(this);
            setTimeout(() => {
                let val = self.val().replace(/[^a-zA-ZáéíóúÁÉÍÓÚñÑ ]/g, '');
                if (self.val() !== val) self.val(val);
                checkFormStatus();
            }, 5);
        });

        // 3. LÓGICA DE ESTADO DEL FORMULARIO
        function checkFormStatus() {
            const pass = $passInput.val() || "";
            const confirm = $confirmInput.val() || "";
            const ci = $ciInput.val() || "";
            const hasCiError = $("#error-ci").text().trim() !== "";

            let passValid = true;

            // Validación de CI mínimo (7 dígitos)
            const ciValid = ci.length >= 7;

            // Lógica de Contraseña
            if (pass.length > 0 || confirm.length > 0) {
                if (pass !== confirm) {
                    $("#error-confirm-pass").text("LAS CONTRASEÑAS NO COINCIDEN");
                    passValid = false;
                } else if (pass.length < 8) {
                    $("#error-confirm-pass").text("MÍNIMO 8 CARACTERES");
                    passValid = false;
                } else {
                    $("#error-confirm-pass").text("");
                    passValid = true;
                }
            } else {
                $("#error-confirm-pass").text("");
                passValid = true;
            }

            const isJQueryValid = $form.validate().checkForm();

            // Bloqueo estricto del botón
            if (hasCiError || !isJQueryValid || !passValid || !ciValid) {
                $btnSubmit.prop("disabled", true).addClass("opacity-50 cursor-not-allowed");
            } else {
                $btnSubmit.prop("disabled", false).removeClass("opacity-50 cursor-not-allowed");
            }
        }

        // 4. VERIFICACIÓN DE CI
        $ciInput.on("blur", function () {
            const ci = $(this).val();
            const $error = $("#error-ci");

            if (ci.length >= 7 && ci !== ciActual) {
                // Deshabilitar botón mientras consulta
                $btnSubmit.prop("disabled", true).addClass("opacity-50");

                $.get(urlVerificarCI, { ci: ci }, function (disponible) {
                    if (!disponible) {
                        $ciInput.addClass("border-red-500 bg-red-50/30");
                        $error.text("ESTE CI YA ESTÁ REGISTRADO POR OTRO USUARIO.");
                    } else {
                        $ciInput.removeClass("border-red-500 bg-red-50/30");
                        $error.text("");
                    }
                    checkFormStatus();
                });
            } else if (ci.length > 0 && ci.length < 7) {
                $error.text("EL CI DEBE TENER AL MENOS 7 DÍGITOS.");
                $ciInput.addClass("border-red-500");
                checkFormStatus();
            } else {
                $ciInput.removeClass("border-red-500 bg-red-50/30");
                $error.text("");
                checkFormStatus();
            }
        });

        // 5. NUEVA LÓGICA DE ALERTAS (CONFIRMACIÓN)
        $form.on("submit", function (e) {
            // Solo preguntamos si el botón NO está deshabilitado
            if (!$btnSubmit.prop("disabled")) {
                if (!confirm("¿Está seguro de que desea guardar los cambios realizados?")) {
                    e.preventDefault();
                    return false;
                }
            }
        });

        $(document).on("click", "#btnCancelar", function (e) {
            if (!confirm("¿Desea salir? Los cambios que no haya guardado se perderán.")) {
                e.preventDefault();
            }
        });

        // Eventos adicionales
        $passInput.add($confirmInput).on("input", checkFormStatus);

        // Llamada inicial
        checkFormStatus();
    });
}