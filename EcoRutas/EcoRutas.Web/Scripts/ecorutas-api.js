var EcoApi = (function ($) {
    var mensajes = {
        400: "Datos inválidos.",
        401: "Tu sesión expiró. Inicia sesión nuevamente.",
        403: "No tienes permiso para esta acción.",
        404: "No se encontró el recurso.",
        409: "Conflicto: los datos cambiaron."
    };

    function avisar(mensaje, clase) {
        var aviso = $("#aviso")
            .removeClass("text-bg-success text-bg-danger")
            .addClass(clase || "text-bg-success");
        aviso.find(".toast-body").text(mensaje);
        bootstrap.Toast.getOrCreateInstance(aviso[0]).show();
    }

    function llamar(metodo, url, datos) {
        return $.ajax({
            url: window.appBase + url,
            method: metodo,
            data: datos ? JSON.stringify(datos) : null,
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            headers: {
                RequestVerificationToken:
                    $("#apiToken input[name='__RequestVerificationToken']").val()
            }
        }).fail(function (xhr) {
            var mensaje = (xhr.responseJSON && xhr.responseJSON.mensaje)
                || mensajes[xhr.status]
                || "Ocurrió un error inesperado.";
            avisar("Error " + xhr.status + ": " + mensaje, "text-bg-danger");
        });
    }

    return {
        get: function (url) { return llamar("GET", url); },
        post: function (url, datos) { return llamar("POST", url, datos); },
        put: function (url, datos) { return llamar("PUT", url, datos); },
        avisar: avisar
    };
})(jQuery);

// Agregar al carrito (detalle del tour)
$(document).on("submit", "form[action$='/Carrito/Agregar']", function (e) {
    e.preventDefault();
    var form = $(this);
    var boton = form.find("button[type='submit']").prop("disabled", true);

    EcoApi.post("api/carrito", {
        salidaId: Number(form.find("[name='salidaId']").val()),
        cantidad: Number(form.find("[name='cantidad']").val())
    })
        .done(function () {
            window.location.href = window.appBase + "Carrito";
        })
        .fail(function () {
            boton.prop("disabled", false);
        });
});

// Confirmar reserva
$(document).on("submit", "form[action$='/Carrito/Confirmar']", function (e) {
    if (e.isDefaultPrevented()) return;   // hay campos sin llenar
    e.preventDefault();

    var form = $(this);
    var boton = form.find("button[type='submit']").prop("disabled", true);

    var lineas = form.find(".card").map(function () {
        var card = $(this);
        return {
            salidaId: Number(card.find("input[name$='.SalidaId']").val()),
            pasajeros: card.find(".row").map(function () {
                return {
                    nombre: $(this).find("input[name$='.Nombre']").val(),
                    identificacion: $(this).find("input[name$='.Identificacion']").val()
                };
            }).get()
        };
    }).get();

    EcoApi.post("api/reservas", { lineas: lineas })
        .done(function (r) {
            window.location.href = window.appBase + "Reservas/Detalle/" + r.id;
        })
        .fail(function () {
            boton.prop("disabled", false);
        });
});

// Cancelar una salida reservada (Mis reservas)
$(document).on("submit", "form[action$='/Reservas/Cancelar']", function (e) {
    if (e.isDefaultPrevented()) return;   // el usuario no confirmó
    e.preventDefault();

    var form = $(this);
    var boton = form.find("button[type='submit']").prop("disabled", true);
    var id = Number(form.find("[name='detalleId']").val());

    EcoApi.put("api/reservas/detalles/" + id + "/cancelar")
        .done(function () {
            window.location.reload();
        })
        .fail(function () {
            boton.prop("disabled", false);
        });
});