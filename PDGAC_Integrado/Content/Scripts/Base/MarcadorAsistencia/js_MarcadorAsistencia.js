$(function () {
    $("#frmSaveMarcadorAsistencia").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_MARCADOR_ASISTENCIA: $("#XID_MARCADOR_ASISTENCIA", this).val(),
            DESCRIPCION: $("#DESCRIPCION", this).val(),
            NUMERO: $("#NUMERO", this).intVal(),
            DIRECCION_IP: $("#DIRECCION_IP", this).val(),
            PUERTO: $("#PUERTO", this).intVal(),
            PASSWORD: $("#PASSWORD", this).intVal(),
            FLG_ESTADO: $("#FLG_ESTADO", this).is(":checked"),
            "o_BeDevice.DeviceNumber": $("#NUMERO", this).intVal(),
            "o_BeDevice.Ip": $("#DIRECCION_IP", this).val(),
            "o_BeDevice.Port": $("#PUERTO", this).intVal(),
            "o_BeDevice.CommKey": $("#PASSWORD", this).intVal(),
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/MarcadorAsistencia/AjaxSaveMarcadorAsistencia",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveMarcadorAsistencia", data.Errors);
                } else {
                    buildGridMarcadorAsistencia();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});