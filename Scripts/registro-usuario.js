function inicializarRegistroUsuario(config) {
    const { esAdmin, urlVerificarCI, urlIndex, esNuevo } = config;

    // 1. TRADUCCIÓN GLOBAL AL ESPAÑOL
    // Esto sobrescribe el mensaje "This field is required" por el de abajo.
    if ($.validator) {
        $.extend($.validator.messages, {
            required: "ESTE CAMPO ES OBLIGATORIO",
            remote: "POR FAVOR, CORRIGE ESTE CAMPO",
            email: "INGRESE UN CORREO ELECTRÓNICO VÁLIDO",
            url: "INGRESE UNA URL VÁLIDA",
            date: "INGRESE UNA FECHA VÁLIDA",
            number: "INGRESE UN NÚMERO VÁLIDO",
            digits: "INGRESE SOLO DÍGITOS",
            equalTo: "LAS CONTRASEÑAS NO COINCIDEN",
            maxlength: $.validator.format("MÁXIMO {0} CARACTERES"),
            minlength: $.validator.format("MÍNIMO {0} CARACTERES")
        });
    }

    // Función global para el botón de ojo
    window.togglePass = function (btn) {
        const input = btn.previousElementSibling;
        const icon = btn.querySelector('span');
        const isPass = input.type === "password";
        input.type = isPass ? "text" : "password";
        icon.textContent = isPass ? "visibility_off" : "visibility";
    };

    $(document).ready(function () {
        const $form = $("#formRegistro");
        const $btnSubmit = $("#btnSubmit");

        if ($.validator && $.validator.unobtrusive) {
            $.validator.unobtrusive.parse($form);
            const settings = $form.validate().settings;
            settings.onkeyup = false;
            settings.onfocusout = function (element) {
                $(element).valid();
                checkFormStatus();
            };
        }

        function checkFormStatus() {
            const hasCiError = $("#error-ci").text().trim() !== "";
            const hasEmailError = $("#error-correo-custom").text().trim() !== "";
            const pass = $("#PasswordTemporal").val() || "";
            const confirm = $("#ConfirmarPassword").val() || "";

            const passMatch = (pass === confirm);

            // VALIDACIÓN DE CONTRASEÑA OBLIGATORIA
            let passValid = true;
            if (esNuevo) {
                // Registro: 8 caracteres y coincidencia obligatoria
                passValid = (pass.length === 8 && passMatch);
            } else {
                // Edición: opcional, pero si escriben, validar 8 y coincidencia
                if (pass.length > 0 || confirm.length > 0) {
                    passValid = (pass.length === 8 && passMatch);
                } else {
                    passValid = true;
                }
            }

            // Mostrar error visual de coincidencia
            if (pass.length > 0 && confirm.length > 0 && pass !== confirm) {
                $("#error-confirm-pass").text("LAS CONTRASEÑAS NO COINCIDEN");
            } else {
                $("#error-confirm-pass").text("");
            }

            const isJQueryValid = $form.validate().checkForm();

            // Bloqueo del botón
            if (hasCiError || hasEmailError || !isJQueryValid || !passValid) {
                $btnSubmit.prop("disabled", true).addClass("opacity-50 cursor-not-allowed");
            } else {
                $btnSubmit.prop("disabled", false).removeClass("opacity-50 cursor-not-allowed");
            }
        }

        // Eventos de entrada
        $(".solo-numeros").on("keypress", function (e) {
            if (e.which < 48 || e.which > 57) return false;
        }).on("input paste", function () {
            let self = $(this);
            setTimeout(() => {
                let val = self.val().replace(/[^0-9]/g, '');
                if (self.val() !== val) self.val(val);
                checkFormStatus();
            }, 1);
        });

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
            }, 1);
        });

        // Verificación de CI
        $("#DatosPersonales_CI").on("blur", function () {
            const ci = $(this).val();
            const $input = $(this);
            const $error = $("#error-ci");

            if (ci.length > 0) {
                $.get(urlVerificarCI, { ci: ci }, function (disponible) {
                    if (!disponible) {
                        $input.addClass("border-red-500 bg-red-50/30");
                        $error.text("ESTE CI YA ESTÁ REGISTRADO.");
                    } else {
                        $input.removeClass("border-red-500 bg-red-50/30");
                        $error.text("");
                    }
                    checkFormStatus();
                });
            }
        });

        // Verificación de Correo por Rol
        $("#Usuario_Correo").on("blur", function () {
            const correo = $(this).val().toLowerCase();
            const $input = $(this);
            const $error = $("#error-correo-custom");
            let msg = "";

            if (correo.length > 0) {
                if (esAdmin && !correo.endsWith("@jina.com")) {
                    msg = "LOS ADMINS DEBEN USAR @JINA.COM";
                } else if (!esAdmin && correo.endsWith("@jina.com")) {
                    msg = "LOS CLIENTES NO PUEDEN USAR @JINA.COM";
                }
            }

            if (msg !== "") {
                $input.addClass("border-red-500 bg-red-50/30");
                $error.text(msg);
            } else {
                $input.removeClass("border-red-500 bg-red-50/30");
                $error.text("");
            }
            checkFormStatus();
        });

        $("#PasswordTemporal, #ConfirmarPassword").on("input", checkFormStatus);

        checkFormStatus();
    });
}