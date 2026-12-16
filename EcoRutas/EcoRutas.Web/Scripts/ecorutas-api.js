var EcoApi = (function ($) {
    var mensajes = {
        400: "Datos inválidos.",
        401: "Tu sesión expiró. Inicia sesión nuevamente.",
        403: "No tienes permiso para esta acción.",
        404: "No se encontró el recurso.",
        409: "Conflicto: los datos cambiaron."
    };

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
            alert("Error " + xhr.status + ": " + mensaje);
        });
    }

    return {
        get: function (url) { return llamar("GET", url); },
        post: function (url, datos) { return llamar("POST", url, datos); },
        put: function (url, datos) { return llamar("PUT", url, datos); }
    };
})(jQuery);